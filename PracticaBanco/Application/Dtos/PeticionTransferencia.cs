using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Application.Dtos
{
    public record PeticionTransferencia(int CuentaOrigenId, int CuentaDestinoId, decimal Monto, bool EsInterbancaria);
}
