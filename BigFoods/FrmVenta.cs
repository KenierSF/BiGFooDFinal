using BLL;
using BLL.BLL;
using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BigFoods
{
    public partial class FrmVenta : Form
    {
        // Instancia de HttpClient para interactuar con la API
        private HttpClient _api;
        // Instancia para controlar las interacciones con la API
        private ControlAPIsBigFood _apiControl = new ControlAPIsBigFood();
        // Instancia para almacenar los datos del cliente
        private Cliente _cliente;
        // Lista para almacenar los detalles de la factura
        private List<DetalleFactura> _detalles = new List<DetalleFactura>();
        // Lista de productos disponibles para la venta
        private List<Producto> _productos = new List<Producto>();

        // Constructor del formulario
        public FrmVenta()
        {
            InitializeComponent();
            // Inicializa el cliente HTTP con la API
            _api = _apiControl.IniciarApiBigFood();

            // Asocia el evento de carga del formulario
            this.Load += FrmVenta_Load;
        }

        // Evento que se ejecuta cuando el formulario se carga
        private void FrmVenta_Load(object sender, EventArgs e)
        {
            CargarProductos(); // Carga la lista de productos disponibles
        }

        // Evento que se ejecuta cuando se cambia el texto en el campo de cédula del cliente
        private async void txtCedulaCliente_TextChanged(object sender, EventArgs e)
        {
            // Verifica si la longitud de la cédula es válida (mínimo 9 caracteres)
            if (txtCedulaCliente.Text.Trim().Length >= 9)
            {
                try
                {
                    // Obtiene la cédula del cliente
                    string cedula = txtCedulaCliente.Text.Trim();
                    // Realiza la solicitud GET para obtener los datos del cliente desde la API
                    var response = await _api.GetAsync($"Clientes/BuscarCliente?cedulaLegal={cedula}");

                    // Si la respuesta es exitosa, deserializa el JSON a un objeto Cliente
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        _cliente = JsonConvert.DeserializeObject<Cliente>(json);
                        // Muestra los datos del cliente en las etiquetas
                        lblEmail.Text = _cliente?.Email ?? "(sin email)";
                        lblUsuario.Text = _cliente?.Usuario ?? "(sin usuario)";
                    }
                    else
                    {
                        // Si no se encuentra el cliente, muestra un mensaje
                        lblEmail.Text = "(no encontrado)";
                        lblUsuario.Text = "(no encontrado)";
                    }
                }
                catch (Exception ex)
                {
                    // Si ocurre un error, muestra un mensaje de error
                    MessageBox.Show("Error al obtener cliente: " + ex.Message);
                }
            }
            else
            {
                // Si la cédula no es válida, limpia los campos de información del cliente
                lblEmail.Text = "";
                lblUsuario.Text = "";
                _cliente = null;
            }
        }

        // Método que calcula el total de la factura (subtotal, descuento, impuesto, total)
        private void CalcularTotales()
        {
            // Calcula el subtotal sumando los detalles de la factura
            decimal subtotal = _detalles.Sum(d => d.subtotal);
            // Calcula el descuento aplicado a cada producto
            decimal descuento = _detalles.Sum(d => d.subtotal * d.porDescuento);
            // Calcula el impuesto aplicado después del descuento
            decimal impuesto = _detalles.Sum(d => (d.subtotal - (d.subtotal * d.porDescuento)) * d.porImp);
            // Calcula el total a pagar después de aplicar el descuento e impuesto
            decimal total = (subtotal - descuento) + impuesto;

            // Muestra los totales calculados en las etiquetas
            lblSubtotal.Text = subtotal.ToString("C");
            lblImpuesto.Text = impuesto.ToString("C");
            lblDescuento.Text = descuento.ToString("C");
            lblTotalPago.Text = total.ToString("C");
        }

        // Evento que se ejecuta cuando se hace clic en el botón "Comprar"
        private async void btnComprar_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica si se ha seleccionado un cliente
                if (_cliente == null)
                    throw new Exception("Debe seleccionar un cliente.");

                // Verifica si se han agregado productos al carrito
                if (_detalles.Count == 0)
                    throw new Exception("Debe agregar al menos un producto.");

                // Verifica si se ha seleccionado el tipo de pago y la condición de venta
                if (string.IsNullOrWhiteSpace(cbTipoPago.Text) || string.IsNullOrWhiteSpace(cbCondicionVenta.Text))
                    throw new Exception("Debe seleccionar el tipo de pago y la condición de venta.");

                // Crea una nueva instancia de factura con los detalles de la venta
                var factura = new Factura
                {
                    codCliente = _cliente.CedulaLegal,
                    estado = "Pendiente",  // Estado de la factura
                    usuario = _cliente.Usuario ?? "admin", // Si no tiene usuario, asigna "admin"
                    tipoPago = cbTipoPago.Text,
                    condicion = cbCondicionVenta.Text,
                    detalles = _detalles,  // Detalles de los productos
                    subtotal = _detalles.Sum(x => x.subtotal),
                    montoDescuento = _detalles.Sum(x => x.subtotal * x.porDescuento),
                    montoImpuesto = _detalles.Sum(x => (x.subtotal - (x.subtotal * x.porDescuento)) * x.porImp),
                    total = (_detalles.Sum(x => x.subtotal) - _detalles.Sum(x => x.subtotal * x.porDescuento))
                            + _detalles.Sum(x => (x.subtotal - (x.subtotal * x.porDescuento)) * x.porImp)
                };

                // Envía la solicitud POST para guardar la factura en la API
                var response = await _api.PostAsJsonAsync("Facturas/AgregarFactura", factura);
                var mensaje = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, muestra un mensaje de éxito
                    MessageBox.Show("Factura guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Limpiar el formulario después de realizar la compra
                    LimpiarFormulario();

                    // Recargar los productos disponibles
                    CargarProductos();    
                }
                else
                {
                    // Si ocurre un error, muestra el mensaje de error
                    MessageBox.Show("Error al guardar: " + mensaje);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un error al intentar guardar la factura, muestra el mensaje de error
                MessageBox.Show("Error al guardar factura: " + ex.Message);
            }
        }

        // Método para limpiar los campos del formulario después de realizar una venta
        private void LimpiarFormulario()
        {
            _cliente = null;
            _detalles.Clear();
            dgtDetalleFactura.DataSource = null;
            txtCedulaCliente.Clear();
            lblEmail.Text = "";
            lblUsuario.Text = "";
            cbTipoPago.SelectedIndex = -1;
            cbCondicionVenta.SelectedIndex = -1;
            lblSubtotal.Text = "₡0.00";
            lblImpuesto.Text = "₡0.00";
            lblDescuento.Text = "₡0.00";
            lblTotalPago.Text = "₡0.00";
            CargarProductos();  // Recarga los productos disponibles
        }

        // Evento que se ejecuta cuando se hace clic en el icono de cerrar
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close();  
        }

        // Método para cargar los productos disponibles desde la API
        public async void CargarProductos()
        {
            try
            {
                // Asigna el token de autorización para la API
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Realiza una solicitud GET para obtener los productos disponibles
                var response = await _api.GetAsync("Productos/Listado");

                if (response.IsSuccessStatusCode)
                {
                    // Lee la respuesta como JSON
                    var json = await response.Content.ReadAsStringAsync();
                    _productos = JsonConvert.DeserializeObject<List<Producto>>(json);

                    // Asigna los productos al DataGridView
                    dgtCatalogoProductos.AutoGenerateColumns = true;
                    dgtCatalogoProductos.DataSource = _productos;
                    dgtCatalogoProductos.AutoResizeColumns();
                }
                else
                {
                    // Si no se puede cargar los productos, muestra un mensaje de error
                    MessageBox.Show("Error al cargar productos. Código: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                // Si ocurre un error inesperado, muestra el mensaje de error
                MessageBox.Show("Error inesperado: " + ex.Message);
            }
        }

        // Evento para agregar un producto al detalle de la factura
        private void agregarProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgtCatalogoProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para agregar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtiene el producto seleccionado
            var row = dgtCatalogoProductos.SelectedRows[0];
            var producto = (Producto)row.DataBoundItem;

            // Solicita la cantidad del producto a agregar
            string input = Microsoft.VisualBasic.Interaction.InputBox("Ingrese la cantidad:", "Agregar Producto", "1");
            if (!int.TryParse(input, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            // Verifica si hay suficiente inventario
            if (producto.Existencia < cantidad)
            {
                MessageBox.Show("No hay suficiente inventario disponible.");
                return;
            }

            // Verifica si el producto ya está en el detalle de la factura
            var existente = _detalles.FirstOrDefault(d => d.codInterno == producto.CodigoInterno);
            if (existente != null)
            {
                // Si el producto ya está, suma la cantidad y recalcula el subtotal
                existente.cantidad += cantidad;
                existente.subtotal = existente.cantidad * existente.precioUnitario;
            }
            else
            {
                // Si el producto no está en el detalle, lo agrega como nuevo
                var detalle = new DetalleFactura
                {
                    codInterno = producto.CodigoInterno,
                    cantidad = cantidad,
                    precioUnitario = producto.PrecioVenta,
                    porDescuento = producto.Descuento,
                    porImp = producto.Impuesto,
                    subtotal = cantidad * producto.PrecioVenta
                };
                _detalles.Add(detalle);
            }

            // Actualiza la existencia del producto
            producto.Existencia -= cantidad;
            // Actualiza el DataGridView con los detalles de la factura
            dgtDetalleFactura.DataSource = null;
            dgtDetalleFactura.DataSource = _detalles;
            dgtDetalleFactura.AutoResizeColumns();

            // Refresca el catálogo de productos y recalcula los totales
            dgtCatalogoProductos.Refresh();
            CalcularTotales();
        }

        // Evento para eliminar un producto del detalle de la factura
        private void eliminarProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgtDetalleFactura.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.");
                return;
            }

            // Obtiene el detalle del producto seleccionado
            var row = dgtDetalleFactura.SelectedRows[0];
            var detalle = (DetalleFactura)row.DataBoundItem;

            // Pide confirmación para eliminar el producto del detalle
            var confirm = MessageBox.Show("¿Desea eliminar este producto del detalle?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                // Elimina el detalle de la lista
                _detalles.Remove(detalle);

                // Restaura la existencia del producto
                var producto = _productos.FirstOrDefault(p => p.CodigoInterno == detalle.codInterno);
                if (producto != null)
                    producto.Existencia += detalle.cantidad;

                // Actualiza el DataGridView y los totales
                dgtDetalleFactura.DataSource = null;
                dgtDetalleFactura.DataSource = _detalles;
                dgtDetalleFactura.AutoResizeColumns();
                dgtCatalogoProductos.Refresh();
                CalcularTotales();
            }
        }

        // Evento que se ejecuta cuando se hace clic en una celda del DataGridView de detalles
        private void dgtDetalleFactura_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica que la celda clickeada esté dentro del rango de filas válidas
            if (e.RowIndex < 0 || e.RowIndex >= dgtDetalleFactura.Rows.Count)
                return;

            // Obtiene el detalle del producto de la fila clickeada
            var fila = dgtDetalleFactura.Rows[e.RowIndex];
            var detalle = (DetalleFactura)fila.DataBoundItem;

            // Muestra un mensaje con los detalles del producto
            string mensaje = $"Producto: {detalle.codInterno}\n" +
                             $"Cantidad: {detalle.cantidad}\n" +
                             $"Precio Unitario: ₡{detalle.precioUnitario:N2}\n" +
                             $"Descuento: {detalle.porDescuento:P0}\n" +
                             $"Impuesto: {detalle.porImp:P0}\n" +
                             $"Subtotal: ₡{detalle.subtotal:N2}";

            MessageBox.Show(mensaje, "Detalle del Producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
