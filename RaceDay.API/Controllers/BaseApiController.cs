using Microsoft.AspNetCore.Mvc;

namespace RaceDay.API.Controllers
{
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected int? GetUserID() => HttpContext.Session.GetInt32("UserID");
        protected int? GetRole() => HttpContext.Session.GetInt32("Role");

        protected bool IsAuthenticated() => GetUserID() != null;
        protected bool IsOrganiser() => GetRole() == 1;
        protected bool IsParticipant() => GetRole() == 2;

        protected IActionResult NotLoggedIn()
            => Unauthorized(new { message = "Not logged in." });

        protected IActionResult Forbidden(string message = "You do not have permission to perform this action.")
            => StatusCode(403, new { message });

        protected ActionResult? RequireOrganiser()
        {
            if (!IsAuthenticated()) return Unauthorized(new { message = "Not logged in." });
            if (!IsOrganiser()) return StatusCode(403, new { message = "Only Organisers can perform this action." });
            return null;
        }

        protected ActionResult? RequireParticipant()
        {
            if (!IsAuthenticated()) return Unauthorized(new { message = "Not logged in." });
            if (!IsParticipant()) return StatusCode(403, new { message = "Only Participants can perform this action." });
            return null;
        }
    }
}