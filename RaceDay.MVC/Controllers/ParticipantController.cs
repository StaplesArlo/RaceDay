using Microsoft.AspNetCore.Mvc;
using RaceDay.MVC.Services;
using RaceDay.MVC.ViewModels;

namespace RaceDay.MVC.Controllers
{
    public class ParticipantController(ApiClient api) : Controller
    {
        private readonly ApiClient _api = api;

        private bool IsParticipant() => HttpContext.Session.GetInt32("Role") == 2;

        public async Task<IActionResult> MyEvents()
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");
            var enrolments = await _api.GetAsync<List<EnrolmentViewModel>>("/api/enrolments/my-enrolments");
            return View(enrolments ?? []);
        }

        public async Task<IActionResult> MyResults()
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");
            var results = await _api.GetAsync<List<ResultViewModel>>("/api/results/my-results");
            return View(results ?? []);
        }

        [HttpPost]
        public async Task<IActionResult> Enrol(int eventId, int categoryId)
        {
            if (!IsParticipant()) return RedirectToAction("Login", "Account");

            var dto = new { EventID = eventId, CategoryID = categoryId };
            var response = await _api.PostAsync("/api/enrolments", dto);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Successfully enrolled!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to enrol. You may already be enrolled.";
            }

            return RedirectToAction("MyEvents");
        }
    }
}
