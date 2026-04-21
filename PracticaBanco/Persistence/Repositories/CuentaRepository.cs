using PracticaBanco.Domain.Entities;
using PracticaBanco.Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Persistence.Repositories
{
    public class CuentaRepository : ICuentaRepository
    {
        private readonly List<Cuenta> _listaCuentas;
        
        public CuentaRepository()
        {
            _listaCuentas = new List<Cuenta>
            {
                new Cuenta {Id = 1, Nombre = "Joel", Balance = 5000m, Banco = "Banreservas"},
                new Cuenta {Id = 2, Nombre = "Yor", Balance = 1000m, Banco = "Banreservas"},
                new Cuenta {Id = 3, Nombre = "Joaquin", Balance = 2000m, Banco = "Popular"}
            };
        }
        public Task<Cuenta> ObtenerPorIDAsync(int id)
        {
            var cuenta = _listaCuentas.FirstOrDefault(c => c.Id == id);

            if (cuenta == null)
            {
                throw new Exception("Cuenta no encontrada");
            }

            return Task.FromResult(cuenta);
        }
        public async Task ActualizarCuentaAsync(Cuenta cuenta)
        {
            var cVieja = await ObtenerPorIDAsync(cuenta.Id);

            cVieja.Nombre = cuenta.Nombre;
            cVieja.Balance = cuenta.Balance;
            cVieja.Banco = cuenta.Banco;
        }

        public Task<IEnumerable<Cuenta>> ObtenerTodasAsync()
        {
            return Task.FromResult(_listaCuentas.AsEnumerable());
        }

        public Task CrearCuentaAsync(Cuenta cuenta)
        {
            cuenta.Id = _listaCuentas.Any() ? _listaCuentas.Max(c => c.Id) + 1 : 1;
            _listaCuentas.Add(cuenta);

            return Task.CompletedTask;
        }

        public async Task EliminarCuentaAsync(int id)
        {
            var cuenta = await ObtenerPorIDAsync(id);
            _listaCuentas.Remove(cuenta);
        }
    }
}
