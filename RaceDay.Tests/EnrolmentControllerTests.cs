using RaceDay.API.Data;
using RaceDay.API.Dtos;
using System.Net;
using System.Net.Http.Json;

namespace RaceDay.Tests
{
    public class EnrolmentControllerTests(RaceDayWebApplicationFactory factory) : IClassFixture<RaceDayWebApplicationFactory>
    {
        private readonly RaceDayWebApplicationFactory _factory = factory;

        // ============================================================
        // Participant can enrol in an event with a valid category
        // ============================================================
        [Fact]
        public async Task Participant_CanEnrolInEvent_Returns201()
        {
            // Set up: register organiser + create event + category
            var organiserClient = _factory.CreateClient();
            var orgEmail = $"org_enrol_{Guid.NewGuid()}@test.com";
            await organiserClient.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Enrol",
                Lastname = "Organiser",
                Email = orgEmail,
                Password = "Password123",
                Role = UserRole.Organiser
            });
            await organiserClient.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = orgEmail,
                Password = "Password123"
            });

            var eventResp = await organiserClient.PostAsJsonAsync("/api/events", new EventDto
            {
                EventName = "Enrol Test Event",
                EventDate = new DateOnly(2026, 12, 1),
                Location = "Durban",
                Distance = "21km",
                EventType = EventType.Running
            });
            var createdEvent = await eventResp.Content.ReadFromJsonAsync<EventDto>();

            var catResp = await organiserClient.PostAsJsonAsync(
                $"/api/events/{createdEvent!.EventID}/categories",
                new CategoryDto { CategoryName = "Open", Description = "Open category" });
            var createdCat = await catResp.Content.ReadFromJsonAsync<CategoryDto>();

            // Act: Participant enrols
            var participantClient = _factory.CreateClient();
            var partEmail = $"part_enrol_{Guid.NewGuid()}@test.com";
            await participantClient.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Enrol",
                Lastname = "Participant",
                Email = partEmail,
                Password = "Password123",
                Role = UserRole.Participant
            });
            await participantClient.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = partEmail,
                Password = "Password123"
            });

            var enrolResp = await participantClient.PostAsJsonAsync("/api/enrolments", new EventDto
            {
                EventID = createdEvent.EventID,
                Categories = new List<CategoryDto> { new() { CategoryID = createdCat!.CategoryID } }

            });
            Assert.Equal(HttpStatusCode.Created, enrolResp.StatusCode);
        }
        // ============================================================
        // Participant cannot enrol twice in the same event
        // ============================================================
        [Fact]
        public async Task Participant_CannotEnrolTwice_Returns409()
        {
            // Setup
            var organiserClient = _factory.CreateClient();
            var orgEmail = $"org_dup_{Guid.NewGuid()}@test.com";
            await organiserClient.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Dup",
                Lastname = "Organiser",
                Email = orgEmail,
                Password = "Password123",
                Role = UserRole.Organiser
            });
            await organiserClient.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = orgEmail,
                Password = "Password123"
            });

            var eventResp = await organiserClient.PostAsJsonAsync("/api/events", new EventDto
            {
                EventName = "Duplicate Test",
                EventDate = new DateOnly(2026, 12, 1),
                Location = "Joburg",
                Distance = "10km",
                EventType = EventType.Running
            });
            var createdEvent = await eventResp.Content.ReadFromJsonAsync<EventDto>();

            var catResp = await organiserClient.PostAsJsonAsync(
                $"/api/events/{createdEvent!.EventID}/categories",
                new CategoryDto { CategoryName = "Open" });
            var createdCat = await catResp.Content.ReadFromJsonAsync<CategoryDto>();

            // Participant enrols once
            var participantClient = _factory.CreateClient();
            var partEmail = $"part_dup_{Guid.NewGuid()}@test.com";
            await participantClient.PostAsJsonAsync("/api/auth/register", new UserDto
            {
                Firstname = "Dup",
                Lastname = "Participant",
                Email = partEmail,
                Password = "Password123",
                Role = UserRole.Participant
            });
            await participantClient.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = partEmail,
                Password = "Password123"
            });

            var firstEnrol = new EventDto
            {
                EventID = createdEvent.EventID,
                Categories = new List<CategoryDto> { new() { CategoryID = createdCat!.CategoryID } }
            };
            await participantClient.PostAsJsonAsync("/api/enrolments", firstEnrol);

            // Act: try to enrol again
            var secondResp = await participantClient.PostAsJsonAsync("/api/enrolments", firstEnrol);

            Assert.Equal(HttpStatusCode.Conflict, secondResp.StatusCode);
        }
    }
}