using PracticaBanco.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Extension
{
    public class ComisionLocalStrategy : IComisionStrategy
    {
        public decimal CalcularComision(decimal monto)
        {
            return 0;
        }
    }
}
