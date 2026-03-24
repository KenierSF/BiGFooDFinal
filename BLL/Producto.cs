using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BLL
{
    public class Producto
    {
        public string CodigoInterno { get; set; }
        public string CodigoBarra { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal Descuento { get; set; }
        public decimal Impuesto { get; set; }
        public string UnidadMedida { get; set; }
        public decimal PrecioCompra { get; set; }
        public int Existencia { get; set; }
        public string Usuario { get; set; }
    }//Fin del class
}//Fin del namespace

