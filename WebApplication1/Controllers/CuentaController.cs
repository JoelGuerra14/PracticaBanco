using Microsoft.AspNetCore.Mvc;
using PracticaBanco.Domain.Entities;
using PracticaBanco.Persistence.Interfaces;

namespace BancoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CuentaController : ControllerBase
    {

        private readonly ICuentaRepository _cuentaRepository;

        public CuentaController(ICuentaRepository cuentaRepository)
        {
            _cuentaRepository = cuentaRepository;
        }

        [HttpGet("ObtenerTodasLasCuentas")]
        public async Task<IActionResult> ObtenerCuentas()
        {
            var cuentas = await _cuentaRepository.ObtenerTodasAsync();
            return Ok(cuentas);
        }

        [HttpGet("ObtenerCuenta/{id}")]
        public async Task<IActionResult> ObtenerCuentaPorId(int id)
        {
            try
            {
                var cuenta = await _cuentaRepository.ObtenerPorIDAsync(id);
                return Ok(cuenta);
            }
            catch (Exception ex) 
            {
                return NotFound(ex.Message);
            }
            
        }

        [HttpPost("CrearCuenta")]
        public async Task<IActionResult> CrearCuenta([FromBody] Cuenta nuevaCuenta)
        {
            await _cuentaRepository.CrearCuentaAsync(nuevaCuenta);
            return CreatedAtAction(nameof(ObtenerCuentaPorId), new { id = nuevaCuenta.Id }, nuevaCuenta);
        }

        [HttpPost("BorrarCuenta/{id}")]
        public async Task<IActionResult> BorrarCuenta(int id)
        {
            try
            {
                await _cuentaRepository.EliminarCuentaAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

    }
}
