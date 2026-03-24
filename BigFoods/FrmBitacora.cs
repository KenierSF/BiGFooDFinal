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
    public partial class FrmBitacora : Form
    {
        // Inicializa el servicio
        private ControlAPIsBigFood control = new ControlAPIsBigFood();

        // Cliente HTTP para hacer solicitudes a la API
        private readonly HttpClient _api; 

        public FrmBitacora()
        {
            InitializeComponent();

            //Se inicializa la api
            _api = control.IniciarApiBigFood();

            // Conecta el evento de carga del formulario
            this.Load += FrmBitacora_Load;
        }

        // Evento al cargar el formulario
        private async void FrmBitacora_Load(object sender, EventArgs e)
        {
            // Carga automáticamente la bitácora al abrir el formulario
            await CargarBitacora(); 
        }

        // Método para cargar los registros de la bitácora
        public async Task CargarBitacora()
        {
            try
            {
                // Verifica si el token de autenticación está disponible
                if (string.IsNullOrWhiteSpace(FrmPrincipal.token))
                {
                    // Si el token no está disponible, muestra un mensaje de advertencia
                    MessageBox.Show("Token no disponible. Inicie sesión primero.", "Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Agrega el token JWT al encabezado de la solicitud
                _api.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", FrmPrincipal.token);

                // Realiza la solicitud HTTP GET al endpoint de la API
                HttpResponseMessage response = await _api.GetAsync("Bitacora/listado");

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, procesa los datos
                    string json = await response.Content.ReadAsStringAsync();
                    List<Bitacora> bitacoras = JsonConvert.DeserializeObject<List<Bitacora>>(json);

                    // Muestra los datos en el DataGridView
                    dgtBitacora.AutoGenerateColumns = true;
                    dgtBitacora.DataSource = bitacoras;
                    dgtBitacora.AutoResizeColumns();
                }
                else
                {
                    // Si la respuesta no es exitosa, muestra el error HTTP
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Error HTTP: {(int)response.StatusCode} - {response.StatusCode}\n{error}", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                // Captura cualquier excepción inesperada y muestra el error
                MessageBox.Show("Error inesperado al cargar la bitácora:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Evento al hacer clic en una celda del DataGridView
        private async void dgtBitacora_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Recarga la bitácora al hacer clic (opcional)
            await CargarBitacora(); 
        }

        // Evento para cerrar el formulario
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            // Cierra el formulario
            this.Close(); 
        }
    }
}
