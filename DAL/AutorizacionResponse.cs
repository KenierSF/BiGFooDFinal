using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class AutorizacionResponse
    {
        //variable para almacenar el  token
        public string Token { get; set; }

        //True  autorizado
        public bool Resultado { get; set; }

        //Texto del mensaje
        public string Msj { get; set; }
    }
}
