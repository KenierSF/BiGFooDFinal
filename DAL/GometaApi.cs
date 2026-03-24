using System;
using System.Net.Http;

namespace DAL
{
    public class GometaApi
    {
        public HttpClient InicializarAPI()
        {
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri("https://apis.gometa.org/cedulas/");
            return client;
        }
    
    }//Fin del class
}//Fin del names

