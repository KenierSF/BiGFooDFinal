using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using BLL;
using BLL.BLL;
using DAL;
using Newtonsoft.Json;

namespace BigFoods
{
    public partial class FrmCxC : Form
    {
        // Cliente para API de BigFood
        private ControlAPIsBigFood _client = new ControlAPIsBigFood();

        // Cliente HTTP para realizar peticiones API BigFood
        private HttpClient _api;

        public FrmCxC()
        {
            InitializeComponent();

            // Inicializa el cliente API BigFood
            _api = _client.IniciarApiBigFood(); 

            this.Load += FrmCxC_Load; // Conecta el evento de carga del formulario
        }

        // Evento al cargar el formulario
        private void FrmCxC_Load(object sender, EventArgs e)
        {
            // Carga las facturas cuando se carga el formulario
            MostrarFacturas(); 
        }

        // Método asíncrono para mostrar las facturas
        public async void MostrarFacturas()
        {
            try
            {
                // Configura el encabezado de autorización con el token
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Realiza la solicitud HTTP GET para obtener las cuentas por cobrar
                var response = await _api.GetAsync("CuentasPorCobrar/Listado");

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, procesa los datos
                    var json = await response.Content.ReadAsStringAsync();
                    List<CuentaPorCobrar> listaCuentas = JsonConvert.DeserializeObject<List<CuentaPorCobrar>>(json);

                    // Asigna los datos a la grilla de facturas
                    dgtDatosCxC.DataSource = null;
                    dgtDatosCxC.DataSource = listaCuentas;
                    dgtDatosCxC.AutoResizeColumns();
                }
                else
                {
                    // Si la respuesta no es exitosa, muestra un mensaje de error
                    MessageBox.Show("Error al cargar productos. Código: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción durante el proceso y muestra un mensaje de error
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para cerrar el formulario
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }

        // Evento para manejar el clic en una celda de la grilla (sin lógica adicional)
        private void dgtDatosCxC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lógica adicional si se desea abrir el detalle de una factura
        }

        private async void cancelarCompraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgtDatosCxC.CurrentRow == null) return;

            string codCliente = dgtDatosCxC.CurrentRow.Cells["CodCliente"].Value.ToString();
            int numFactura = Convert.ToInt32(dgtDatosCxC.CurrentRow.Cells["NumFactura"].Value);

            try
            {
                // Establece el token de autorización para la API
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Llama a la API para eliminar la cuenta por cobrar
                HttpResponseMessage response = await _api.DeleteAsync($"CuentasPorCobrar/EliminarCuenta?numFactura={numFactura}&codCliente={codCliente}");

                string resultado = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Error al cancelar la cuenta por cobrar: " + resultado, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Busca la factura pendiente localmente
                var factura = RepositorioCxC.FacturasPendientes.FirstOrDefault(f => f.codCliente == codCliente);

                if (factura != null)
                {
                    // Devuelve los productos al inventario
                    foreach (var d in factura.detalles)
                    {
                        var producto = RepositorioCxC.Inventario.FirstOrDefault(p => p.CodigoInterno == d.codInterno);
                        if (producto != null)
                            producto.Existencia += d.cantidad;
                    }

                    // Elimina la factura pendiente local
                    RepositorioCxC.FacturasPendientes.Remove(factura);

                    // Refresca la lista de facturas
                    MostrarFacturas();

                    MessageBox.Show("Factura cancelada correctamente y productos devueltos al inventario.\n\n" + resultado, "Cancelación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cancelar compra: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            MostrarFacturas();
        }



   
    }

    // Repositorio estático para simular almacenamiento en memoria de las facturas, inventarios y clientes
    public static class RepositorioCxC
    {
        public static List<Factura> FacturasPendientes { get; set; } = new List<Factura>();
        public static List<Producto> Inventario { get; set; } = new List<Producto>();
        public static List<Cliente> Clientes { get; set; } = new List<Cliente>();
    }
}
