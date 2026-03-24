using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Windows.Forms;
using BLL;
using BLL.BLL;
using DAL;
using Newtonsoft.Json;

namespace BigFoods
{
    public partial class FrmClientes : Form
    {

        //Se instancia el servicio
        private ControlAPIsBigFood _client = new ControlAPIsBigFood();

        // Cliente HTTP para hacer solicitudes a la API
        private HttpClient _api;

        public FrmClientes()
        {
            InitializeComponent();

            // Inicializa el cliente API
            _api = _client.IniciarApiBigFood();


            // Conecta el evento de carga del formulario
            this.Load += FrmClientes_Load;
        }

        // Evento al cargar el formulario
        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarClientes(); // Carga la lista de clientes al abrir el formulario
        }

        // Método asíncrono para cargar los clientes
        private async void CargarClientes(string filtro = "")
        {
            try
            {
                // Establece el encabezado de autorización con el token
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Determina el endpoint a usar según si se aplica un filtro o no
                string endpoint = string.IsNullOrWhiteSpace(filtro)
                    ? "Clientes/Listado"
                    : $"Clientes/BuscarNombre?nombre={filtro}";

                // Realiza la solicitud HTTP GET
                HttpResponseMessage response = await _api.GetAsync(endpoint);

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, procesa los datos
                    string json = await response.Content.ReadAsStringAsync();
                    List<Cliente> listaClientes = JsonConvert.DeserializeObject<List<Cliente>>(json);

                    // Filtra los clientes si hay un usuario actual, excluyendo el usuario actual
                    if (FrmPrincipal.UsuarioActual != null)
                    {
                        listaClientes = listaClientes
                            .Where(c => !c.Usuario.Equals(FrmPrincipal.UsuarioActual.Login, StringComparison.OrdinalIgnoreCase))
                            .ToList();
                    }

                    // Actualiza el DataGridView con la lista de clientes
                    dgtClientes.DataSource = null;
                    dgtClientes.DataSource = listaClientes;
                    dgtClientes.AutoResizeColumns();
                }
                else
                {
                    // Muestra un mensaje si no se pudo cargar la lista de clientes
                    MessageBox.Show("No se pudo cargar la lista de clientes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción y muestra el error
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento al cambiar el texto en el campo de búsqueda por nombre
        private void txtNombreCliente_TextChanged(object sender, EventArgs e)
        {
            // Vuelve a cargar los clientes con el filtro aplicado
            CargarClientes(txtNombreCliente.Text.Trim()); 
        }

        // Evento para abrir el formulario de agregar cliente
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            try
            {
                FrmAgregarClientes frm = new FrmAgregarClientes();

                // Indica que es para agregar un cliente
                frm.funcion = 0;

                // Muestra el formulario de agregar cliente
                frm.ShowDialog();

                // Libera recursos del formulario
                frm.Dispose();

                // Vuelve a cargar la lista de clientes después de agregar
                CargarClientes(); 
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción al abrir el formulario de agregar cliente
                MessageBox.Show("Error al abrir el formulario de agregar: " + ex.Message);
            }
        }

        // Evento para editar un cliente
        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica si hay una fila seleccionada en el DataGridView
                if (dgtClientes.SelectedRows.Count > 0)
                {
                    //Se cargan los datos del cliente seleccionado                    
                    Cliente clienteSeleccionado = dgtClientes.SelectedRows[0].DataBoundItem as Cliente;

                    //Se verifica la existencia
                    if (clienteSeleccionado == null)
                    {
                        MessageBox.Show("No se pudo obtener los datos del cliente.");
                        return;
                    }

                    // Abre el formulario para editar el cliente seleccionado
                    FrmAgregarClientes frm = new FrmAgregarClientes();

                    // Indica que es para editar
                    frm.funcion = 1; 
                    frm.cliente = clienteSeleccionado;

                    // Muestra el formulario
                    frm.ShowDialog();

                    // Libera recursos del formulario
                    frm.Dispose();

                    // Vuelve a cargar la lista de clientes después de editar
                    CargarClientes(); 
                }
                else
                {
                    // Si no hay cliente seleccionado, muestra un mensaje
                    MessageBox.Show("Seleccione un cliente para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción al intentar editar un cliente
                MessageBox.Show("Error al editar cliente: " + ex.Message);
            }
        }

        // Evento para eliminar un cliente
        private async void btnEliminarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica si hay una fila seleccionada en el DataGridView
                if (dgtClientes.SelectedRows.Count > 0)
                {
                    string cedula = dgtClientes.SelectedRows[0].Cells["CedulaLegal"].Value.ToString();

                    // Pide confirmación para eliminar el cliente
                    DialogResult confirm = MessageBox.Show($"¿Desea eliminar al cliente con cédula: {cedula}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.No) return;

                    // Establece el encabezado de autorización con el token
                    _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                    // Realiza la solicitud HTTP DELETE para eliminar el cliente
                    HttpResponseMessage response = await _api.DeleteAsync($"Clientes/EliminarCliente?cedulaLegal={cedula}");

                    if (response.IsSuccessStatusCode)
                    {
                        // Si la eliminación es exitosa, muestra un mensaje y recarga la lista de clientes
                        MessageBox.Show("Cliente eliminado correctamente.");
                        CargarClientes();
                    }
                    else
                    {
                        // Si ocurre un error, muestra un mensaje de error
                        MessageBox.Show("Error al eliminar cliente.");
                    }
                }
                else
                {
                    // Si no se ha seleccionado un cliente, muestra un mensaje
                    MessageBox.Show("Seleccione un cliente para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción durante el proceso de eliminación
                MessageBox.Show("Error al eliminar cliente: " + ex.Message);
            }
            CargarClientes();
        }

        // Evento para cerrar el formulario
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }

        // Evento para agregar un cliente
        private void btnAgregar_Click_3(object sender, EventArgs e)
        {
            //Redirecciona al frm agregar clientes
            FrmAgregarClientes frmAgregarClientes = new FrmAgregarClientes();
            frmAgregarClientes.ShowDialog();
            frmAgregarClientes.Dispose();
        }

        // Evento para cerrar el formulario
        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }
    }
}
