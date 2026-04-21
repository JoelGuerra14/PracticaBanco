using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaBanco.Domain.Entities
{
    public class Cuenta
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Balance { get; set; }
        public string Banco { get; set; }

        public Cuenta() { }
        public Cuenta(int id, string n, decimal b, string ban)
        {
            Id = id;
            Nombre = n;
            Balance = b;
            Banco = ban;
        }

    }

}
