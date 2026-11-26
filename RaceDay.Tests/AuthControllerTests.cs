using System.Net;
using System.Net.Http.Json;
using RaceDay.API.Data;
using RaceDay.API.Dtos;
using Xunit;

namespace RaceDay.Tests
{
    public class AuthControllerTests(RaceDayWebApplicationFactory factory) : IClassFixture<RaceDayWebApplicationFactory>
    {
        private readonly RaceDayWebApplicationFactory _factory = factory;

        // ============================================================
        // Registration — Success
        // ============================================================
        [Fact]
        public async Task Register_WithValidData_Returns201()
        {
            var client = _factory.CreateClient();

            var dto = new UserDto
            {
                Firstname = "Test",
                Lastname = "Organiser",
                Email = $"organiser_{Guid.NewGuid()}@test.com",
                Password = "Password123",
                Role = (API.Data.UserRole)1,
                PhoneNumber = "0821234567"
            };

            var response = await client.PostAsJsonAsync("/api/auth/register", dto);
            var body = await response.Content.ReadAsStringAsync();

            Assert.True(response.StatusCode == HttpStatusCode.Created,
                $"Expected 201, got {(int)response.StatusCode} — Body: {body}");
        }

        // ============================================================
        // Registration — Duplicate Email
        // ============================================================
        [Fact]
        public async Task Register_WithDuplicateEmail_Returns409()
        {
            var client = _factory.CreateClient();
            var email = $"dup_{Guid.NewGuid()}@test.com";

            var dto = new UserDto
            {
                Firstname = "First",
                Lastname = "User",
                Email = email,
                Password = "Password123",
                Role = UserRole.Organiser
            };

            // First registration should succeed
            var first = await client.PostAsJsonAsync("/api/auth/register", dto);
            var firstBody = await first.Content.ReadAsStringAsync();
            Assert.True(first.StatusCode == HttpStatusCode.Created,
                $"First register failed: {(int)first.StatusCode} — Body: {firstBody}");

            // Second registration with same email should conflict
            var second = await client.PostAsJsonAsync("/api/auth/register", dto);
            var secondBody = await second.Content.ReadAsStringAsync();
            Assert.True(second.StatusCode == HttpStatusCode.Conflict,
                $"Expected 409, got {(int)second.StatusCode} — Body: {secondBody}");
        }

        // ============================================================
        // Registration — Invalid Role
        // ============================================================
        [Fact]
        public async Task Register_WithInvalidRole_Returns400()
        {
            var client = _factory.CreateClient();

            var dto = new UserDto
            {
                Firstname = "Bad",
                Lastname = "Role",
                Email = $"badrole_{Guid.NewGuid()}@test.com",
                Password = "Password123",
                Role = (API.Data.UserRole)99
            };

            var response = await client.PostAsJsonAsync("/api/auth/register", dto);
            var body = await response.Content.ReadAsStringAsync();

            Assert.True(response.StatusCode == HttpStatusCode.BadRequest,
                $"Expected 400, got {(int)response.StatusCode} — Body: {body}");
        }

        // ============================================================
        // Login — Success
        // ============================================================
        [Fact]
        public async Task Login_WithValidCredentials_Returns200()
        {
            var client = _factory.CreateClient();
            var email = $"login_{Guid.NewGuid()}@test.com";

            // Register first
            var registerDto = new UserDto
            {
                Firstname = "Login",
                Lastname = "Test",
                Email = email,
                Password = "Password123",
                Role = (API.Data.UserRole)1
            };
            var regResp = await client.PostAsJsonAsync("/api/auth/register", registerDto);
            var regBody = await regResp.Content.ReadAsStringAsync();
            Assert.True(regResp.StatusCode == HttpStatusCode.Created,
                $"Register failed: {(int)regResp.StatusCode} — Body: {regBody}");

            // Login
            var loginDto = new LoginDto { Email = email, Password = "Password123" };
            var loginResp = await client.PostAsJsonAsync("/api/auth/login", loginDto);
            var loginBody = await loginResp.Content.ReadAsStringAsync();

            Assert.True(loginResp.StatusCode == HttpStatusCode.OK,
                $"Login failed: {(int)loginResp.StatusCode} — Body: {loginBody}");
        }

        // ============================================================
        // Login — Wrong Password
        // ============================================================
        [Fact]
        public async Task Login_WithWrongPassword_Returns401()
        {
            var client = _factory.CreateClient();
            var email = $"wrongpw_{Guid.NewGuid()}@test.com";

            var registerDto = new UserDto
            {
                Firstname = "Wrong",
                Lastname = "Password",
                Email = email,
                Password = "Password123",
                Role = (API.Data.UserRole)1
            };
            var regResp = await client.PostAsJsonAsync("/api/auth/register", registerDto);
            Assert.True(regResp.IsSuccessStatusCode, "Register failed");

            var loginDto = new LoginDto { Email = email, Password = "WrongPassword" };
            var response = await client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ============================================================
        // Login — Nonexistent User
        // ============================================================
        [Fact]
        public async Task Login_WithNonExistentEmail_Returns401()
        {
            var client = _factory.CreateClient();

            var loginDto = new LoginDto
            {
                Email = "doesnotexist@test.com",
                Password = "Password123"
            };

            var response = await client.PostAsJsonAsync("/api/auth/login", loginDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ============================================================
        // /me — Not Authenticated
        // ============================================================
        [Fact]
        public async Task GetMe_WhenNotLoggedIn_Returns401()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/auth/me");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}