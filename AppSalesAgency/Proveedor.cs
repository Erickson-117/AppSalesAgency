using AppSalesAgency.CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppSalesAgency
{
    public class Proveedor
    {
        public int ID { get; set; }
        public string Nit { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }
        public string Pagina { get; set; }

        public Proveedor()
        {

        }
        public Proveedor(string nit, string nombre, string apellidos, string telefono, string pagina)
        {
            this.Nit = nit;
            this.Nombre = nombre;
            this.Apellidos = apellidos;
            this.Telefono = telefono;
            this.Pagina = pagina;
        }
        public Proveedor(int id, string nit, string nombre, string apellidos, string telefono, string pagina)
        {
            this.ID = id;
            this.Nit = nit;
            this.Nombre = nombre;
            this.Apellidos = apellidos;
            this.Telefono = telefono;
            this.Pagina = pagina;
        }

        //metodo para almacenar datos a la BD
        public int GuardarProveedor()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().crearConexion();
            string queryInsert = "INSERT INTO Proveedor VALUES(@nit,@nombre,@apellidos,@telefono,@pagina)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@nit", this.Nit);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", this.Apellidos);
            cmd.Parameters.AddWithValue("@telefono", this.Telefono);
            cmd.Parameters.AddWithValue("@pagina", this.Pagina);
            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public DataTable ListarProveedores()
        {
            SqlConnection conex = null;
            DataTable dtProveedores = new DataTable();
            string consulta = "select IdProveedor, Nit,Nombre,Apellidos,Telefono,PaginaWeb from Proveedor";
            conex = Conexion.GetConexion().crearConexion();
            SqlDataAdapter daProveedor = new SqlDataAdapter(consulta, conex);
            daProveedor.Fill(dtProveedores);
            conex.Close();
            return dtProveedores;


        }

        public int ActualizarProveedor()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().crearConexion();
            string queryUpdate = "UPDATE Proveedor SET Nit=@nit, Nombre=@nombre, Apellidos=@apellidos, Telefono=@telefono, PaginaWeb=@pagina WHERE IdProveedor=@ID";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@ID", this.ID);
            cmd.Parameters.AddWithValue("@nit", this.Nit);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            cmd.Parameters.AddWithValue("@apellidos", this.Apellidos);
            cmd.Parameters.AddWithValue("@telefono", this.Telefono);
            cmd.Parameters.AddWithValue("@pagina", this.Pagina);
            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }

        public int EliminarProveedor(int IdProveedor)
        {

            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().crearConexion();
            string queryDelete = "DELETE FROM Proveedor WHERE IdProveedor=@ID";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@ID", IdProveedor);
            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }
    }
}
