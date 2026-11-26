using Microsoft.AspNetCore.Mvc;
using RaceDay.MVC.ViewModels;
using RaceDay.MVC.Services;

namespace RaceDay.MVC.Controllers
{
    public class HomeController(ApiClient api) : Controller
    {
        private readonly ApiClient _api = api;

        public async Task<IActionResult> Index()
        {
            var events = await _api.GetAsync<List<EventViewModel>>("/api/events");
            return View(events ?? []);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ev = await _api.GetAsync<EventViewModel>($"/api/events/{id}");
            if (ev == null) return NotFound();

            return View(ev);
        }
    }
}