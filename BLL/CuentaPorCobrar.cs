using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CuentaPorCobrar
    {
        
        public int NumFactura { get; set; }

        public string CodCliente { get; set; }

        public DateTime FechaFactura { get; set; }

        public DateTime FechaRegistro { get; set; }

        public decimal MontoFactura { get; set; }

        public string Usuario { get; set; }

        public string Estado { get; set; }
    }//Fin del class
}//Fin del namespace
