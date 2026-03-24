using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using BLL.BLL;
using DAL;
using Newtonsoft.Json;

namespace BigFoods
{
    public partial class FrmAgregarClientes : Form
    {

        // API para consulta de cédulas
        private GometaApi _gometa = new GometaApi();

        // Cliente para API de BigFood
        private ControlAPIsBigFood _client = new ControlAPIsBigFood();

        // Cliente HTTP para realizar peticiones API BigFood
        private HttpClient _apiBigFood; 

        // Propiedades públicas para almacenar datos de cliente y la función que se va a realizar
        public Cliente cliente { get; set; }

        // 0 para agregar, 1 para modificar
        public int funcion { get; set; } = 0; 

        // Constructor de la clase
        public FrmAgregarClientes()
        {
            InitializeComponent();

            // Inicializa el cliente de la API BigFood
            _apiBigFood = _client.IniciarApiBigFood();

            // Evento al cargar la pantalla
            this.Load += FrmAgregarClientes_Load; 
        }

        // Evento al cargar el formulario, configura los controles según el estado
        private void FrmAgregarClientes_Load(object sender, EventArgs e)
        {
            // Se pre-carga el login del usuario actual en el campo correspondiente
            txtUsuario.Text = FrmPrincipal.UsuarioActual?.Login;
            txtUsuario.ReadOnly = true;

            // Llena el ComboBox de estados con las opciones "Activo" e "Inactivo"
            cbEstado.Items.Clear();
            cbEstado.Items.Add("Activo");
            cbEstado.Items.Add("Inactivo");
            cbEstado.SelectedIndex = 0;

            // Llena el ComboBox de tipo de cédula con las opciones
            cbTipoCedula.Items.Clear();
            cbTipoCedula.Items.Add("Física");
            cbTipoCedula.Items.Add("Jurídica");

            // Si la función es modificar y el cliente está cargado, precarga la información
            if (funcion == 1 && cliente != null)
            {
                txtCedula.Text = cliente.CedulaLegal;
                txtCedula.ReadOnly = true;
                txtNombreCompleto.Text = cliente.NombreCompleto;
                txtEmail.Text = cliente.Email;
                cbEstado.SelectedItem = cliente.Estado;
                cbTipoCedula.SelectedItem = cliente.TipoCedula == "01" ? "Física" : "Jurídica";
                btnAgregarNuevoCliente.Text = "Modificar"; // Cambia el texto del botón
            }
        }

        // Evento de cambio en el campo de cédula, consulta la API si la cédula tiene 9 caracteres
        private void txtCedula_TextChanged(object sender, EventArgs e)
        {
            if (funcion == 0 && txtCedula.Text.Length == 9)
            {
                // Llama a la API para consultar datos del cliente
                ConsumoApiGometa(txtCedula.Text); 
            }
        }

        // Método que consume la API de GoMeta para obtener datos del cliente
        private async void ConsumoApiGometa(string cedula)
        {
            try
            {
                // Inicializa la API de GoMeta
                HttpClient client = _gometa.InicializarAPI();

                // Hace la consulta a la API
                HttpResponseMessage response = await client.GetAsync($"{cedula}");

                if (response.IsSuccessStatusCode)
                {
                    // Obtiene la respuesta en JSON
                    string json = await response.Content.ReadAsStringAsync();

                    // Deserializa la respuesta
                    var clienteGometa = JsonConvert.DeserializeObject<ClienteGoMeta>(json); 

                    if (!string.IsNullOrWhiteSpace(clienteGometa?.nombre))
                    {
                        // Completa el nombre del cliente
                        txtNombreCompleto.Text = clienteGometa.nombre; 

                        //Se almacena el tipo de cedula
                        cbTipoCedula.SelectedItem = clienteGometa.tipoIdentificacion == "01" ? "Física" : "Jurídica";

                        // Permite editar el email
                        txtEmail.ReadOnly = false;

                        // Deshabilita la edición de la cédula
                        txtCedula.ReadOnly = true; 
                    }
                    else
                    {
                        // Muestra un mensaje de error si la cédula no existe en la base de datos de GoMeta
                        MessageBox.Show("La cédula no existe en GoMeta.");
                    }
                }
                else
                {
                    // Si la respuesta de la API no es exitosa, muestra un error
                    MessageBox.Show("Error al consultar API de GoMeta.");
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier error que ocurra durante la llamada a la API
                MessageBox.Show("Error al consumir API GoMeta: " + ex.Message);
            }
        }

        // Evento al hacer clic en el botón para agregar o modificar un cliente
        private async void btnAgregarNuevoCliente_Click(object sender, EventArgs e)
        {
            try
            {
                if (funcion == 0)

                    // Llama al método para agregar cliente
                    await AgregarCliente(); 
                else
                    // Llama al método para modificar cliente
                    await ModificarCliente(); 
            }
            catch (Exception ex)
            {
                // Captura y muestra cualquier error que pueda ocurrir al agregar o modificar el cliente
                MessageBox.Show("Error al realizar la operación: " + ex.Message);
            }
        }

        // Método para agregar un nuevo cliente
        private async Task AgregarCliente()
        {
            try
            {
                // Obtiene los datos de los campos del formulario
                string ced = txtCedula.Text.Trim();
                string tipoCedula = cbTipoCedula.SelectedItem?.ToString() == "Física" ? "01" : "02";
                string nombre = txtNombreCompleto.Text.Trim();
                string email = txtEmail.Text.Trim();
                string estado = cbEstado.SelectedItem?.ToString();
                string usuario = FrmPrincipal.UsuarioActual?.Login;

                // Verifica que todos los campos requeridos estén completos
                if (string.IsNullOrWhiteSpace(ced) || string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email))
                {
                    MessageBox.Show("Complete todos los campos.");
                    return;
                }

                // Crea un nuevo objeto Cliente con los datos ingresados
                var nuevoCliente = new Cliente
                {
                    CedulaLegal = ced,
                    TipoCedula = tipoCedula,
                    NombreCompleto = nombre,
                    Email = email,
                    FechaRegistro = DateTime.Now,
                    Estado = estado,
                    Usuario = usuario
                };

                // Configura la autorización para la solicitud HTTP
                _apiBigFood.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);
                string json = JsonConvert.SerializeObject(nuevoCliente); // Serializa el cliente a JSON
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                // Realiza la solicitud POST para agregar el cliente
                HttpResponseMessage response = await _apiBigFood.PostAsync("Clientes/AgregarCliente", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cliente agregado correctamente.");
                    this.Close(); // Cierra el formulario
                }
                else
                {
                    // Muestra un error si la API no responde correctamente
                    MessageBox.Show("Error al agregar cliente.");
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier error durante el proceso de agregar cliente
                MessageBox.Show("Error al agregar cliente: " + ex.Message);
            }
        }

        // Método para modificar los datos de un cliente existente
        private async Task ModificarCliente()
        {
            try
            {
                string tipoCedula = cbTipoCedula.SelectedItem?.ToString() == "Física" ? "01" : "02";
                string estado = cbEstado.SelectedItem?.ToString();

                // Actualiza los datos del cliente cargado
                cliente.NombreCompleto = txtNombreCompleto.Text.Trim();
                cliente.Email = txtEmail.Text.Trim();
                cliente.Estado = estado;
                cliente.TipoCedula = tipoCedula;

                // Configura la autorización para la solicitud HTTP
                _apiBigFood.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Serializa el cliente a JSON
                string json = JsonConvert.SerializeObject(cliente); 
                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                // Realiza la solicitud PUT para modificar el cliente
                HttpResponseMessage response = await _apiBigFood.PutAsync("Clientes/ActualizarCliente", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cliente modificado correctamente.");

                    // Cierra el formulario
                    this.Close(); 
                }
                else
                {
                    // Muestra un error si la API no responde correctamente
                    MessageBox.Show("Error al modificar cliente.");
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier error durante el proceso de modificar cliente
                MessageBox.Show("Error al modificar cliente: " + ex.Message);
            }
        }

        // Evento al hacer clic en el botón de cerrar el formulario
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra el formulario
        }
    }
}
