using Microsoft.AspNetCore.Mvc;
using RaceDay.MVC.Services;
using RaceDay.MVC.ViewModels;

namespace RaceDay.MVC.Controllers
{
    public class OrganiserController(ApiClient api) : Controller
    {
        private readonly ApiClient _api = api;

        private bool IsOrganiser() => HttpContext.Session.GetInt32("Role") == 1;

        public async Task<IActionResult> ManageEvents()
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");
            var events = await _api.GetAsync<List<EventViewModel>>("/api/events/my-events");
            return View(events ?? new List<EventViewModel>());
        }

        [HttpGet]
        public IActionResult CreateEvent()
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(EventViewModel model, IFormFile? bannerUrl)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);

            // 1. Create the event in the API
            var response = await _api.PostAsync("/api/events", model);

            if (response.IsSuccessStatusCode)
            {
                // 2. Extract the new EventID
                var createdEvent = await response.Content.ReadFromJsonAsync<EventViewModel>();

                // 3. Upload banner if provided
                if (bannerUrl != null && createdEvent != null)
                {
                    var fileResponse = await _api.PostFileAsync($"/api/events/{createdEvent.EventID}/banner", bannerUrl);

                    if (!fileResponse.IsSuccessStatusCode)
                    {
                        TempData["ErrorMessage"] = "Event created, but the image failed to upload.";
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Event and image created successfully!";
                    }
                }
                else
                {
                    TempData["SuccessMessage"] = "Event created successfully!";
                }

                return RedirectToAction(nameof(ManageEvents));
            }

            // 4. If creation fails, show the API error on the screen
            var errorMsg = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {errorMsg}");

            return View(model);
        }

       

        [HttpPost]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var response = await _api.DeleteAsync($"/api/events/{id}");

            if (response.IsSuccessStatusCode)
                TempData["SuccessMessage"] = "Event deleted successfully.";
            else
                TempData["ErrorMessage"] = "Failed to delete event.";

            return RedirectToAction(nameof(ManageEvents));
        }

        public async Task<IActionResult> Enrolments(int eventId)
        {
            if (!IsOrganiser()) return RedirectToAction("Login", "Account");

            var enrolments = await _api.GetAsync<List<EnrolmentViewModel>>($"/api/events/{eventId}/enrolments");
            ViewBag.EventId = eventId;

            return View(enrolments ?? new List<EnrolmentViewModel>());
        }
    }
}