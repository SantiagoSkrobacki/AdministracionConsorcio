using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class mp_lote : IDal<BE.Lote>
    {

        Acceso acc = new Acceso();  
        public int Agregar(Lote lote)
        {
            int fa = 0;
            SqlParameter[] parametro = new SqlParameter[5];
            parametro[0] = new SqlParameter("numeroLote", lote.NumeroLote);
            parametro[1] = new SqlParameter("nombreProp", lote.NombrePropietario);
            parametro[2] = new SqlParameter("medidaFrent", lote.MedidaFrente);
            parametro[3] = new SqlParameter("medidaFond", lote.MedidaFondo);
            parametro[4] = new SqlParameter("totalMetros2",lote.MetrosCalculados);
            fa = acc.Escribir("AgregarLote",parametro);
            return fa;
        }
        public int BuscarM2Totales(int numeroLote)
        {
            int total = 0;
            SqlParameter[] parametro = new SqlParameter[1];
            parametro[0] = new SqlParameter("nroLote", numeroLote);
            total = Convert.ToInt32(acc.ObtenerDato("ObtenerM2Lote", parametro));
            return total;
        }
        public object ObtenerNuevoIDLote()
        {
            object id = null;
            id = acc.ObtenerDato("CalcularIDLote", null);
            return id;
        }
        public int Editar(Lote claseBE)
        {
            throw new NotImplementedException();
        }

        public int Eliminar(Lote claseBE)
        {
            throw new NotImplementedException();
        }

        public List<Lote> Listar(Lote claseBE)
        {
            throw new NotImplementedException();
        }
    }
}
