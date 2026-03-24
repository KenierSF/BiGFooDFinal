
using BLL;
using DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BigFoods
{
    // Formulario principal de productos
    public partial class FrmProductos : Form
    {
        // Cliente de acceso a la API de BigFood
        private ControlAPIsBigFood _client = new ControlAPIsBigFood();
        private HttpClient _api;

        // Constructor del formulario: inicializa componentes y configura cliente API
        public FrmProductos()
        {
            InitializeComponent();
            _api = _client.IniciarApiBigFood(); // Inicializa cliente HTTP
        }

        // Evento Load del formulario: carga los productos al iniciar
        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarProductos(); // Carga inicial del catálogo
        }

        // Evento para filtro por código mientras se escribe
        private void txtCodigoProducto_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtCodigoProducto.Text.Trim(); // Limpia espacios
            CargarProductos(filtro); // Recarga productos con filtro
        }

        // Evento al hacer clic en el botón "Agregar Producto"
        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            FrmAgregarProducto frmAgregar = new FrmAgregarProducto(); // Abre formulario de agregado
            frmAgregar.ShowDialog(); // Modal
            frmAgregar.Dispose();    // Limpieza

            CargarProductos(); // Refrescar lista tras agregar
        }

        // Método para eliminar un producto dado su código
        private async void EliminarProducto(string codigo)
        {
            try
            {
                // Validación básica de entrada
                if (string.IsNullOrEmpty(codigo))
                {
                    MessageBox.Show("El código del producto no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Confirmación del usuario
                var confirm = MessageBox.Show("¿Estás seguro de eliminar este producto?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.No) return;

                // Autorización del token actual
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Llamado HTTP para eliminar
                HttpResponseMessage response = await _api.DeleteAsync($"Productos/EliminarProducto?codigoInterno={codigo}");

                string resultado = await response.Content.ReadAsStringAsync(); // Resultado textual

                // Resultado exitoso
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(resultado, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Error al eliminar: {resultado}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores generales
                MessageBox.Show($"Error: {ex.Message}", "Excepción", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Carga de productos desde API, con o sin filtro
        public async void CargarProductos(string filtro = "")
        {
            try
            {
                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token); // Token

                // Define la ruta del endpoint según si hay filtro
                string endpoint = string.IsNullOrWhiteSpace(filtro)
                    ? "Productos/Listado"
                    : $"Productos/BuscarProducto?codigoInterno={filtro}";

                // Solicitud HTTP
                HttpResponseMessage response = await _api.GetAsync(endpoint);

                if (response.IsSuccessStatusCode)
                {
                    // Deserialización JSON a lista de productos
                    string json = await response.Content.ReadAsStringAsync();
                    List<Producto> lista = JsonConvert.DeserializeObject<List<Producto>>(json);

                    // Refrescar DataGridView
                    dgtCatalogoProductos.DataSource = null;
                    dgtCatalogoProductos.DataSource = lista;
                    dgtCatalogoProductos.AutoResizeColumns(); // Ajuste de columnas
                }
                else
                {
                    MessageBox.Show("No se pudo cargar el catálogo de productos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Error durante la carga
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para editar desde el menú contextual
        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgtCatalogoProductos.SelectedRows.Count > 0)
            {
                var codigo = dgtCatalogoProductos.SelectedRows[0].Cells["CodigoInterno"].Value.ToString();

                // Reemplazar por FrmModificarProducto cuando esté disponible
                FrmModificarProducto frmModificar = new FrmModificarProducto(codigo);

                frmModificar.ShowDialog(); // Mostrar diálogo
                frmModificar.Dispose();    // Liberar memoria

                MessageBox.Show($"Editar producto: {codigo} (funcionalidad en desarrollo)", "Editar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarProductos(); // Refrescar productos tras editar
            }
            else
            {
                MessageBox.Show("Seleccione un producto para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Evento para eliminar desde el menú contextual
        // Método asíncrono con confirmación y manejo de errores
        private async Task EliminarProductoAsync(string codigoInterno)
        {
            try
            {
                if (string.IsNullOrEmpty(codigoInterno))
                {
                    MessageBox.Show("El código del producto no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmResult == DialogResult.No)
                {
                    return;
                }

                _api.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                HttpResponseMessage response = await _api.DeleteAsync($"Productos/EliminarProducto?codigoInterno={codigoInterno}");

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Producto '{codigoInterno}' eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error al eliminar el producto: {error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento contextual: clic derecho -> Eliminar producto
        private async void eliminarToolStripMenuItem_Click_2(object sender, EventArgs e)
        {
            try
            {
                if (dgtCatalogoProductos.SelectedRows.Count > 0)
                {
                    string codigo = dgtCatalogoProductos.SelectedRows[0].Cells["CodigoInterno"].Value.ToString().Trim();

                    await EliminarProductoAsync(codigo); // Eliminar
                    await Task.Delay(100);              // Espera para la UI
                    CargarProductos();                  // Refrescar
                }
                else
                {
                    throw new Exception("Seleccione la fila del producto que desea eliminar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento para cerrar el formulario al hacer clic en el PictureBox
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close(); // Cerrar ventana
        }
    }
}
