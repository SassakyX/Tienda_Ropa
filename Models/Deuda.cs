using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pruebaventas.Models
{
    public class Deuda
    {
        public DateTime FechaDeuda { get; set; }
        public DateTime? FechaUltimoPago { get; set; }
        public string Dni { get; set; }

        public string Telefono { get; set; }

        public decimal Deudatotal { get; set; } 
    }
}
