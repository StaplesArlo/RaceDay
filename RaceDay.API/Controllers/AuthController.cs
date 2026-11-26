using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RaceDay.API.Data;
using RaceDay.API.Dtos;
using RaceDay.API.Models;

namespace RaceDay.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(DBContext context) : ControllerBase
    {
        private readonly DBContext _context = context;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (dto.Role != UserRole.Organiser && dto.Role != UserRole.Participant)
                return BadRequest(new { message = "Role must be Organiser or Participant." });

            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existing != null) return Conflict(new { message = "A user with this email already exists." });

            var user = new User
            {
                Firstname = dto.Firstname,
                Lastname = dto.Lastname,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                PhoneNumber = dto.PhoneNumber,
                DateRegistered = DateTime.Now,
                ProfileURL = null
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                user.UserID,
                user.Firstname,
                user.Lastname,
                user.Email,
                user.Role,
                user.PhoneNumber,
                user.DateRegistered,
                user.ProfileURL
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            HttpContext.Session.SetInt32("UserID", user.UserID);
            HttpContext.Session.SetInt32("Role", (int)user.Role);
            HttpContext.Session.SetString("Email", user.Email);

            return Ok(new
            {
                message = "Login successful.",
                user = new
                {
                    user.UserID,
                    user.Firstname,
                    user.Lastname,
                    user.Email,
                    user.Role,
                    user.PhoneNumber,
                    user.ProfileURL
                }
            });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Logged out successfully." });
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return Unauthorized(new { message = "Not logged in." });

            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null) return Unauthorized(new { message = "User no longer exists." });

            return Ok(new
            {
                user.UserID,
                user.Firstname,
                user.Lastname,
                user.Email,
                user.Role,
                user.PhoneNumber,
                user.DateRegistered,
                user.ProfileURL
            });
        }
    }
}