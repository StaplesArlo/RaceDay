using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Dtos;
using RaceDay.API.Models;

namespace RaceDay.API.Controllers
{
    [Route("api")]
    public class EnrolmentController(DBContext context) : BaseApiController
    {
        // ============================================================
        // POST: api/enrolments
        // Role: Participant
        // ============================================================
        [HttpPost("enrolments")]
        public async Task<IActionResult> CreateEnrolment([FromBody] EnrolmentDto dto)
        {
            var guard = RequireParticipant();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var ev = await context.Events.FindAsync(dto.EventID);
            if (ev == null) return NotFound(new { message = "Event not found." });

            var category = await context.Categories.FindAsync(dto.CategoryID);
            if (category == null) return NotFound(new { message = "Category not found." });
            if (category.EventID != dto.EventID)
                return BadRequest(new { message = "This category does not belong to the selected event." });

            var already = await context.Enrolments
                .AnyAsync(e => e.ParticipantID == GetUserID()!.Value && e.EventID == dto.EventID);
            if (already)
                return Conflict(new { message = "You are already enrolled in this event." });

            var enrolment = new Enrolment
            {
                ParticipantID = GetUserID()!.Value,
                EventID = dto.EventID,
                CategoryID = dto.CategoryID,
                EnrolmentDate = DateTime.Now,
                Status = EnrolmentStatus.Pending
            };

            context.Enrolments.Add(enrolment);
            await context.SaveChangesAsync();

            return StatusCode(201, new EnrolmentDto
            {
                EnrolmentID = enrolment.EnrolmentID,
                ParticipantID = enrolment.ParticipantID,
                EventID = enrolment.EventID,
                CategoryID = enrolment.CategoryID,
                EnrolmentDate = enrolment.EnrolmentDate,
                Status = enrolment.Status
            });
        }

        // ============================================================
        // GET: api/enrolments/my-enrolments
        // Role: Participant
        // ============================================================
        [HttpGet("enrolments/my-enrolments")]
        public async Task<IActionResult> GetMyEnrolments()
        {
            var guard = RequireParticipant();
            if (guard != null) return guard;

            var enrolments = await context.Enrolments
                .Include(e => e.Event)
                .Include(e => e.Category)
                .Include(e => e.Participant)
                .Where(e => e.ParticipantID == GetUserID()!.Value)
                .OrderByDescending(e => e.EnrolmentDate)
                .ToListAsync();

            return Ok(enrolments.Select(e => new EnrolmentDto
            {
                EnrolmentID = e.EnrolmentID,
                ParticipantID = e.ParticipantID,
                ParticipantName = $"{e.Participant.Firstname} {e.Participant.Lastname}",
                ParticipantEmail = e.Participant.Email,
                EventID = e.EventID,
                EventName = e.Event.EventName,
                EventDate = e.Event.EventDate,
                CategoryID = e.CategoryID,
                CategoryName = e.Category.CategoryName,
                EnrolmentDate = e.EnrolmentDate,
                Status = e.Status
            }));
        }

        // ============================================================
        // DELETE: api/enrolments/{id}
        // Role: Participant (owner)
        // ============================================================
        [HttpDelete("enrolments/{id}")]
        public async Task<IActionResult> DeleteEnrolment(int id)
        {
            var guard = RequireParticipant();
            if (guard != null) return guard;

            var enrolment = await context.Enrolments.FindAsync(id);
            if (enrolment == null) return NotFound(new { message = "Enrolment not found." });

            if (enrolment.ParticipantID != GetUserID()!.Value)
                return Forbidden("You can only cancel your own enrolments.");

            context.Enrolments.Remove(enrolment);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // ============================================================
        // GET: api/events/{eventId}/enrolments
        // Role: Organiser (owner)
        // ============================================================
        [HttpGet("events/{eventId}/enrolments")]
        public async Task<IActionResult> GetEnrolmentsByEvent(int eventId)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;

            var ev = await context.Events.FindAsync(eventId);
            if (ev == null) return NotFound(new { message = "Event not found." });

            if (ev.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only view enrolments for your own events.");

            var enrolments = await context.Enrolments
                .Include(e => e.Participant)
                .Include(e => e.Category)
                .Where(e => e.EventID == eventId)
                .OrderBy(e => e.EnrolmentDate)
                .ToListAsync();

            return Ok(enrolments.Select(e => new EnrolmentDto
            {
                EnrolmentID = e.EnrolmentID,
                ParticipantID = e.ParticipantID,
                ParticipantName = $"{e.Participant.Firstname} {e.Participant.Lastname}",
                ParticipantEmail = e.Participant.Email,
                EventID = e.EventID,
                EventName = ev.EventName,
                EventDate = ev.EventDate,
                CategoryID = e.CategoryID,
                CategoryName = e.Category.CategoryName,
                EnrolmentDate = e.EnrolmentDate,
                Status = e.Status
            }));
        }

        // ============================================================
        // PUT: api/enrolments/{id}/status
        // Role: Organiser (owner)
        // ============================================================
        [HttpPut("enrolments/{id}/status")]
        public async Task<IActionResult> UpdateEnrolmentStatus(int id, [FromBody] EnrolmentDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var enrolment = await context.Enrolments
                .Include(e => e.Event)
                .FirstOrDefaultAsync(e => e.EnrolmentID == id);

            if (enrolment == null) return NotFound(new { message = "Enrolment not found." });
            if (enrolment.Event.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only manage enrolments for your own events.");

            enrolment.Status = dto.Status;
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}