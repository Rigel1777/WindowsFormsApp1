using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaEntidades;
using WindowsFormsApp1.CapaNegocios;

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class FFrmClientess : Form
    {
        int clientessId = 0;
            ClienteBLL bll = new ClienteBLL();
        public FFrmClientess()
        {
            InitializeComponent();
        }

        private void FFrmClientess_Load(object sender, EventArgs e)
        {
            CargarDatos();
            Limpiar();
        }
        void CargarDatos()
        {
            dgvClientes.DataSource = bll.Listas();
        }
        void Limpiar()
        {
            clientessId = 0;
            txtNombre.Clear();
            txtDui.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtBuscar.Clear();
            chkEstado.Checked = true;
            txtNombre.Focus();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                clientessId = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["Id"].Value);
                txtNombre.Text = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtDui.Text = dgvClientes.Rows[e.RowIndex].Cells["Dui"].Value.ToString();
                txtTelefono.Text = dgvClientes.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();
                txtCorreo.Text = dgvClientes.Rows[e.RowIndex].Cells["Correo"].Value.ToString();
                chkEstado.Checked = Convert.ToBoolean(dgvClientes.Rows[e.RowIndex].Cells["Estado"].Value);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Clientess c = new Clientess
                {
                    Id = clientessId, // si es 0 INSERT y si es !=0 es UPDATE
                    Nombre = txtNombre.Text.Trim(),
                    Dui = txtDui.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Estado = chkEstado.Checked
                };
                //Llamamos al metodo Guardar de la BLL
                int id = bll.Guardar(c);
                MessageBox.Show("El cliente se ha guardado",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clientessId == 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar");
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar el cliente?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bll.Eliminar(clientessId);
                CargarDatos();
                Limpiar();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvClientes.DataSource = bll.Buscar(txtBuscar.Text.Trim());
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
