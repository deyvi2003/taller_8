
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Front_Login.Models;

namespace Front_Login.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly HttpClient _http;

        // Ajusta esta URL al backend de Spring usado en clases
        private const string ApiBase = "http://localhost:8080/api/usuarios";

        public UsuariosController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient();
        }

        // GET: /Usuarios
        public async Task<IActionResult> Index()
        {
            var list = await GetUsuariosAsync();
            return View(list);
        }

        // GET: /Usuarios/Create
        [HttpGet]
        public IActionResult Create() => View(new Usuario());

        // POST: /Usuarios/Create
        [HttpPost]
        public async Task<IActionResult> Create(Usuario model)
        {
            if (!ModelState.IsValid) return View(model);
            var ok = await PostAsync(ApiBase, model);
            if (!ok) { ViewBag.Error = "No se pudo registrar el usuario."; return View(model); }
            return RedirectToAction(nameof(Index));
        }

        // GET: /Usuarios/Get/{id}  -> usado por AJAX para precargar formulario de edición
        [HttpGet]
        public async Task<IActionResult> Get(int id)
        {
            var usuario = await GetUsuarioAsync(id);
            if (usuario == null) return NotFound();
            return Json(usuario);
        }

        // PUT: /Usuarios/Edit  -> recibe JSON desde fetch()
        [HttpPut]
        public async Task<IActionResult> Edit([FromBody] Usuario model)
        {
            if (model == null || model.IdUsuario <= 0) return BadRequest();
            var ok = await PutAsync($"{ApiBase}/{model.IdUsuario}", model);
            if (!ok) return StatusCode(500, "No se pudo actualizar.");
            return Ok(new { ok = true });
        }

        // DELETE: /Usuarios/Delete/{id} -> invocado por fetch()
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0) return BadRequest();
            var resp = await _http.DeleteAsync($"{ApiBase}/{id}");
            if (!resp.IsSuccessStatusCode)
                return StatusCode((int)resp.StatusCode, await resp.Content.ReadAsStringAsync());
            return Ok(new { ok = true });
        }

        // Helpers
        private async Task<List<Usuario>> GetUsuariosAsync()
        {
            var resp = await _http.GetAsync(ApiBase);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<Usuario>>(json) ?? new List<Usuario>();
            return list;
        }

        private async Task<Usuario?> GetUsuarioAsync(int id)
        {
            var resp = await _http.GetAsync($"{ApiBase}/{id}");
            if (!resp.IsSuccessStatusCode) return null;
            var json = await resp.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Usuario>(json);
        }

        private async Task<bool> PostAsync(string url, object body)
        {
            var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            var resp = await _http.PostAsync(url, content);
            return resp.IsSuccessStatusCode;
        }

        private async Task<bool> PutAsync(string url, object body)
        {
            var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            var resp = await _http.PutAsync(url, content);
            return resp.IsSuccessStatusCode;
        }
    }
}
