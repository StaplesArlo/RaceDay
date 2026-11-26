using Microsoft.AspNetCore.Mvc;
using RaceDay.MVC.ViewModels;
using RaceDay.MVC.Services;
using RaceDay.API.Data;

namespace RaceDay.MVC.Controllers
{
    public class AccountController(ApiClient api) : Controller
    {
        private readonly ApiClient _api = api;

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = await _api.PostAsync("/api/auth/login", model);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result?.User != null)
                {
                    HttpContext.Session.SetInt32("UserID", result.User.UserID);
                    HttpContext.Session.SetInt32("Role", (int)result.User.Role);
                    HttpContext.Session.SetString("Email", result.User.Email);
                    HttpContext.Session.SetString("Firstname", result.User.Firstname);

                    if (result.User.Role == UserRole.Organiser) return RedirectToAction("ManageEvents", "Organiser");
                    return RedirectToAction("Index", "Home");
                }
            }

            ModelState.AddModelError("", "Invalid email or password.");
            return View(model);
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var response = await _api.PostAsync("/api/auth/register", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Registration successful. Please log in.";
                return RedirectToAction(nameof(Login));
            }

            ModelState.AddModelError("", "Registration failed. Email might already be in use.");
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "You have been successfully logged out.";
            return RedirectToAction("Index", "Home");
        }
    }
}