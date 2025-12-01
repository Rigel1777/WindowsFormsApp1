using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1.CapaEntidades;

namespace WindowsFormsApp1.CapaDatos
{
    public class ClienteDAL
    {
        //Traer todos los registros de la tabla cliente
        public DataTable Listas()

        {
            DataTable dt = new DataTable();//Tabla de memoria
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            //SqlConnection: Crea una conexion a la base de datos
            {
                string sql = "SELECT Id, Nombre, Dui, Telefono, Correo, Estado FROM Cliente";
                //Esto es una sentencia squl para trer los datos de la tabla cliente
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                //Sqlcomand: sentencia de sql que devuelve todos los registros
                {
                    cn.Open(); //Abrir la conexion
                    new SqlDataAdapter(cmd).Fill(dt);
                    //SqlDataAdapter: ejecuta el comando y llena las tablas
                }

            }
            return dt;
        }
        public int Insertar(Clientess c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            //SqlConnection: Crea una conexion a la base de datos
            {
                string sql = "INSERT INTO Cliente (Nombre,Dui,Telefono,Correo,Estado) " +
                    "VALUES (@nombre,@dui,@telefono,@correo,@estado);SELECT SCOPE_IDENTITY();";
                //Esto es una sentencia squl para trer los datos de la tabla cliente
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                //Sqlcomand: sentencia de sql que devuelve todos los registros
                {
                    cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@dui", c.Dui);
                    cmd.Parameters.AddWithValue("@telefono", c.Telefono);
                    cmd.Parameters.AddWithValue("@correo", c.Correo);
                    cmd.Parameters.AddWithValue("@estado", c.Estado);
                    cn.Open();//Abrir la conexion
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }

            }
        }
        //Actualiza el registro
        public bool Actualizar(Clientess c)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            //SqlConnection: Crea una conexion a la base de datos
            {
                string sql = "UPDATE Cliente SET Nombre=@nombre, Dui=@dui, " +
                    "Telefono=@telefono, Correo=@correo, Estado=@estado " +
                    "WHERE Id=@id";
                //Esto es una sentencia squl para trer los datos de la tabla cliente
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                //Sqlcomand: sentencia de sql que devuelve todos los registros
                {
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@dui", c.Dui);
                    cmd.Parameters.AddWithValue("@telefono", c.Telefono);
                    cmd.Parameters.AddWithValue("@correo", c.Correo);
                    cmd.Parameters.AddWithValue("@estado", c.Estado);
                    cn.Open();//Abrir la conexion
                    return cmd.ExecuteNonQuery() > 0;
                    //ExecuteNonQuery: ejecuta la sentencia y devuelve
                    //el numero de filas afectadas
                }

            }
        }
        //ELIMINAR UN REGISTRO DE LA TABLA CLIENTE
        public bool Elimina(int id)
        {
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            //SqlConnection: Crea una conexion a la base de datos
            {
                string sql = "DELETE FROM Cliente WHERE Id=@id";
                //Esto es una sentencia squl para trer los datos de la tabla cliente
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                //Sqlcomand: sentencia de sql que devuelve todos los registros
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    cn.Open();//Abrir la conexion
                    return cmd.ExecuteNonQuery() > 0;
                    //ExecuteNonQuery: ejecuta la sentencia y devuelve
                    //el numero de filas afectadas
                }
            }
        }
        //FILTRAR REGISTROS POR NOMBRE Y TELEFONO
        public DataTable Buscar(string filtro)

        {
            DataTable dt = new DataTable();//TABLA EN MEMORIA
            using (SqlConnection cn = new SqlConnection(Conexion.Cadena))
            //SqlConnection: Crea una conexion a la base de datos
            {
                string sql = @"SELECT Id, Nombre, Dui, Telefono, Correo, Estado 
                               FROM Cliente
                               WHERE Nombre LIKE @filtro OR Telefono LIKE @filtro";
                //Esto es una sentencia squl para trer los datos de la tabla cliente
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                //Sqlcomand: sentencia de sql que devuelve todos los registros
                {
                    cmd.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    cn.Open();//Abrir la conexion
                    new SqlDataAdapter(cmd).Fill(dt);
                    //SqlDataAdapter: ejecuta el comando y llena la tabla en memoria

                }
            }
            return dt;//retorna la tabla con los registros 

        }
        //Cambie todo el cliente a clientess
        public static List<Clientess> ListasActivos()
        {
            List<Clientess> lista = new List<Clientess>();

            using (SqlConnection con = new SqlConnection(Conexion.Cadena))
            {
                string sql = "SELECT * FROM Cliente WHERE Estado = 1";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Clientess
                            {
                                Id = Convert.ToInt32(dr["Id"]),
                                Nombre = dr["Nombre"].ToString(),
                                Dui = dr["Dui"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
            }

            return lista;
        }

    }
}
