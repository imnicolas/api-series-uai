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
    public class PeliculaData
    {
        private string connectionString = ConnectionStringUtils.GetConnectionString();
        private CategoriaData categoriaData = new CategoriaData();

        /*
         Requerimientos :
            • Dar de alta una película
            • Consultar y visualizar todas las películas dadas de alta
            • Eliminar una a través del ID de la misma (Actualizar grilla luego de eliminar)
            • Modificar la calificación de una película a partir del ID de la misma (Actualizar grilla luego de modificar)	
         */

        // 1) Dar de alta una Pelicula
        public void DarDeAltaPelicula(Pelicula pelicula)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "INSERT INTO Pelicula (ID_CATEGORIA, Titulo, Descripcion, ANIO_LANZAMIENTO, Duracion, Calificacion, FECHA_ALTA) " +
                                   "VALUES (@IdCategoria, @Titulo, @Descripcion, @AnioLanzamiento, @Duracion, @Calificacion, @FechaAlta)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@IdCategoria", pelicula.Categoria.Id);
                    command.Parameters.AddWithValue("@Titulo", pelicula.Titulo);
                    command.Parameters.AddWithValue("@Descripcion", pelicula.Descripcion);
                    command.Parameters.AddWithValue("@AnioLanzamiento", pelicula.AnioLanzamiento);
                    command.Parameters.AddWithValue("@Duracion", pelicula.Duracion);
                    command.Parameters.AddWithValue("@Calificacion", pelicula.Calificacion);
                    command.Parameters.AddWithValue("@FechaAlta", pelicula.FechaAlta);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al dar de alta la película: " + ex.Message);
            }
        }

        // Sobrecarga para usar con SqlConnection existente (para transacciones)
        public void DarDeAltaPelicula(Pelicula pelicula, SqlConnection connection, SqlTransaction transaction)
        {
            try
            {
                string query = "INSERT INTO Pelicula (ID_CATEGORIA, Titulo, Descripcion, ANIO_LANZAMIENTO, Duracion, Calificacion, FECHA_ALTA) " +
                               "VALUES (@IdCategoria, @Titulo, @Descripcion, @AnioLanzamiento, @Duracion, @Calificacion, @FechaAlta)";
                SqlCommand command = new SqlCommand(query, connection, transaction);
                command.Parameters.AddWithValue("@IdCategoria", pelicula.Categoria.Id);
                command.Parameters.AddWithValue("@Titulo", pelicula.Titulo);
                command.Parameters.AddWithValue("@Descripcion", pelicula.Descripcion);
                command.Parameters.AddWithValue("@AnioLanzamiento", pelicula.AnioLanzamiento);
                command.Parameters.AddWithValue("@Duracion", pelicula.Duracion);
                command.Parameters.AddWithValue("@Calificacion", pelicula.Calificacion);
                command.Parameters.AddWithValue("@FechaAlta", pelicula.FechaAlta);
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al dar de alta la película: " + ex.Message);
            }
        }

        // 2) Ver todas las peliculas
        public List<Pelicula> VerTodasLasPeliculas()
        {
            List<Pelicula> peliculas = new List<Pelicula>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM Pelicula";
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        int idCategoria = Convert.ToInt32(reader["ID_CATEGORIA"]);
                        reader.Close();
                        
                        // Obtener la categoría completa
                        Categoria categoria = categoriaData.GetCategoriaById(idCategoria, connection);
                        
                        // Reabrir el reader
                        reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            Pelicula pelicula = PeliculaMapper.Map(reader, categoria);
                            peliculas.Add(pelicula);
                        }
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar las películas: " + ex.Message);
            }
            return peliculas;
        }

        // 2) Ver todas las peliculas con mapeo usando los mappers
        public List<Pelicula> VerTodasLasPeliculasOptimizado()
        {
            List<Pelicula> peliculas = new List<Pelicula>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT p.ID_PELICULA, p.Titulo, p.Descripcion, p.ANIO_LANZAMIENTO, 
                                           p.Duracion, p.Calificacion, p.FECHA_ALTA,
                                           c.ID_CATEGORIA, c.Descripcion as CategoriaDescripcion 
                                    FROM Pelicula p 
                                    INNER JOIN Categoria c ON p.ID_CATEGORIA = c.ID_CATEGORIA";
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    
                    while (reader.Read())
                    {

                        Categoria categoria = new Categoria
                        {
                            Id = Convert.ToInt32(reader["ID_CATEGORIA"]),
                            Descripcion = reader["CategoriaDescripcion"].ToString()
                        };
                        
                        Pelicula pelicula = PeliculaMapper.Map(reader, categoria);
                        peliculas.Add(pelicula);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al consultar las películas: " + ex.Message);
            }
            return peliculas;
        }

        // 3) Eliminar una Pelicula
        public void EliminarPelicula(int idPelicula)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Pelicula WHERE ID_PELICULA = @IdPelicula";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@IdPelicula", idPelicula);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar la película: " + ex.Message);
            }
        }

        // 4) Modificar la calificacion de una pelicula
        public void ModificarCalificacionPelicula(int idPelicula, int nuevaCalificacion)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Pelicula SET Calificacion = @Calificacion WHERE ID_PELICULA = @IdPelicula";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Calificacion", nuevaCalificacion);
                    command.Parameters.AddWithValue("@IdPelicula", idPelicula);
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar la calificación de la película: " + ex.Message);
            }
        }
    }
}
