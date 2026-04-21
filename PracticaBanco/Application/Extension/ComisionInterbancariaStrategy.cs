using PracticaBanco.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Extension
{
    public class ComisionInterbancariaStrategy : IComisionStrategy
    {
        decimal PorcentajeComision = 0.05M;
        public decimal CalcularComision(decimal monto)
        {
            return monto * PorcentajeComision;
        }
    }
}
