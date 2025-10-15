using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class mp_ubicacion : IDal<BE.Ubicacion>
    {
        Acceso acceso = new Acceso();
        public int Agregar(Ubicacion ubicacion)
        {
            int fa = 0;
            SqlParameter[] parametros = new SqlParameter[3];
            parametros[0] = new SqlParameter("idUbicacion", ubicacion.ID);
            parametros[1] = new SqlParameter("descripcion", ubicacion.Descripcion);
            parametros[2] = new SqlParameter("valorm2", ubicacion.Valorm2);
            fa = acceso.Escribir("AltaUbicacion",parametros);
            return fa;
        }

        public int Editar(Ubicacion claseBE)
        {
            throw new NotImplementedException();
        }

        public int Eliminar(Ubicacion claseBE)
        {
            throw new NotImplementedException();
        }

        public List<Ubicacion> Listar(Ubicacion claseBE)
        {
            throw new NotImplementedException();
        }
    }
}
