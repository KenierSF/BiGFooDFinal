using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using Newtonsoft.Json;
using DAL;

namespace BigFoods
{
    public partial class FrmModificarUsuario : Form
    {
        // Instancia para manejar las referencias a la API de BigFood
        private ControlAPIsBigFood _client = new ControlAPIsBigFood();

        // Cliente HTTP para realizar solicitudes a la API
        private HttpClient _api;

        // Variables internas para almacenar el login, ID del usuario y la fecha de registro original
        private string _login = null;

        // Guardado pero no editado (solo se usa para la modificación)
        private int _usuarioId = 0;

        // Para conservar la fecha de registro original del usuario
        private DateTime _fechaOriginal; 

        // Constructor que recibe el login del usuario que se va a modificar
        public FrmModificarUsuario(string login)
        {
            InitializeComponent();

            // Inicializa el cliente de la API para interactuar
            _api = _client.IniciarApiSecurity();

            // Asigna el login recibido al campo privado _login
            _login = login; 
        }

        // Evento al hacer clic en el ícono de cerrar
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }

        // Evento al cargar el formulario para mostrar los datos del usuario
        private async void FrmModificarUsuario_Load(object sender, EventArgs e)
        {
            try
            {
                // Se agrega el token de autenticación al encabezado de la solicitud
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Realiza la solicitud GET a la API para obtener los datos del usuario usando su login
                HttpResponseMessage response = await _api.GetAsync($"Usuarios/BuscarLogin?pLogin={_login}");

                // Si la respuesta es exitosa
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync(); // Lee el contenido de la respuesta

                    // Deserializa el JSON en una lista de usuarios (suponiendo que el login es único)
                    List<Usuario> usuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);

                    // Si se encuentra el usuario
                    if (usuarios != null && usuarios.Count > 0)
                    {
                        // Selecciona el primer usuario (único)
                        Usuario usuario = usuarios.First();

                        // Guarda los datos internos del usuario
                        // Guarda el ID del usuario (para futuras actualizaciones)
                        _usuarioId = usuario.Id;

                        // Guarda la fecha original de registro del usuario
                        _fechaOriginal = usuario.FechaRegistro; 

                        // Rellena los controles del formulario con los datos del usuario
                        txtNombreUsuario.Text = usuario.Login;
                        txtContraseña.Text = usuario.Password;
                        cbxEstado.Items.Clear();
                        cbxEstado.Items.Add("Activo");
                        cbxEstado.Items.Add("Inactivo");

                        // Asigna el estado del usuario
                        cbxEstado.SelectedItem = usuario.Estado; 

                        // Desactiva la edición del campo de login (no se puede modificar)
                        txtNombreUsuario.ReadOnly = true;
                    }
                    else
                    {
                        // Si no se encuentra el usuario, muestra un mensaje de advertencia
                        MessageBox.Show("No se encontró el usuario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    // Si la respuesta no es exitosa, muestra un mensaje de error
                    MessageBox.Show("No se pudo cargar los datos del usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre algún error en la carga de los datos del usuario, muestra un mensaje de error
                MessageBox.Show("Error al cargar datos del usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento al hacer clic en el botón de modificar usuario
        private async void btnModificarUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                // Recolecta los datos introducidos por el usuario en los controles
                string login = txtNombreUsuario.Text.Trim();
                string password = txtContraseña.Text.Trim();
                string estado = cbxEstado.SelectedItem?.ToString();

                // Verifica que todos los campos requeridos estén completos
                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(estado))
                {
                    // Si algún campo está vacío, muestra un mensaje de advertencia
                    MessageBox.Show("Por favor complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Pide confirmación antes de realizar la modificación
                var confirmar = MessageBox.Show("¿Desea guardar los cambios del usuario?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmar == DialogResult.No)

                    // Si el usuario no confirma, no hace nada
                    return; 

                // Crea un objeto Usuario con los datos modificados
                Usuario usuarioModificado = new Usuario
                {
                    // Usa el ID original del usuario
                    Id = _usuarioId, 
                    Login = login,
                    Password = password,
                    Estado = estado,
                    FechaRegistro = _fechaOriginal // Mantiene la fecha de registro original
                };

                // Establece el token de autenticación en el encabezado de la solicitud
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Convierte el objeto usuario modificado a formato JSON
                string json = JsonConvert.SerializeObject(usuarioModificado);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Realiza la solicitud PUT para actualizar el usuario
                HttpResponseMessage response = await _api.PutAsync("Usuarios/ModificarUsuario", content);

                // Si la respuesta es exitosa
                if (response.IsSuccessStatusCode)
                {
                    string mensaje = await response.Content.ReadAsStringAsync();
                    // Muestra un mensaje de éxito y cierra el formulario
                    MessageBox.Show("Usuario modificado correctamente.\n" + mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    // Si ocurre un error, muestra un mensaje con el error
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Error al modificar el usuario:\n" + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier error inesperado y muestra un mensaje de error
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
