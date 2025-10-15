using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public class Pago
    {
        DAL.mp_pago mapper = new DAL.mp_pago();
        public object ObtenerNuevoID()
        {
            return mapper.ObtenerNuevoIDPago();
        }

        public int Agregar(BE.Pago pago)
        {
            return mapper.Agregar(pago);
        }

    }
}
