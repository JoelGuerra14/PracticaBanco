using PracticaBanco.Application.Dtos;
using PracticaBanco.Application.Interfaces;
using PracticaBanco.Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Services
{
    public class TransferenciaService : ITransferenciaService
    {
        ICuentaRepository _cuentaRepository;
        IComisionFactory _comFactory;
        public TransferenciaService(ICuentaRepository repository, IComisionFactory comisionFactory) 
        {
            _cuentaRepository = repository;
            _comFactory = comisionFactory;
        }
        public async Task<ResultadoTransferencia> EjecutarTransferencia(PeticionTransferencia peticion)
        {
            if (peticion.Monto <= 0) 
            {
                return new ResultadoTransferencia(false, "El monto debe de ser mayor a cero");
            }
            var cuentaOrigen = await _cuentaRepository.ObtenerPorIDAsync(peticion.CuentaOrigenId);

            var cuentaDestino = await _cuentaRepository.ObtenerPorIDAsync(peticion.CuentaDestinoId);

            var estrategia = _comFactory.ObtenerEstrategia(peticion.EsInterbancaria);
            var comision = estrategia.CalcularComision(peticion.Monto);

            if (cuentaOrigen.Balance < peticion.Monto + comision) 
            {
                return new ResultadoTransferencia(false, "Saldo Insuficiente");
            }

            cuentaOrigen.Balance -= (peticion.Monto + comision);
            cuentaDestino.Balance += peticion.Monto;

            await _cuentaRepository.ActualizarCuentaAsync(cuentaOrigen);
            await _cuentaRepository.ActualizarCuentaAsync(cuentaDestino);

            return new ResultadoTransferencia(true, "Transferencia realizada exitosamente");
        }
    }
}
