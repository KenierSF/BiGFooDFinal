using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; }


        public bool ValidatePassoword(string pw)
        {
            bool authorized = false;

            if (string.IsNullOrEmpty(pw))
            {
                authorized = true;
            }

            return authorized;
        }
    }//Fin del class
}//Fin del namespace
