using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Ubicacion
    {
        public Ubicacion() { }

        DAL.mp_ubicacion mapper = new DAL.mp_ubicacion();

        public int Agregar(BE.Ubicacion ubi) {
            return mapper.Agregar(ubi);
        }
    }
}
