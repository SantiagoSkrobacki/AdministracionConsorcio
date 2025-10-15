using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class mp_pago : IDal<BE.Pago>
    {
        Acceso acc = new Acceso();
        public int Agregar(Pago pago)
        {
            int fa = 0;
            SqlParameter[] parametros = new SqlParameter[6];
            parametros[0] = new SqlParameter("nroPago", pago.NroPago);
            parametros[1] = new SqlParameter("nroLote", pago.Lote.NumeroLote);
            parametros[2] = new SqlParameter("Ubicacion", pago.Ubicacion.ID);
            parametros[3] = new SqlParameter("m2total", pago.Lote.TotalMetrosCuadrados);
            parametros[4] = new SqlParameter("preciom2", pago.Ubicacion.Valorm2);
            parametros[5] = new SqlParameter("total", pago.Total);
            fa = acc.Escribir("AgregarPago",parametros);
            return fa;
        }

  

        public object ObtenerNuevoIDPago()
        {
            object id = null;
            id = acc.ObtenerDato("CalcularIDPago", null);
            return id;
        }

        public int Editar(Pago claseBE)
        {
            throw new NotImplementedException();
        }

        public int Eliminar(Pago claseBE)
        {
            throw new NotImplementedException();
        }

        public List<Pago> Listar(Pago claseBE)
        {
            throw new NotImplementedException();
        }
    }
}
