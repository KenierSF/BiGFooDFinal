using System;
using System.Net.Http;

namespace DAL
{
   public class ControlAPIsBigFood
    {

    
        // Método para establecer enlace con la API_Security en producción
        public HttpClient IniciarApiSecurity()

        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;
            var client = new HttpClient();
            client.BaseAddress = new Uri("http://APISECURITYOFICIAL.somee.com/");
            return client;
        }
   


    


        // Método para establecer enlace con la API_BigFood (local o según configuración)
        public HttpClient IniciarApiBigFood()
        {
            // Permitir la validación insegura del certificado (solo para desarrollo local)
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

            HttpClient client = new HttpClient(handler);
            client.BaseAddress = new Uri("http://ApiBigFood01.somee.com/");
            return client;
        }
   }//Fin namespace
}//Fin del class
