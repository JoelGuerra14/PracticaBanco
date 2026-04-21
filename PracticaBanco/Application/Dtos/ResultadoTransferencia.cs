using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Dtos
{
    public record ResultadoTransferencia(bool Exito, string Mensaje, string CodigoReferencia = null);
}
