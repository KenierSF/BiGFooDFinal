using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DAL;
using Newtonsoft.Json;

namespace BigFoods
{
    public partial class FrmLogin : Form
    {
        // Variable para manejar las referencias API de BigFood
        private ControlAPIsBigFood _cliente = new ControlAPIsBigFood();


        // Cliente HTTP para usar las APIs
        private HttpClient _api = null;

        public FrmLogin()
        {
            InitializeComponent(); 
           
            // Inicializa el cliente HTTP para la API de seguridad
            _api = _cliente.IniciarApiSecurity();
        }


        // Evento al hacer clic en el botón cancelar (salir de la aplicación)
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            // Termina la aplicación inmediatamente
            Environment.Exit(0); 
        }

     
        // Evento al hacer clic en el botón de iniciar sesión
        private async void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                // Llama al método para autenticar al usuario con las credenciales proporcionadas
                AutorizacionResponse autorizacionResponse = await AutenticarUsuario(this.txtUsuario.Text.Trim(), this.txtContraseña.Text.Trim());

                if (autorizacionResponse != null)
                {
                    // Si la autenticación es exitosa, procesamos el token recibido
                    if (autorizacionResponse.Resultado == true)
                    {
                        FrmPrincipal.token = autorizacionResponse.Token; // Asignamos el token de autenticación

                        //Llamada para obtener los datos del usuario logueado
                        Usuario usuarioActual = await ObtenerUsuarioPorLogin(txtUsuario.Text.Trim());
                        if (usuarioActual != null)
                        {
                            FrmPrincipal.UsuarioActual = usuarioActual; // Asignamos el usuario actual
                            this.Close(); // Cerramos el formulario de login
                        }
                        else
                        {
                            // Si no se puede obtener la información del usuario, mostramos un error
                            MessageBox.Show("No se pudo obtener la información del usuario actual.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        // Si el usuario o la contraseña son incorrectos, mostramos un mensaje de error
                        MessageBox.Show("Usuario o password incorrecto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Si no se pudo conectar con la API, mostramos un mensaje de error
                    MessageBox.Show("Error al conectar con la API", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier error inesperado y muestra un mensaje de error
                MessageBox.Show("Error en login: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para restablecer la contraseña (abre el formulario correspondiente)
        private void btnRestablecerContraseña_Click(object sender, EventArgs e)
        {
            try
            {
                // Se crea una instancia del formulario para restablecer la contraseña
                FrmRestablecerCon restablecerCon = new FrmRestablecerCon();

                // Muestra el formulario de forma modal (bloquea la ventana principal hasta que se cierre)
                restablecerCon.ShowDialog();

                // Después de cerrar el formulario de restablecimiento, liberamos los recursos
                restablecerCon.Dispose();
            }
            catch (Exception ex)
            {
                // Si ocurre un error al abrir el formulario de restablecer contraseña, mostramos un mensaje de error
                MessageBox.Show("Error al abrir el formulario de restablecer contraseña: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para obtener los detalles del usuario mediante el login
        private async Task<Usuario> ObtenerUsuarioPorLogin(string login)
        {
            try
            {
                // Se establece el token de autorización en el encabezado de la solicitud HTTP
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Realiza la solicitud HTTP GET para obtener el usuario por su login
                HttpResponseMessage response = await _api.GetAsync($"Usuarios/BuscarLogin?pLogin={login}");

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, deserializa el JSON recibido
                    string json = await response.Content.ReadAsStringAsync();
                    List<Usuario> lista = JsonConvert.DeserializeObject<List<Usuario>>(json);

                    // Retorna el primer usuario encontrado (suponiendo que el login es único)
                    return lista.FirstOrDefault(); 
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un error al obtener los datos del usuario, mostramos un mensaje de error
                MessageBox.Show("Error al obtener el usuario actual: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Si no se encuentra el usuario o ocurre un error, retorna null
            return null;
        }

        // Método para autenticar al usuario
        public async Task<AutorizacionResponse> AutenticarUsuario(string login, string password)
        {
            try
            {
                AutorizacionResponse authorized = null;

                // Realiza la solicitud GET a la API para autenticar al usuario con el login y la contraseña
                HttpResponseMessage response = await _api.GetAsync($"Usuarios/Autenticar?login={login}&password={password}");

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, deserializa el JSON de la respuesta
                    var resultado = await response.Content.ReadAsStringAsync();
                    authorized = JsonConvert.DeserializeObject<AutorizacionResponse>(resultado);
                }

                // Retorna el objeto AutorizacionResponse con el resultado de la autenticación
                return authorized; 
            }
            catch (Exception ex)
            {
                // Si ocurre un error durante la autenticación, lanza una excepción
                throw new Exception("Error al autenticar el usuario", ex);
            }
        }

        // Evento al cerrar el formulario (se valida el token)
        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Si el token es null, significa que el usuario no ha iniciado sesión, por lo que cerramos la aplicación
            if (FrmPrincipal.token == null)
            {
                // Cierra la aplicación si no se ha iniciado sesión
                Application.Exit(); 
            }
        }

       
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

    }
}
