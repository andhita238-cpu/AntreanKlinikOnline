using AntreanKlinikClient.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace AntreanKlinikClient.Controllers
{
    public class AntreanController : Controller
    {
        private readonly HttpClient _httpClient;

        public AntreanController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            // Sesuaikan port dengan Web API kamu
            _httpClient.BaseAddress = new Uri("https://localhost:7117/");
        }

        // Cek apakah user sudah login
        private bool IsLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("Username"));

        // 1. READ (Menampilkan semua data antrean)
        public async Task<IActionResult> Index()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Auth");

            var response = await _httpClient.GetAsync("api/antrean");
            if (!response.IsSuccessStatusCode)
                return View(new List<AntreanViewModel>());

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<List<AntreanViewModel>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(data);
        }

        // 2. CREATE (Tampilkan Form Tambah)
        public IActionResult Create()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Auth");
            return View();
        }

        // 2. CREATE (Kirim Data Baru ke API)
        [HttpPost]
        public async Task<IActionResult> Create(AntreanViewModel model)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Auth");

            var response = await _httpClient.PostAsJsonAsync("api/antrean", model);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = "Gagal menambah antrean (pastikan ID dan nomor antrean valid).";
            return View(model);
        }

        // 3. EDIT (Tampilkan Form Ubah)
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Auth");

            var response = await _httpClient.GetAsync($"api/antrean/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<AntreanViewModel>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(data);
        }

        // 3. EDIT (Kirim Perubahan ke API)
        [HttpPost]
        public async Task<IActionResult> Edit(AntreanViewModel model)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Auth");

            var response = await _httpClient.PutAsJsonAsync($"api/antrean/{model.IdAntrean}", model);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ViewBag.Error = "Gagal mengubah data antrean.";
            return View(model);
        }

        // 4. DELETE (Hapus Data)
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsLoggedIn()) return RedirectToAction("Login", "Auth");

            await _httpClient.DeleteAsync($"api/antrean/{id}");
            return RedirectToAction("Index");
        }
    }
}