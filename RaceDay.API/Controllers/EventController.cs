using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Dtos;
using RaceDay.API.Models;
using RaceDay.API.Services;

namespace RaceDay.API.Controllers
{
    [Route("api/events")]
    public class EventController(DBContext context) : BaseApiController
    {
        // ============================================================
        // GET: api/events
        // Role: None (public)
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            var events = await context.Events
                .OrderBy(e => e.EventDate)
                .Select(e => new EventDto
                {
                    EventID = e.EventID,
                    OrganiserID = e.OrganiserID,
                    EventName = e.EventName,
                    Description = e.Description,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    Distance = e.Distance,
                    EventType = e.EventType,
                    BannerURL = e.BannerURL,
                    CreatedDate = e.CreatedDate
                })
                .ToListAsync();

            return Ok(events);
        }

        // ============================================================
        // GET: api/events/{id}
        // Role: None (public)
        // ============================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEvent(int id)
        {
            var ev = await context.Events
                .Include(e => e.Categories)
                .FirstOrDefaultAsync(e => e.EventID == id);

            if (ev == null) return NotFound(new { message = "Event not found." });

            return Ok(new EventDto
            {
                EventID = ev.EventID,
                OrganiserID = ev.OrganiserID,
                EventName = ev.EventName,
                Description = ev.Description,
                EventDate = ev.EventDate,
                Location = ev.Location,
                Distance = ev.Distance,
                EventType = ev.EventType,
                BannerURL = ev.BannerURL,
                Categories = [.. ev.Categories.Select(c => new CategoryDto
                {
                    CategoryID = c.CategoryID,
                    EventID = c.EventID,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    MaxParticipants = c.MaxParticipants
                })]
            });
        }

        // ============================================================
        // GET: api/events/my-events
        // Role: Organiser
        // ============================================================
        [HttpGet("my-events")]
        public async Task<IActionResult> GetMyEvents()
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;

            var events = await context.Events
                .Where(e => e.OrganiserID == GetUserID()!.Value)
                .OrderByDescending(e => e.EventDate)
                .Select(e => new EventDto
                {
                    EventID = e.EventID,
                    OrganiserID = e.OrganiserID,
                    EventName = e.EventName,
                    Description = e.Description,
                    EventDate = e.EventDate,
                    Location = e.Location,
                    Distance = e.Distance,
                    EventType = e.EventType,
                    BannerURL = e.BannerURL,
                    CreatedDate = e.CreatedDate
                })
                .ToListAsync();

            return Ok(events);
        }

        // ============================================================
        // POST: api/events
        // Role: Organiser
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var newEvent = new Event
            {
                OrganiserID = GetUserID()!.Value,
                EventName = dto.EventName,
                Description = dto.Description,
                EventDate = dto.EventDate,
                Location = dto.Location,
                Distance = dto.Distance,
                EventType = dto.EventType,
                BannerURL = dto.BannerURL,
                CreatedDate = DateTime.Now
            };

            context.Events.Add(newEvent);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEvent), new { id = newEvent.EventID }, new EventDto
            {
                EventID = newEvent.EventID,
                OrganiserID = newEvent.OrganiserID,
                EventName = newEvent.EventName,
                Description = newEvent.Description,
                EventDate = newEvent.EventDate,
                Location = newEvent.Location,
                Distance = newEvent.Distance,
                EventType = newEvent.EventType,
                BannerURL = newEvent.BannerURL,
                CreatedDate = newEvent.CreatedDate
            });
        }

        // ============================================================
        // PUT: api/events/{id}
        // Role: Organiser (owner)
        // ============================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await context.Events.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Event not found." });

            if (existing.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only update your own events.");

            existing.EventName = dto.EventName;
            existing.Description = dto.Description;
            existing.EventDate = dto.EventDate;
            existing.Location = dto.Location;
            existing.Distance = dto.Distance;
            existing.EventType = dto.EventType;
            existing.BannerURL = dto.BannerURL;

            await context.SaveChangesAsync();
            return NoContent();
        }

        // ============================================================
        // DELETE: api/events/{id}
        // Role: Organiser (owner)
        // ============================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;

            var existing = await context.Events.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Event not found." });

            if (existing.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only delete your own events.");

            context.Events.Remove(existing);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/banner")]
        public async Task<IActionResult> UploadBanner(int id, IFormFile file, [FromServices] BlobService blobService)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;

            var ev = await context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            if (ev.OrganiserID != GetUserID()!.Value) return Forbidden("Not your event");

            var url = await blobService.UploadFileAsync(file);
            ev.BannerURL = url;
            await context.SaveChangesAsync();

            return Ok(new { url });
        }
    }
}