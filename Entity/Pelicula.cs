using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity
{
    public class Pelicula
    {
        public int IdPelicula { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int AnioLanzamiento { get; set; }
        public decimal Duracion { get; set; }
        public int Calificacion { get; set; }
        public DateTime FechaAlta { get; set; }
        public Categoria Categoria { get; set; }
    }
}
