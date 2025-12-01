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

namespace WindowsFormsApp1
{
    public partial class FrmProducto : Form
    {
        //lista estatica para simular la conexion a base de datos
        private static List<CapaEntidades.Producto> listaProducto = new List<CapaEntidades.Producto>();


        public FrmProducto()
        {
            InitializeComponent();
        }

        private void FrmProducto_Load(object sender, EventArgs e)
        {
            //Carga inicial para poblar la vista de alguno productos
            if (!listaProducto.Any())
            {


                listaProducto.Add(new CapaEntidades.Producto
                {
                    Id = 1,
                    Nombre = "Cafe Pacamara",
                    Descripcion = "Importado",
                    Precio = 10.5m,
                    Stock = 100,
                    Estado = true
                });

                listaProducto.Add(new CapaEntidades.Producto
                {
                    Id = 2,
                    Nombre = "Capuchino",
                    Descripcion = "Bebida caliente hecha a base de cafe expreso y leche espumada",
                    Precio = 10.50m,
                    Stock = 1,
                    Estado = true
                });

                listaProducto.Add(new CapaEntidades.Producto
                {
                    Id = 3,
                    Nombre = "Tres leches",
                    Descripcion = "Pastel bañado en tre tipos de leche",
                    Precio = 21.50m,
                    Stock = 20,
                    Estado = true
                });

            }

            //metodo para refrescar 
            RefrescarListaProducto();
            
        }
        //metodo para refrescar la lista de productos en el datagridview
        private void RefrescarListaProducto()
        {
            dgvProducto.DataSource = null;
            dgvProducto.DataSource = listaProducto;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            //Validaciones basicas
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("EL nombre es obligartorio.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Validacion.EsDecimal(txtPrecio.Text))
            {
                MessageBox.Show("El precio debe ser un valor decimal.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!Validacion.EsEntero(txtStock.Text))
            {
                MessageBox.Show("Stock invalido.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Crear el nuevo producto
            int nuevoId = listaProducto.Any() ? listaProducto.Max(x => x.Id) + 1 : 1;
            var p = new CapaEntidades.Producto
            {
                Id = nuevoId,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = decimal.Parse(txtPrecio.Text.Trim()),
                Stock = int.Parse(txtStock.Text.Trim()),
                Estado = chkEstado.Checked
            };
            listaProducto.Add(p);
            MessageBox.Show("Producto agregado exitosamente.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            RefrescarListaProducto();
            //Limpiar los controles
            LimpiarCampos();

        }
        //metodo para limpiar los controles
        private void LimpiarCampos()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            chkEstado.Checked = false;
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Mostrar los datos del producto seleccionado en los controles
            if (dgvProducto.CurrentRow == null) return;
            txtId.Text = dgvProducto.CurrentRow.Cells[0].Value.ToString();
            txtNombre.Text = dgvProducto.CurrentRow.Cells[1].Value.ToString();
            txtDescripcion.Text = dgvProducto.CurrentRow.Cells[2].Value.ToString();
            txtPrecio.Text = dgvProducto.CurrentRow.Cells[3].Value.ToString();
            txtStock.Text = dgvProducto.CurrentRow.Cells[4].Value.ToString();
            chkEstado.Checked =
                Convert.ToBoolean(dgvProducto.CurrentRow.Cells[5].Value);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //Evento para eliminar un producto
            if(!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un producto valido para eliminar.", 
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var prod = listaProducto.FirstOrDefault(x => x.Id == id);
            if (prod==null)
            {
                MessageBox.Show("Producto no encontrado"); return;
            }
            if(MessageBox.Show("¿Esta seguro de eliminar el producto "+
                prod.Nombre+"?", "Confirmar", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                listaProducto.Remove(prod);
                MessageBox.Show("Producto eliminado exitosamente.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefrescarListaProducto();
                LimpiarCampos();
            }
        }
        //Evento para editar un producto
        private void btnEditar_Click(object sender, EventArgs e)
        {
            
            // Validar ID
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Seleccione un producto válido para editar.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Buscar producto
            var prod = listaProducto.FirstOrDefault(x => x.Id == id);
            if (prod == null)
            {
                MessageBox.Show("Producto no encontrado.");
                return;
            }

            // Validar campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtDescripcion.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar precio numérico
            if (!decimal.TryParse(txtPrecio.Text, out decimal precioValido))
            {
                MessageBox.Show("El precio debe ser numérico.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar stock numérico
            if (!int.TryParse(txtStock.Text, out int stockValido))
            {
                MessageBox.Show("El stock debe ser un número entero.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Actualizar
            prod.Nombre = txtNombre.Text.Trim();
            prod.Descripcion = txtDescripcion.Text.Trim();
            prod.Precio = precioValido; 
            prod.Stock = stockValido;   

            MessageBox.Show("Producto actualizado correctamente.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            RefrescarListaProducto();
            LimpiarCampos();
        }

        private void btmVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}