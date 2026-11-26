using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Dtos;
using RaceDay.API.Models;

namespace RaceDay.API.Controllers
{
    [Route("api")]
    public class ResultController(DBContext context) : BaseApiController
    {
        // ============================================================
        // POST: api/results
        // Role: Organiser
        // ============================================================
        [HttpPost("results")]
        public async Task<IActionResult> CreateResult([FromBody] ResultDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var enrolment = await context.Enrolments
                .Include(e => e.Event)
                .FirstOrDefaultAsync(e => e.EnrolmentID == dto.EnrolmentID);
            if (enrolment == null) return NotFound(new { message = "Enrolment not found." });

            if (enrolment.Event.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only capture results for your own events.");

            var existing = await context.Results
                .AnyAsync(r => r.EnrolmentID == dto.EnrolmentID);
            if (existing)
                return Conflict(new { message = "A result already exists for this enrolment." });

            var result = new Result
            {
                EnrolmentID = dto.EnrolmentID,
                FinishTime = dto.FinishTime,
                FinishingPosition = dto.FinishingPosition
            };

            context.Results.Add(result);
            await context.SaveChangesAsync();

            return StatusCode(201, new ResultDto
            {
                ResultID = result.ResultID,
                EnrolmentID = result.EnrolmentID,
                FinishTime = result.FinishTime,
                FinishingPosition = result.FinishingPosition
            });
        }

        // ============================================================
        // GET: api/results/{id}
        // ============================================================
        [HttpGet("results/{id}")]
        public async Task<IActionResult> GetResult(int id)
        {
            var result = await context.Results.FindAsync(id);
            if (result == null) return NotFound(new { message = "Result not found." });

            return Ok(new ResultDto
            {
                ResultID = result.ResultID,
                EnrolmentID = result.EnrolmentID,
                FinishTime = result.FinishTime,
                FinishingPosition = result.FinishingPosition
            });
        }

        // ============================================================
        // PUT: api/results/{id}
        // Role: Organiser
        // ============================================================
        [HttpPut("results/{id}")]
        public async Task<IActionResult> UpdateResult(int id, [FromBody] ResultDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await context.Results
                .Include(r => r.Enrolment)
                    .ThenInclude(e => e.Event)
                .FirstOrDefaultAsync(r => r.ResultID == id);
            if (result == null) return NotFound(new { message = "Result not found." });

            if (result.Enrolment.Event.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only update results for your own events.");

            result.FinishTime = dto.FinishTime;
            result.FinishingPosition = dto.FinishingPosition;
            await context.SaveChangesAsync();
            return NoContent();
        }

        // ============================================================
        // GET: api/results/my-results
        // Role: Participant
        // ============================================================
        [HttpGet("results/my-results")]
        public async Task<IActionResult> GetMyResults()
        {
            var guard = RequireParticipant();
            if (guard != null) return guard;

            var results = await context.Results
                .Include(r => r.Enrolment)
                    .ThenInclude(e => e.Event)
                .Include(r => r.Enrolment)
                    .ThenInclude(e => e.Category)
                .Where(r => r.Enrolment.ParticipantID == GetUserID()!.Value)
                .OrderByDescending(r => r.Enrolment.Event.EventDate)
                .ToListAsync();

            return Ok(results.Select(r => new ResultDto
            {
                ResultID = r.ResultID,
                EnrolmentID = r.EnrolmentID,
                EventName = r.Enrolment.Event.EventName,
                EventDate = r.Enrolment.Event.EventDate,
                CategoryName = r.Enrolment.Category.CategoryName,
                FinishTime = r.FinishTime,
                FinishingPosition = r.FinishingPosition
            }));
        }

        // ============================================================
        // GET: api/events/{eventId}/results
        // Role: Organiser
        // ============================================================
        [HttpGet("events/{eventId}/results")]
        public async Task<IActionResult> GetResultsByEvent(int eventId)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;

            var ev = await context.Events.FindAsync(eventId);
            if (ev == null) return NotFound(new { message = "Event not found." });

            if (ev.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only view results for your own events.");

            var results = await context.Results
                .Include(r => r.Enrolment)
                    .ThenInclude(e => e.Category)
                .Where(r => r.Enrolment.EventID == eventId)
                .OrderBy(r => r.FinishingPosition)
                .ToListAsync();

            return Ok(results.Select(r => new ResultDto
            {
                ResultID = r.ResultID,
                EnrolmentID = r.EnrolmentID,
                EventName = ev.EventName,
                EventDate = ev.EventDate,
                CategoryName = r.Enrolment.Category.CategoryName,
                FinishTime = r.FinishTime,
                FinishingPosition = r.FinishingPosition
            }));
        }
    }
}