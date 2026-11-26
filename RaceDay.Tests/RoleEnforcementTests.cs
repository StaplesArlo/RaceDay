using RaceDay.API.Data;
using RaceDay.API.Dtos;
using RaceDay.Tests;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace RaceDay.Tests
{
    public class RoleEnforcementTests(RaceDayWebApplicationFactory factory) : IClassFixture<RaceDayWebApplicationFactory>
    {
        private readonly RaceDayWebApplicationFactory _factory = factory;

        // ============================================================
        // Participant cannot create events (Organiser-only)
        // ============================================================
        [Fact]
        public async Task Participant_CannotCreateEvent_Returns403()
        {
            // Each test gets its own client (isolated cookies/session)
            var client = _factory.CreateClient();

            // Register and login as Participant
            var email = $"participant_{Guid.NewGuid()}@test.com";
            await client.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Test",
                Lastname = "Participant",
                Email = email,
                Password = "Password123",
                Role = (UserRole)2
            });
            await client.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = email,
                Password = "Password123"
            });

            // Try to create an event
            var eventDto = new EventDto
            {
                EventName = "Test Event",
                EventDate = new DateOnly(2026, 12, 1),
                Location = "Test Location",
                Distance = "10km",
                EventType = EventType.Running
            };

            var response = await client.PostAsJsonAsync("/api/events", eventDto);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        // ============================================================
        // Unauthenticated user cannot create events
        // ============================================================
        [Fact]
        public async Task Anonymous_CannotCreateEvent_Returns401()
        {
            var client = _factory.CreateClient();

            var eventDto = new EventDto
            {
                EventName = "Anonymous Event",
                EventDate = new DateOnly(2026, 12, 1),
                Location = "Nowhere",
                Distance = "5km",
                EventType = EventType.Running
            };

            var response = await client.PostAsJsonAsync("/api/events", eventDto);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        // ============================================================
        // Organiser cannot access Participant-only endpoints
        // ============================================================
        [Fact]
        public async Task Organiser_CannotViewMyResults_Returns403()
        {
            var client = _factory.CreateClient();

            // Register and login as Organiser
            var email = $"organiser_{Guid.NewGuid()}@test.com";
            await client.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Test",
                Lastname = "Organiser",
                Email = email,
                Password = "Password123",
                Role = UserRole.Organiser
            });
            await client.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = email,
                Password = "Password123"
            });

            // Try to access Participant-only endpoint
            var response = await client.GetAsync("/api/results/my-results");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        // ============================================================
        // Participant cannot create categories (Organiser-only)
        // ============================================================
        [Fact]
        public async Task Participant_CannotCreateCategory_Returns403()
        {
            var client = _factory.CreateClient();

            var email = $"part_cat_{Guid.NewGuid()}@test.com";
            await client.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Test",
                Lastname = "Participant",
                Email = email,
                Password = "Password123",
                Role = UserRole.Participant
            });
            await client.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = email,
                Password = "Password123"
            });

            var categoryDto = new CategoryDto
            {
                CategoryName = "Test Category",
                Description = "Test"
            };

            var response = await client.PostAsJsonAsync("/api/events/1/categories", categoryDto);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
    }
}