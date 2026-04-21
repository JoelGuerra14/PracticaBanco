using PracticaBanco.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Persistence.Interfaces
{
    public interface ICuentaRepository
    {
        Task<Cuenta> ObtenerPorIDAsync(int id);
        Task ActualizarCuentaAsync(Cuenta cuenta);

        Task<IEnumerable<Cuenta>> ObtenerTodasAsync();
        Task CrearCuentaAsync(Cuenta cuenta);
        Task EliminarCuentaAsync(int id);
    }
}
