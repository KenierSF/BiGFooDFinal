using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using BLL;

namespace BigFoods
{
    public partial class FrmPrincipal : Form
    {
        public static Usuario UsuarioActual { get; set; }

        //Variable para almacenar el tocken
        public static string token = null;

        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

            //tiempo que se muestra la notificación en plantalla
            this.notifyIcon1.ShowBalloonTip(25);

            //se muestra la pantalla de login
            this.ShowLogin();

        }

        //Método encargado de mostrar el login
        private void ShowLogin()
        {
            try
            {   //se crea una instancia del formulario
                FrmLogin frm = new FrmLogin();

                //se muestra el formulario
                frm.ShowDialog();
                //se cierra
                frm.Dispose();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void pictureBoxSalir_Click(object sender, EventArgs e)
        {
            //Bloque para consultar al usuario 
            if (MessageBox.Show("Desea salir del sistema", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Environment.Exit(0); //Se finaliza la aplicacion
            }
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmUsuarios frmUsuarios = new FrmUsuarios();
                frmUsuarios.ShowDialog(); // Abrir de forma modal
                frmUsuarios.Dispose();    // Liberar memoria
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmClientes frmClientes = new FrmClientes();
            frmClientes.ShowDialog(); // Abrir de forma modal
            frmClientes.Dispose();    // Liberar memoria
        }

        private void catálogosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void agregarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Se crea una instancia del formulario de agregar cliente
                FrmAgregarClientes frmAgregar = new FrmAgregarClientes();

                // Muestra el formulario de forma modal (bloquea la ventana principal hasta que se cierre)
                frmAgregar.ShowDialog();

                // Libera recursos
                frmAgregar.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void editarClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Se crea una instancia del formulario de aeditar cliente
                FrmEditarCliente frmAgregar = new FrmEditarCliente();

                // Muestra el formulario de forma modal (bloquea la ventana principal hasta que se cierre)
                frmAgregar.ShowDialog();

                // Libera recursos
                frmAgregar.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmProductos frmProductos = new FrmProductos();
                frmProductos.ShowDialog(); // Abrir de forma modal
                frmProductos.Dispose();    // Liberar memoria
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void ventasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FrmVenta frmVenta = new FrmVenta();
                frmVenta.ShowDialog(); // Abrir de forma modal
                frmVenta.Dispose();    // Liberar memoria
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el formulario de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cerrarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.ShowDialog();
            frmLogin.Dispose();

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);


        }

        private void cuentasPorCobrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCxC frmCxC = new FrmCxC();
            frmCxC.ShowDialog();
                
            frmCxC.Dispose();
        }

        private void procesosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void bitacoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBitacora frmBitacora = new FrmBitacora();    
            frmBitacora.ShowDialog();
            frmBitacora.Dispose();
        }
    }
}
