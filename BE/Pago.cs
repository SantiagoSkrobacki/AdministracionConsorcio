using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Pago
    {

        public Pago() { }
        public Pago(int nroPago,Lote lote, Ubicacion ubicacion) { }

        private int nroPago;
        public int NroPago
        {
            get { return nroPago; }
            set { nroPago = value; }
        }

        private Lote _lote;
        public Lote Lote
        {
            get { return _lote; }
            set { _lote = value; }
        }

        private Ubicacion ubicacion;
        public Ubicacion Ubicacion
        {
            get { return ubicacion; }
            set { ubicacion = value; }
        }


        private double total;
        public double Total
        {
            get {
                total = Ubicacion.Valorm2 * Lote.TotalMetrosCuadrados;
                return total; }
            set { total = value; }
        }


    }
}
