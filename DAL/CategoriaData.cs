using Entity;
using Mapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class CategoriaData
    {
        private string connectionString = ConnectionStringUtils.GetConnectionString();

        // 1) Ver todas las categorias
        public List<Categoria> VerTodasLasCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Categoria";
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        Categoria categoria = CategoriaMapper.Map(reader);
                        categorias.Add(categoria);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las categorías: " + ex.Message);
            }
            return categorias;
        }

        public Categoria GetCategoriaById(int id)
        {
            Categoria categoria = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Categoria WHERE ID_CATEGORIA = @Id";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", id);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        categoria = CategoriaMapper.Map(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la categoría por ID: " + ex.Message);
            }
            return categoria;
        }

        // Sobrecarga para usar con SqlConnection existente (para transacciones)
        public Categoria GetCategoriaById(int id, SqlConnection connection, SqlTransaction transaction = null)
        {
            Categoria categoria = null;
            try
            {
                string query = "SELECT * FROM Categoria WHERE ID_CATEGORIA = @Id";
                SqlCommand command = new SqlCommand(query, connection, transaction);
                command.Parameters.AddWithValue("@Id", id);
                
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    categoria = CategoriaMapper.Map(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la categoría por ID: " + ex.Message);
            }
            return categoria;
        }
    }
}
