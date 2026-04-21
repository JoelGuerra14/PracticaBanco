using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticaBanco.Application.Dtos;
using PracticaBanco.Domain.Entities;

namespace PracticaBancoWeb.Controllers
{
    public class TransferenciaController : Controller
    {
        private readonly HttpClient _httpClient;

        public TransferenciaController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7171/api/");
        }

        public async Task<IActionResult> Transferir()
        {
            var cuentas = await _httpClient.GetFromJsonAsync<List<Cuenta>>("cuenta/ObtenerTodasLasCuentas");
            ViewBag.Cuentas = cuentas;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Transferir(PeticionTransferencia peticion)
        {
            var response = await _httpClient.PostAsJsonAsync("Transferencia", peticion);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", "Cuenta");
            }

            var cuentas = await _httpClient.GetFromJsonAsync<List<Cuenta>>("cuenta/ObtenerTodasLasCuentas");
            ViewBag.Cuentas = cuentas;

            ModelState.AddModelError("", "Error al realizar la transferencia.");
            return View(peticion);
        }
    }
}
