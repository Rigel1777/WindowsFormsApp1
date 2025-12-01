using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.CapaDatos;
using WindowsFormsApp1.CapaEntidades;

namespace WindowsFormsApp1.CapaNegocios
{
    public class ClienteBLL
    {
        //Crear un objeto tipo dal para poder acceder a sus metodos
        ClienteDAL dal = new ClienteDAL();

        //Metodo para listar todos los registros de la tabla cliente
        public DataTable Listas()
        {
            return dal.Listas();
            //La BLL no toca la base de datos
        }

        public int Guardar(Clientess c)
        {
            //Validaciones de negocio
            if (string.IsNullOrWhiteSpace(c.Nombre))
                throw new Exception("El nombre del cliente es obligatorio.");
            //Si el Id es 0, es un nuevo registro INSERT
            if (c.Id == 0)
            {
                MessageBox.Show("Registro insertado correctamente.", "Aviso",
                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                return dal.Insertar(c);
               
            }
            else
            {
                //Si el Id trae un valor, es una actualizacion UPDATE
                dal.Actualizar(c);
                MessageBox.Show("Registro actualizado correctamente.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return c.Id;
            }     
        }
        //Metodo para eliminar un registro de la tabla cliente
        public bool Eliminar(int id)
        {
            MessageBox.Show("Registro eliminado correctamente.", "Aviso",
               MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return dal.Elimina(id);
           
        }

        //Metodo para buscar un registro de la tabla cliente por nombre y telefono
        public DataTable Buscar(string filtro)
        {
            return dal.Buscar(filtro);
        }

    }

}
