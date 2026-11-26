using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Dtos;

namespace RaceDay.API.Controllers
{
    [Route("api/users")]
    public class UserController(DBContext context) : BaseApiController
    {
        private readonly DBContext _context = context;

        // ============================================================
        // GET: api/users/profile
        // ============================================================
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            if (!IsAuthenticated()) return NotLoggedIn();

            var user = await _context.Users.FindAsync(GetUserID()!.Value);
            if (user == null) return NotFound(new { message = "User not found." });

            return Ok(new UserDto
            {
                UserID = user.UserID,
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                Email = user.Email,
                Role = (UserRole)user.Role,
                PhoneNumber = user.PhoneNumber,
                DateRegistered = user.DateRegistered,
                ProfileURL = user.ProfileURL
            });
        }

        // ============================================================
        // PUT: api/users/profile
        // ============================================================
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserDto dto)
        {
            if (!IsAuthenticated()) return NotLoggedIn();
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _context.Users.FindAsync(GetUserID()!.Value);
            if (user == null) return NotFound(new { message = "User not found." });

            user.Firstname = dto.Firstname;
            user.Lastname = dto.Lastname;
            user.PhoneNumber = dto.PhoneNumber;

            await _context.SaveChangesAsync();

            return Ok(new UserDto
            {
                UserID = user.UserID,
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                Email = user.Email,
                Role = (UserRole)user.Role,
                PhoneNumber = user.PhoneNumber,
                DateRegistered = user.DateRegistered,
                ProfileURL = user.ProfileURL
            });
        }
    }
}