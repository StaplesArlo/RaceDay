using RaceDay.API.Data;
using RaceDay.API.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace RaceDay.Tests
{
    public class EventControllerTests(RaceDayWebApplicationFactory factory) : IClassFixture<RaceDayWebApplicationFactory>
    {
        private readonly RaceDayWebApplicationFactory _factory = factory;

        // ============================================================
        // Public — anyone can view events
        // ============================================================
        [Fact]
        public async Task GetEvents_WithoutAuth_Returns200()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/api/events");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        // ============================================================
        // Organiser can create an event
        // ============================================================
        [Fact]
        public async Task Organiser_CanCreateEvent_Returns201()
        {
            var client = _factory.CreateClient();

            var email = $"org_event_{Guid.NewGuid()}@test.com";
            await client.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Event",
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

            var eventDto = new EventDto
            {
                EventName = "Test Event",
                Description = "A test event",
                EventDate = new DateOnly(2026, 12, 1),
                Location = "Cape Town",
                Distance = "10km",
                EventType = EventType.Running
            };

            var response = await client.PostAsJsonAsync("/api/events", eventDto);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        // ============================================================
        // Organiser can view their own events
        // ============================================================
        [Fact]
        public async Task Organiser_CanViewMyEvents_Returns200()
        {
            var client = _factory.CreateClient();

            var email = $"org_myevents_{Guid.NewGuid()}@test.com";
            await client.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "My",
                Lastname = "Events",
                Email = email,
                Password = "Password123",
                Role = UserRole.Organiser
            });
            await client.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = email,
                Password = "Password123"
            });

            var response = await client.GetAsync("/api/events/my-events");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}