using System.Text;
using System.Text.Json;
using _4.WebPruebaUsuario.Models;
using Microsoft.AspNetCore.Mvc;

namespace _4.WebPruebaUsuario.Controllers
{
    // Controlador de Usuarios creado por Brayan Figueroa
    // Se encarga de consumir la API del backend usando HttpClient
    public class UsuariosController : Controller
    {
        // URL de mi API (Backend)
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "https://localhost:7077/api/usuario";

        public UsuariosController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ==================== CRUD ==================== //

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(_apiUrl);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var usuarios = JsonSerializer.Deserialize<List<Usuario>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(usuarios);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(_apiUrl, content);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "No se pudo crear el usuario. Intente nuevamente.");
            }
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var usuario = JsonSerializer.Deserialize<Usuario>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                usuario.Id = id;
                var json = JsonSerializer.Serialize(usuario);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_apiUrl}/{id}", content);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "No se pudo actualizar el usuario. Intente nuevamente.");
            }
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var usuario = JsonSerializer.Deserialize<Usuario>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(usuario);
        }

        // POST: Usuarios/DeleteConfirmed/5
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            // Si falla, recargar datos del usuario y mostrar error
            var usuarioResponse = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (!usuarioResponse.IsSuccessStatusCode)
                return NotFound();

            var json = await usuarioResponse.Content.ReadAsStringAsync();
            var usuario = JsonSerializer.Deserialize<Usuario>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            ModelState.AddModelError("", "No se pudo eliminar el usuario. Intente nuevamente.");
            return View("Delete", usuario);
        }
    }
}
