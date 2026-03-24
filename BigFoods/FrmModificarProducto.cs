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
    public partial class FrmModificarProducto : Form
    {
        private readonly string _codigoInterno;
        private ControlAPIsBigFood apiControl = new ControlAPIsBigFood();
        private HttpClient _api;

        public FrmModificarProducto(string codigoInterno)
        {
            InitializeComponent();
            _codigoInterno = codigoInterno;
            _api = apiControl.IniciarApiBigFood();
            this.Load += FrmModificarProducto_Load;
        }

        private async void FrmModificarProducto_Load(object sender, EventArgs e)
        {
            try
            {
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);
                HttpResponseMessage response = await _api.GetAsync($"Productos/BuscarProducto?codigoInterno={_codigoInterno}");
                string json = await response.Content.ReadAsStringAsync();
                Producto prod = JsonConvert.DeserializeObject<Producto>(json);

                if (prod != null && prod.Descripcion != "No existe el producto")
                {
                    txtCodigoInterno.Text = prod.CodigoInterno;
                    txtCodigoInterno.ReadOnly = true;
                    txtCodigoBarra.Text = prod.CodigoBarra;
                    txtDescripcion.Text = prod.Descripcion;
                    txtPrecioVenta.Text = prod.PrecioVenta.ToString();
                    txtPrecioCompra.Text = prod.PrecioCompra.ToString();
                    txtImpuesto.Text = prod.Impuesto.ToString();
                    txtDescuento.Text = prod.Descuento.ToString();
                    txtExistencia.Text = prod.Existencia.ToString();
                    txtUsuario.Text = FrmPrincipal.UsuarioActual?.Login ?? "";
                    txbUnidadmedida.Items.Clear();
                    txbUnidadmedida.Items.AddRange(new object[] { "Kilo", "Litro" });
                    txbUnidadmedida.SelectedItem = prod.UnidadMedida;
                }
                else
                {
                    MessageBox.Show("No se encontró el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private async void btGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones numéricas con control de negativos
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

                string usuario = FrmPrincipal.UsuarioActual?.Login;

                Producto modificado = new Producto
                {
                    CodigoInterno = txtCodigoInterno.Text.Trim(),
                    CodigoBarra = txtCodigoBarra.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    PrecioVenta = precioVenta,
                    PrecioCompra = precioCompra,
                    Impuesto = impuesto,
                    Descuento = descuento,
                    Existencia = existencia,
                    UnidadMedida = txbUnidadmedida.SelectedItem?.ToString(),
                    Usuario = usuario
                };

                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                string json = JsonConvert.SerializeObject(modificado);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _api.PutAsync("Productos/ModificarProducto", content);
                string resultado = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Producto modificado correctamente: " + resultado, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al modificar: " + resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBoxCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
