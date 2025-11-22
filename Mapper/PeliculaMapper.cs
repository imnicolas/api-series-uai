using Entity;
using Microsoft.Data.SqlClient;

namespace Mapper
{
    public class PeliculaMapper
    {
        public static Pelicula Map(SqlDataReader reader, Categoria categoria)
        {
            Pelicula pelicula = new Pelicula
            {
                IdPelicula = Convert.ToInt32(reader["ID_PELICULA"]),
                Categoria = categoria,
                Titulo = reader["Titulo"].ToString(),
                Descripcion = reader["Descripcion"].ToString(),
                AnioLanzamiento = Convert.ToInt32(reader["ANIO_LANZAMIENTO"]),
                Duracion = Convert.ToDecimal(reader["Duracion"]),
                Calificacion = Convert.ToInt32(reader["Calificacion"]),
                FechaAlta = Convert.ToDateTime(reader["FECHA_ALTA"])
            };
            return pelicula;
        }
    }
}
