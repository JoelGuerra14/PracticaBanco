using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticaBanco.Application.Dtos;
using PracticaBanco.Domain.Entities;
using System.Threading.Tasks;

namespace PracticaBancoWeb.Controllers
{
    public class CuentaController : Controller
    {

        private readonly HttpClient _httpClient;

        public CuentaController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7171/api/");
        }

        // GET: CuentaController
        public async Task<IActionResult> Index()
        {
            var cuentas = await _httpClient.GetFromJsonAsync<List<Cuenta>>("cuenta/ObtenerTodasLasCuentas");
            return View(cuentas);
        }

        // GET: CuentaController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CuentaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cuenta nuevaCuenta)
        {
            if (!ModelState.IsValid)
            {
                return View(nuevaCuenta);
            }

            var response = await _httpClient.PostAsJsonAsync("cuenta/CrearCuenta", nuevaCuenta);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "No se pudo crear la cuenta.");
            return View(nuevaCuenta);
        }

        // Delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.PostAsync($"cuenta/BorrarCuenta/{id}", null);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View("Error");
        }

    }
}
