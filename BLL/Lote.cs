using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Lote
    {
        DAL.mp_lote mapper = new DAL.mp_lote();

        public int Agregar(BE.Lote lote)
        {
            return mapper.Agregar(lote);
        }

        public object ObtenerNuevoID()
        {
            return mapper.ObtenerNuevoIDLote();
        }

        public int ObtenerM2(int lote)
        {
            return mapper.BuscarM2Totales(lote);
        }
    }
}
