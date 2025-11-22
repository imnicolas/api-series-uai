using DAL;
using Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace BLL
{
    public class PeliculaService
    {
        private PeliculaData peliculaData = new PeliculaData();
        private List<Pelicula> borrador = new List<Pelicula>();

        // 1) Dar de alta una Pelicula
        public void DarDeAltaPelicula(Pelicula pelicula)
        {
            try
            {
                peliculaData.DarDeAltaPelicula(pelicula);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al dar de alta la pelicula: " + ex.Message);
            }
        }

        // 2) Ver todas las peliculas
        public List<Pelicula> VerTodasLasPeliculas()
        {
            try
            {
                return peliculaData.VerTodasLasPeliculasOptimizado();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener la lista de peliculas: " + ex.Message);
            }
        }

        // 3) Eliminar una Pelicula
        public void EliminarPelicula(int idPelicula)
        {
            List<Pelicula> listaDePelis;
            listaDePelis = peliculaData.VerTodasLasPeliculasOptimizado();

            if(listaDePelis.Any(p => p.IdPelicula == idPelicula) == false)
            {
                throw new Exception("No existe una pelicula con el ID ingresado");
            }

            try
            {
                peliculaData.EliminarPelicula(idPelicula);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar la pelicula: " + ex.Message);
            }
        }

        // 4) Modificar la calificacion de una pelicula a partir del ID de la misma. 
        public void ModificarCalificacionDePelicula(int idPeli, int nuevaCalificacion)
        {
            List<Pelicula> listaDePelis;
            listaDePelis = peliculaData.VerTodasLasPeliculasOptimizado();

            if (listaDePelis.Any(p => p.IdPelicula == idPeli) == false)
            {
                throw new Exception("No existe una pelicula con el ID ingresado");
            }

            if (nuevaCalificacion < 1 || nuevaCalificacion > 10)
            {
                throw new Exception("La calificación debe estar entre 1 y 10");
            }

            try
            {
                peliculaData.ModificarCalificacionPelicula(idPeli, nuevaCalificacion);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al modificar la calificación de la pelicula: " + ex.Message);
            }
        }

        public void AgregarPeliculaABorrador(Pelicula pelicula)
        {
            if (pelicula == null)
            {
                throw new ArgumentNullException(nameof(pelicula), "La película no puede ser nula");
            }

            if (string.IsNullOrWhiteSpace(pelicula.Titulo))
            {
                throw new Exception("El título de la película es requerido");
            }

            if (pelicula.Categoria == null)
            {
                throw new Exception("La categoría de la película es requerida");
            }

            borrador.Add(pelicula);
        }

        public List<Pelicula> ObtenerBorrador()
        {
            return new List<Pelicula>(borrador);
        }

        public void LimpiarBorrador()
        {
            borrador.Clear();
        }

        public void PersistirBorrador()
        {
            if (borrador.Count == 0)
            {
                throw new Exception("No hay películas en el borrador para persistir");
            }

            string connectionString = ConfigurationManager.ConnectionStrings["databaseUaiSeriesPeliculas"].ConnectionString;

            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        SqlTransaction transaction = connection.BeginTransaction();

                        try
                        {
                            // Persistir cada película del borrador
                            foreach (Pelicula pelicula in borrador)
                            {
                                peliculaData.DarDeAltaPelicula(pelicula, connection, transaction);
                            }

                            transaction.Commit();
                            scope.Complete();
                            LimpiarBorrador();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al persistir el borrador de películas: {ex.Message}. Todas las operaciones fueron revertidas.");
                }
            }
        }

        public int ObtenerCantidadEnBorrador()
        {
            return borrador.Count;
        }
    }
}
