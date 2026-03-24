using System;
using System.Net.Http;
using System.Windows.Forms;
using Newtonsoft.Json;
using DAL; // Para GometaApi
using BLL;
using BLL.BLL; // Para Cliente

namespace BigFoods
{
    public partial class FrmEditarCliente : Form
    {
        // Instancia para consumir la API de GoMeta
        private GometaApi api = new GometaApi();

        public FrmEditarCliente()
        {
            InitializeComponent();
        }

        // Evento al cargar el formulario
        private void FrmEditarCliente_Load(object sender, EventArgs e)
        {
            // Aquí se puede agregar lógica adicional para cargar datos si es necesario
        }

        
        // Evento al cambiar el texto en el campo de cédula (cuando el usuario introduce la cédula)
        private void txtCedula_TextChanged(object sender, EventArgs e)
        {
            // Si la cédula tiene la longitud adecuada (9 caracteres), hace la consulta automáticamente a la API de GoMeta
            if (this.txtCedula.Text.Length == 9)
            {
                this.ConsumoApiGometa(this.txtCedula.Text); // Llama al método para consultar la API
            }
        }

        // Método para llamar a la API de GoMeta y llenar los campos con los datos del cliente
        public async void ConsumoApiGometa(string cedula)
        {
            try
            {
                // Inicializa el cliente HTTP para la API de GoMeta
                HttpClient client = this.api.InicializarAPI();

                // Realiza la llamada GET a la API para obtener la información de la cédula
                // La URL de la API se construye con la cédula proporcionada
                HttpResponseMessage res = await client.GetAsync($"{cedula}");

                // Si la respuesta es exitosa, procesa la información del cliente
                if (res.IsSuccessStatusCode)
                {
                    var resultados = await res.Content.ReadAsStringAsync(); // Lee el contenido de la respuesta
                    var cliente = JsonConvert.DeserializeObject<Cliente>(resultados); // Deserializa la respuesta JSON en un objeto Cliente

                    // Si se encuentra el cliente, se llenan los campos del formulario
                    if (!string.IsNullOrEmpty(cliente.NombreCompleto))
                    {
                        // Rellena el nombre completo del cliente en el campo de texto
                        this.txtNombreCompleto.Text = cliente.NombreCompleto;

                        // Asigna el tipo de cédula según el valor recibido desde la API
                        if (cliente.TipoCedula == "01")
                        {
                            this.cbTipoCedula.Text = "Física"; // Tipo de cédula "Física"
                        }
                        else if (cliente.TipoCedula == "02")
                        {
                            this.cbTipoCedula.Text = "Jurídica"; // Tipo de cédula "Jurídica"
                        }

                        // Habilita el campo de correo electrónico si es necesario
                        this.txtEmail.ReadOnly = false;

                        // Deshabilita el campo de cédula para evitar que el usuario lo modifique después de la consulta
                        this.txtCedula.ReadOnly = true;
                    }
                    else
                    {
                        // Si no se encuentra el cliente en la API, muestra un mensaje de error
                        MessageBox.Show("La cédula no existe, digite una nuevamente", "Proceso interrumpido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Si la respuesta de la API no es exitosa, muestra un mensaje de error
                    MessageBox.Show("Error al consultar la API de GoMeta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción inesperada y muestra un mensaje de error
                MessageBox.Show("Error inesperado: " + ex.Message, "Proceso interrumpido", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para cerrar el formulario al hacer clic en la imagen de cierre
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario actual
            this.Close();
        }


        // Evento adicional para cerrar el formulario (redundante, ya que hay otro evento de cierre)
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }

        
        private void cbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FrmEditarCliente_Load_1(object sender, EventArgs e)
        {

        }
        private void btnAEditarCliente_Click(object sender, EventArgs e)
        {

        }
    }
}
