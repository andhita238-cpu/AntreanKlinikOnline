using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace AntreanKlinikClient.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            // Port API kamu (7117)
            _httpClient.BaseAddress = new Uri("https://localhost:7117/");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var payload = new { Username = username, Password = password };
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", payload);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Username atau Password salah!";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            HttpContext.Session.SetString("Username", root.GetProperty("username").GetString() ?? "");
            HttpContext.Session.SetString("Role", root.GetProperty("role").GetString() ?? "");

            return RedirectToAction("Index", "Antrean");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}