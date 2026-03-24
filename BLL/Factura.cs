using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Factura
    {
        public int numFactura { get; set; } // <= importante para futuras modificaciones o consistencia con el backend

        public DateTime fecha { get; set; }
        public string codCliente { get; set; }
        public decimal subtotal { get; set; }
        public decimal montoDescuento { get; set; }
        public decimal montoImpuesto { get; set; }
        public decimal? total { get; set; }
        public string estado { get; set; }
        public string usuario { get; set; }
        public string tipoPago { get; set; }
        public string condicion { get; set; }
        public List<DetalleFactura> detalles { get; set; }
    }//Fin del class
}//Fin del namespace
