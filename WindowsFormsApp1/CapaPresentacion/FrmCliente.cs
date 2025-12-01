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

namespace WindowsFormsApp1.CapaPresentacion
{
    public partial class FrmCliente : Form
    {
        //lista estatica para simular la conexion a base de datos
        private static List<CapaEntidades.Cliente> listaCliente = new List<CapaEntidades.Cliente>();

        public FrmCliente()
        {
            InitializeComponent();

        }



        //metodo para refrescar la lista de productos en el datagridview
        private void RefrescarListaCliente()

        {
            dgvCliente.DataSource = null;
            dgvCliente.DataSource = listaCliente;
            
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("El apellido es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                MessageBox.Show("El correo es obligatorio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Crear el nuevo cliente
            int nuevoId = listaCliente.Any() ? listaCliente.Max(x => x.Id) + 1 : 1;
            var c = new CapaEntidades.Cliente
            {
                Id = nuevoId,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Email = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };

            listaCliente.Add(c);
            MessageBox.Show("Datos del cliente agregados exitosamente.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);

            RefrescarListaCliente();
            LimpiarCampos();
        }
        //metodo para limpiar los controles
        //(Agregue esto)
        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        private void dgvCliente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvCliente.CurrentRow == null) return;

            txtId.Text = dgvCliente.CurrentRow.Cells[0].Value.ToString();
            txtNombre.Text = dgvCliente.CurrentRow.Cells[1].Value.ToString();
            txtApellido.Text = dgvCliente.CurrentRow.Cells[2].Value.ToString();
            txtCorreo.Text = dgvCliente.CurrentRow.Cells[3].Value.ToString();
            txtTelefono.Text = dgvCliente.CurrentRow.Cells[4].Value.ToString();
            txtDireccion.Text = dgvCliente.CurrentRow.Cells[5].Value.ToString();


            //Agregue esto
            HabilitarBotones();
        }
        private void HabilitarBotones()
        {
            btnAgregar.Enabled = false;
            btnEditar.Enabled = true;
            btnEliminar.Enabled = true;
            btnLimpiar.Enabled = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Evento para eliminar un producto
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione los datos de un cliente para eliminar.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var prod = listaCliente.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {
                MessageBox.Show("Los datos del cliente no han sido encontrados"); return;
            }
            if (MessageBox.Show("¿Esta seguro de eliminar los datos del cliente " +
                prod.Nombre + "?", "Confirmar", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                listaCliente.Remove(prod);
                MessageBox.Show("Los datos del cliente han sido eliminados exitosamente.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarListaCliente();
                LimpiarCampos();
            }
        }

        private void btnNombre_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDireccion_Click(object sender, EventArgs e)
        {

        }

        private void FrmCliente_Load(object sender, EventArgs e)
       
        {
            RefrescarListaCliente();
            DeshabilitarBotones();//Agregue esto
            
            //Carga inicial para poblar la vista de alguno productos


            if (!listaCliente.Any())
            {


                listaCliente.Add(new CapaEntidades.Cliente
                {

                    Id = 1,
                    Nombre = "Leo Aldahi",
                    Apellido = "Marques Catalan",
                    Email = "leo2025@gmail.com",
                    Telefono = "1213-1213",
                    Direccion = "Chalatenango"
                });

                listaCliente.Add(new CapaEntidades.Cliente
                {
                    Id = 2,
                    Nombre = "Damaris Marilin",
                    Apellido = "LandaVerde",
                    Email = "marelin2024@gmail.com",
                    Telefono = "3234-32-34",
                    Direccion = "Zona Rosa"
                });

                listaCliente.Add(new CapaEntidades.Cliente
                {
                    Id = 3,
                    Nombre = "Lesly Alejamdra",
                    Apellido = "Erazo",
                    Email = "less2023@gmail.com",
                    Telefono = "4543-4543",
                    Direccion = "El Cerro"
                });


            }
            //metodo para refrescar 
            RefrescarListaCliente();

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            //Validar que el ID sea el correcto 
            if (!int.TryParse(txtId.Text, out int ID))
            {
                MessageBox.Show("Seleccione un dato valido para eliminar.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var prod = listaCliente.FirstOrDefault(x => x.Id == ID);
            if (prod == null)
            {
                MessageBox.Show("Usuario no encontrado"); return;
            }
            //Validaciones 
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (String.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                MessageBox.Show("La direccion es obligatoria", "Error",
                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (String.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("El correo es obligatorio", "Error",
                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Actualizar el producto
            prod.Nombre = txtNombre.Text.Trim();
            prod.Apellido = txtApellido.Text.Trim();
            prod.Direccion = txtDireccion.Text.Trim();
            prod.Telefono = txtTelefono.Text.Trim();
            prod.Email = txtCorreo.Text.Trim();
            MessageBox.Show("Datos del Usuarui han sido actualizados exitosamente", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefrescarListaCliente();
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DeshabilitarBotones()//Agregue esto
        {
            btnAgregar.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnLimpiar.Enabled = false;
        }
    }        
}

