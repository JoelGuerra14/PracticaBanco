using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PracticaBanco.Application.Dtos;
using PracticaBanco.Application.Interfaces;

namespace BancoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransferenciaController : ControllerBase
    {
        private readonly ITransferenciaService _transferenciaService;

        public TransferenciaController(ITransferenciaService transferenciaService)
        {
            _transferenciaService = transferenciaService;
        }

        [HttpPost]
        public async Task<IActionResult> RealizarTransferencia([FromBody] PeticionTransferencia peticion)
        {
            var resultado = await _transferenciaService.EjecutarTransferencia(peticion);

            if (!resultado.Exito)
                return BadRequest(resultado.Mensaje);

            return Ok(resultado);
        }
    }
}
