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
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; }

        public Categoria()
        {

        }

        public Categoria(int idCategoria, string Nombre)
        {
            this.IdCategoria = idCategoria;
            this.Nombre = Nombre;
        }

        public int gurdarCategoria()
        {
            int resultado = 0;

            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().crearConexion();
            string queryInsert = "INSERT INTO Categoria (Nombre) VALUES (@nombre)";
            SqlCommand cmd = new SqlCommand(queryInsert, conexSQL);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public DataTable ListarCategorias()
        {
            SqlConnection conex = null;
            DataTable dtCategorias = new DataTable();
            string consulta = "SELECT IdCategoria, Nombre FROM Categoria";
            conex = Conexion.GetConexion().crearConexion();
            SqlDataAdapter adapter = new SqlDataAdapter(consulta, conex);
            adapter.Fill(dtCategorias);
            return dtCategorias;
        }

        public int ActualizarCategoria()
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().crearConexion();
            string queryUpdate = "UPDATE Categoria SET Nombre=@nombre WHERE IdCategoria=@idcategoria";
            SqlCommand cmd = new SqlCommand(queryUpdate, conexSQL);
            cmd.Parameters.AddWithValue("@idcategoria", this.IdCategoria);
            cmd.Parameters.AddWithValue("@nombre", this.Nombre);
            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();

            return resultado;
        }

        public int EliminarCategoria(int IdCategoria)
        {
            int resultado = 0;
            SqlConnection conexSQL = new SqlConnection();
            conexSQL = Conexion.GetConexion().crearConexion();
            string queryDelete = "DELETE FROM Categoria WHERE IdCategoria=@idcategoria";
            SqlCommand cmd = new SqlCommand(queryDelete, conexSQL);
            cmd.Parameters.AddWithValue("@idcategoria", IdCategoria);
            conexSQL.Open();
            resultado = cmd.ExecuteNonQuery();
            conexSQL.Close();
            return resultado;
        }
    }
}