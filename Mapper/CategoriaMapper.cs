using Entity;
using Microsoft.Data.SqlClient;

namespace Mapper
{
    public class CategoriaMapper
    {
        public static Categoria Map(SqlDataReader reader)
        {
            Categoria categoria = new Categoria
            {
                Id = Convert.ToInt32(reader["ID_CATEGORIA"]),
                Descripcion = reader["Descripcion"].ToString()
            };
            return categoria;
        }
    }
}
