using BLL;
using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices.ComTypes;
using System.Linq;  // Necesario para usar FirstOrDefault

namespace BigFoods
{
    public partial class FrmUsuarios : Form
    {
        // Instancia para conectar con la API
        private ControlAPIsBigFood _client = new ControlAPIsBigFood();

        // Instancia para utilizar los métodos de la API
        private HttpClient _api;

        // Constructor del formulario
        public FrmUsuarios()
        {
            InitializeComponent();

            // Inicializa la API con el token de seguridad
            _api = _client.IniciarApiSecurity();  
        }

        // Evento que se ejecuta cuando el formulario se carga
        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            // Carga inicial de los usuarios
            CargarUsuarios();
        }

        // Evento que se ejecuta cuando el texto del campo "Nombre de Usuario" cambia
        private void txtNombreUsuario_TextChanged(object sender, EventArgs e)
        {
            // Obtiene el texto del campo de búsqueda y lo utiliza como filtro
            string filtro = txtNombreUsuario.Text.Trim();

            // Llama al método para cargar los usuarios con el filtro
            CargarUsuarios(filtro);
        }

        // Evento para agregar un nuevo usuario
        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            // Crea una nueva instancia del formulario de agregar usuario
            FrmAgregarUsuario frmAgregar = new FrmAgregarUsuario();

            // Muestra el formulario de manera modal
            frmAgregar.ShowDialog();

            // Libera recursos del formulario después de cerrarlo
            frmAgregar.Dispose();    

            // Recarga la lista de usuarios después de agregar uno nuevo
            CargarUsuarios();
        }

        // Este método parece estar vacío y no tiene implementación.
        private void FrmUsuarios_Load_1(object sender, EventArgs e) { }

        // Evento que se ejecuta al abrir el menú contextual del usuario
        private void ctxMenuUsuario_Opening(object sender, System.ComponentModel.CancelEventArgs e) { }

        // Evento para modificar un usuario desde el menú contextual
        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Obtiene el login del usuario seleccionado en el DataGridView
            var login = this.dgtUsuarios.SelectedRows[0].Cells["Login"].Value.ToString();

            // Crea una nueva instancia del formulario de modificación de usuario
            FrmModificarUsuario frmModificar = new FrmModificarUsuario(login);

            // Muestra el formulario de manera modal
            frmModificar.ShowDialog();

            // Libera recursos del formulario después de cerrarlo
            frmModificar.Dispose();     

            // Recarga la lista de usuarios después de la modificación
            CargarUsuarios();
        }

        // Carga los usuarios desde la API, con opción de filtrar por login si se proporciona un filtro
        private async void CargarUsuarios(string filtro = "")
        {
            try
            {
                // Configura el encabezado de autorización con el token actual
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Construye la URL para la solicitud, dependiendo de si se proporciona un filtro
                string endpoint = string.IsNullOrWhiteSpace(filtro)
                    ? "Usuarios/List"  
                    : $"Usuarios/BuscarLogin?pLogin={filtro}";  

                // Realiza una solicitud GET a la API para obtener los usuarios
                HttpResponseMessage response = await _api.GetAsync(endpoint);

                if (response.IsSuccessStatusCode)
                {
                    // Lee la respuesta como un JSON
                    string json = await response.Content.ReadAsStringAsync();
                    // Deserializa el JSON en una lista de usuarios
                    List<Usuario> listaUsuarios = JsonConvert.DeserializeObject<List<Usuario>>(json);

                    // Filtro adicional: excluye el usuario actual de la lista de usuarios
                    if (FrmPrincipal.UsuarioActual != null)
                    {
                        listaUsuarios = listaUsuarios
                            .Where(u => !u.Login.Equals(FrmPrincipal.UsuarioActual.Login, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }

                    // Actualiza el DataGridView con la lista de usuarios
                    dgtUsuarios.DataSource = null;
                    dgtUsuarios.DataSource = listaUsuarios;

                    // Ajusta automáticamente el tamaño de las columnas
                    dgtUsuarios.AutoResizeColumns();
                }
                else
                {
                    // Si la solicitud no fue exitosa, muestra un mensaje de error
                    MessageBox.Show("No se pudo cargar la lista de usuarios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre una excepción, muestra un mensaje de error
                MessageBox.Show("Error al cargar usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para eliminar un usuario de la API
        private async void EliminarUsuario(string login)
        {
            try
            {
                // Verifica que el login no esté vacío
                if (string.IsNullOrEmpty(login))
                {
                    MessageBox.Show("El login del usuario no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Solicita confirmación para eliminar el usuario
                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas eliminar este usuario?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.No)
                {
                    return;  // Si el usuario cancela, termina la ejecución
                }

                // Asigna el token para autorizar la solicitud de eliminación
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Realiza la solicitud DELETE a la API para eliminar el usuario
                HttpResponseMessage delete = await _api.DeleteAsync($"Usuarios/EliminarUsuario?login={login}");

                // Verifica si la solicitud fue exitosa
                if (delete.IsSuccessStatusCode)
                {
                    // Muestra un mensaje de éxito
                    MessageBox.Show($"Usuario {login} eliminado correctamente.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Si hubo un error, muestra el mensaje de error
                    string errorMessage = await delete.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error al eliminar el usuario: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un error inesperado, muestra el mensaje de error
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento que se ejecuta al hacer clic en el menú contextual "Eliminar" de un usuario
        private void eliminarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica si se ha seleccionado alguna fila en el DataGridView
                if (this.dgtUsuarios.SelectedRows.Count > 0)
                {
                    // Envía el login del usuario seleccionado para eliminarlo
                    this.EliminarUsuario(this.dgtUsuarios.SelectedRows[0].Cells["Login"].Value.ToString());

                    // Recarga la lista de usuarios después de eliminar
                    this.CargarUsuarios("");
                }
                else
                {
                    // Si no se selecciona ninguna fila, muestra un mensaje de error
                    throw new Exception("Seleccione la fila del usuario que desea eliminar");
                }
            }
            catch (Exception ex)
            {
                // Muestra el error en un cuadro de mensaje
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
