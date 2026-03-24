using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BigFoods
{
    public partial class FrmRestablecerCon : Form
    {
        // Cliente HTTP para interactuar con la API
        private HttpClient _api;

        // Constructor del formulario
        public FrmRestablecerCon()
        {
            InitializeComponent(); // Inicializa los componentes gráficos del formulario

            // Configura HttpClient con validación de certificado desactivada (solo para desarrollo)
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) => true;

            // Inicializa el cliente HTTP
            _api = new HttpClient(handler);

            // Configura la URL base para la API
            _api.BaseAddress = new Uri("https://localhost:7209/"); 
        }

        // Evento para manejar el clic en el botón de restablecer contraseña
        private async void btnRestablecer_Click(object sender, EventArgs e)
        {
            // Obtener los valores del formulario
            // Login ingresado por el usuario
            string login = txtUsuario.Text.Trim();

            // Nueva contraseña ingresada
            string nuevaPassword = txtNuevaContraseña.Text.Trim(); 

            // Validar si los campos no están vacíos
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(nuevaPassword))
            {
                MessageBox.Show("Por favor, ingresa tanto el login como la nueva contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Si los campos están vacíos, salir de la función
                return; 
            }

            // Validar que la nueva contraseña tenga al menos 8 caracteres
            if (nuevaPassword.Length < 8)
            {
                MessageBox.Show("La nueva contraseña debe tener al menos 8 caracteres.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Si la contraseña no cumple con la longitud mínima, salir de la función
                return; 
            }

            try
            {
                // Construir la URL con los parámetros de la solicitud (login y nueva contraseña)
                string url = $"Usuarios/RestablecerContraseña?login={login}&nuevaPassword={nuevaPassword}";

                // Enviar una solicitud POST a la API con el cuerpo vacío
                var response = await _api.PostAsync(url, new StringContent(string.Empty));

                // Si la respuesta es exitosa
                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync(); // Leer la respuesta de la API
                    MessageBox.Show(result, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information); // Mostrar el mensaje de la respuesta

                    // Si el mensaje contiene "éxito", cerramos el formulario
                    if (result.Contains("éxito"))
                    {
                        // Cerrar el formulario de restablecimiento de contraseña
                        this.Close();
                    }
                }
                else
                {
                    // Si no fue exitosa, mostrar un mensaje de error
                    MessageBox.Show("Error al restablecer la contraseña. Intenta nuevamente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones: si ocurre un error al hacer la solicitud, mostrar el error
                MessageBox.Show($"Error inesperado: {ex.Message}\nInner: {ex.InnerException?.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para manejar el clic en el botón de cancelar (cierra el formulario)
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Cierra el formulario sin hacer nada
            this.Close(); 
        }
    }
}
