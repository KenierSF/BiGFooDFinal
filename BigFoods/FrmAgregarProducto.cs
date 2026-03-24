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
    public partial class FrmAgregarProducto : Form
    {
        //Se inicializa el servicio
        private ControlAPIsBigFood apiControl = new ControlAPIsBigFood();
        // Cliente HTTP para consumir la API de BigFood
        private HttpClient _api;

      
        public FrmAgregarProducto()
        {
            InitializeComponent();

            // Inicializa el cliente de la API BigFood
            _api = apiControl.IniciarApiBigFood(); 

            // Cargar eventos al constructor
            this.Load += FrmAgregarProducto_Load;
        }

        // Evento al cargar el formulario
        private void FrmAgregarProducto_Load(object sender, EventArgs e)
        {
            //Cargar combo con unidades disponibles
            txbUnidadmedida.Items.Clear();
            txbUnidadmedida.Items.Add("Kilo");
            txbUnidadmedida.Items.Add("Litro");
            txbUnidadmedida.SelectedIndex = 0;

            //Mostrar usuario actual en el formulario
            txtUsuario.Text = FrmPrincipal.UsuarioActual?.Login;

            // El campo de usuario es solo lectura
            txtUsuario.ReadOnly = true;
        }

        // Evento al hacer clic en el botón "Agregar"
        private async void btAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                //Recolección de datos desde los controles del formulario
                string codInterno = txtCodigoInterno.Text.Trim();
                string codBarra = txtCodigoBarra.Text.Trim();
                string descripcion = txtDescripcion.Text.Trim();
                string unidadMedida = txbUnidadmedida.SelectedItem?.ToString();
                string usuario = FrmPrincipal.UsuarioActual?.Login;

                //Validación básica de los campos
                if (string.IsNullOrWhiteSpace(codInterno) || string.IsNullOrWhiteSpace(descripcion) || string.IsNullOrWhiteSpace(unidadMedida))
                {
                    // Si falta algún campo obligatorio, muestra una advertencia
                    MessageBox.Show("Complete todos los campos obligatorios.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Conversión de campos numéricos (con manejo de errores)
                if (!decimal.TryParse(txtPrecioVenta.Text, out decimal precioVenta) || precioVenta < 0)
                {
                    MessageBox.Show("El precio de venta debe ser un número positivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtPrecioCompra.Text, out decimal precioCompra) || precioCompra < 0)
                {
                    MessageBox.Show("El precio de compra debe ser un número positivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtImpuesto.Text, out decimal impuesto) || impuesto < 0)
                {
                    MessageBox.Show("El impuesto debe ser un número positivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!decimal.TryParse(txtDescuento.Text, out decimal descuento) || descuento < 0)
                {
                    MessageBox.Show("El descuento debe ser un número positivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!int.TryParse(txtExistencia.Text, out int existencia) || existencia < 0)
                {
                    MessageBox.Show("La existencia debe ser un número entero positivo.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                //Crear objeto Producto con los datos recolectados
                Producto nuevo = new Producto
                {
                    CodigoInterno = codInterno,
                    CodigoBarra = codBarra,
                    Descripcion = descripcion,
                    PrecioVenta = precioVenta,
                    PrecioCompra = precioCompra,
                    Impuesto = impuesto,
                    Descuento = descuento,
                    UnidadMedida = unidadMedida,
                    Existencia = existencia,
                    Usuario = usuario
                };

                //Preparar solicitud API con autenticación
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                string json = JsonConvert.SerializeObject(nuevo); // Convierte el objeto a formato JSON
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                //Enviar solicitud POST a la API para agregar el producto
                HttpResponseMessage response = await _api.PostAsync("Productos/AgregarProducto", content);
                string respuesta = await response.Content.ReadAsStringAsync(); // Lee la respuesta de la API

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, muestra un mensaje de éxito y cierra la ventana
                    MessageBox.Show("Producto agregado: " + respuesta, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Cierra el formulario
                    this.Close(); 
                }
                else
                {
                    // Si hubo un error en la respuesta, muestra el mensaje de error
                    MessageBox.Show("Error al agregar producto: " + respuesta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre una excepción inesperada durante el proceso, muestra el error
                MessageBox.Show("Error inesperado: " + ex.Message, "Error crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para cerrar el formulario al hacer clic en el ícono de cerrar
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }

        // Evento adicional de cerrar, que tiene el mismo propósito que el anterior
        private void pictureBox1_Click_2(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }
    }
}
