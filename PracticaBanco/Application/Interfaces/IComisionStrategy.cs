using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Interfaces
{
    public interface IComisionStrategy
    {
        public decimal CalcularComision(decimal monto);
    }
}
