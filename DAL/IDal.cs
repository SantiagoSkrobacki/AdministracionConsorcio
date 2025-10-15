using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IDal<T>
    {
        int Agregar(T claseBE);
        int Editar(T claseBE);
        int Eliminar(T claseBE);
        List<T> Listar(T claseBE);
    }
}
