using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Dtos;
using RaceDay.API.Models;

namespace RaceDay.API.Controllers
{
    [Route("api")]
    public class CategoryController(DBContext context) : BaseApiController
    {
        // GET: api/events/{eventId}/categories
        [HttpGet("events/{eventId}/categories")]
        public async Task<IActionResult> GetCategoriesByEvent(int eventId)
        {
            var categories = await context.Categories
                .Where(c => c.EventID == eventId)
                .Select(c => new CategoryDto
                {
                    CategoryID = c.CategoryID,
                    EventID = c.EventID,
                    CategoryName = c.CategoryName,
                    Description = c.Description,
                    MaxParticipants = c.MaxParticipants
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/categories/{id}
        [HttpGet("categories/{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category == null) return NotFound(new { message = "Category not found." });

            return Ok(new CategoryDto
            {
                CategoryID = category.CategoryID,
                EventID = category.EventID,
                CategoryName = category.CategoryName,
                Description = category.Description,
                MaxParticipants = category.MaxParticipants
            });
        }

        // POST: api/events/{eventId}/categories
        [HttpPost("events/{eventId}/categories")]
        public async Task<IActionResult> CreateCategory(int eventId, [FromBody] CategoryDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var eventEntity = await context.Events.FindAsync(eventId);
            if (eventEntity == null) return NotFound(new { message = "Event not found." });

            if (eventEntity.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only manage your own events.");

            var category = new Category
            {
                EventID = eventId,
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                MaxParticipants = dto.MaxParticipants
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryID }, new CategoryDto
            {
                CategoryID = category.CategoryID,
                EventID = category.EventID,
                CategoryName = category.CategoryName,
                Description = category.Description,
                MaxParticipants = category.MaxParticipants
            });
        }

        // PUT: api/categories/{id}
        [HttpPut("categories/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto dto)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = await context.Categories
                .Include(c => c.Event)
                .FirstOrDefaultAsync(c => c.CategoryID == id);

            if (existing == null) return NotFound(new { message = "Category not found." });
            if (existing.Event.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only manage your own events.");

            existing.CategoryName = dto.CategoryName;
            existing.Description = dto.Description;
            existing.MaxParticipants = dto.MaxParticipants;

            await context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/categories/{id}
        [HttpDelete("categories/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var guard = RequireOrganiser();
            if (guard != null) return guard;

            var category = await context.Categories
                .Include(c => c.Event)
                .Include(c => c.Enrolments)
                .FirstOrDefaultAsync(c => c.CategoryID == id);

            if (category == null) return NotFound(new { message = "Category not found." });
            if (category.Event.OrganiserID != GetUserID()!.Value)
                return Forbidden("You can only manage your own events.");
            if (category.Enrolments.Any())
                return Conflict(new { message = "Cannot delete category with existing enrolments." });

            context.Categories.Remove(category);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}