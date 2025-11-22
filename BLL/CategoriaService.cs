using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class CategoriaService
    {
        private CategoriaData categoriaData = new CategoriaData();

        public List<Entity.Categoria> VerTodasLasCategorias()
        {
            return categoriaData.VerTodasLasCategorias();
        }
    }
}
