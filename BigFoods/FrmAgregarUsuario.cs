using BLL;
using DAL;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Windows.Forms;

namespace BigFoods
{
    public partial class FrmAgregarUsuario : Form
    {
        //Se inicaliza el servicio
        private ControlAPIsBigFood apiControl = new ControlAPIsBigFood();

        // Cliente HTTP para la API de seguridad
        private HttpClient _api; 

        // Constructor
        public FrmAgregarUsuario()
        {
            InitializeComponent();

            //Se inicializa la api
            _api = apiControl.IniciarApiSecurity(); 
        }

        // Evento al hacer clic en el botón de agregar usuario
        private async void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                //Recolección de datos desde los campos del formulario
                string login = txtNombreUsuario.Text.Trim();
                string pass = txtContraseña.Text.Trim();
                string confirm = txtConfirmarContraseña.Text.Trim();
                string estado = cbxEstado.SelectedItem?.ToString();

                //Validación básica de los campos
                if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass) || string.IsNullOrWhiteSpace(estado))
                {
                    // Si algún campo obligatorio está vacío, muestra un mensaje de advertencia
                    MessageBox.Show("Por favor complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Verifica si las contraseñas coinciden
                if (!pass.Equals(confirm))
                {
                    // Si las contraseñas no coinciden, muestra un mensaje de advertencia
                    MessageBox.Show("Las contraseñas no coinciden.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Crea el objeto Usuario
                Usuario nuevo = new Usuario
                {
                    Login = login,
                    Password = pass,
                    FechaRegistro = DateTime.Now,
                    Estado = estado
                };

                //Configura la autorización para la solicitud HTTP
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                //Serializa el objeto Usuario a formato JSON
                string json = JsonConvert.SerializeObject(nuevo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                //Envía la solicitud POST para agregar el nuevo usuario
                HttpResponseMessage response = await _api.PostAsync("Usuarios/GuradarUsuario", content);

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, muestra un mensaje de éxito y cierra el formulario
                    string msg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Usuario agregado: " + msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cierra el formulario
                    this.Close(); 
                }
                else
                {
                    // Si la respuesta no es exitosa, muestra el error recibido de la API
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Error: " + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre una excepción inesperada, captura el error y muestra un mensaje crítico
                MessageBox.Show("Error: " + ex.Message, "Error crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento al hacer clic en el ícono de cerrar el formulario
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close();
        }

        // Evento adicional para cerrar el formulario, similar al anterior
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }
    }
}
