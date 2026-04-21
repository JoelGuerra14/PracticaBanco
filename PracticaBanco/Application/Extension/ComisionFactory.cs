using PracticaBanco.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Extension
{
    public class ComisionFactory : IComisionFactory
    {
        public IComisionStrategy ObtenerEstrategia(bool esInterbancaria)
        {
            if (esInterbancaria) 
            {
                return new ComisionInterbancariaStrategy();
            }

            return new ComisionLocalStrategy();
        }
    }
}
