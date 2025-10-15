using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Lote
    {
		public Lote() { }
		public Lote(int numeroLote, string nombreprop, int medidafrente, int medidafondo) { 
			NumeroLote = numeroLote;
			NombrePropietario = nombreprop;
			MedidaFrente = medidafrente;
			MedidaFondo = medidafondo;
			//TotalMetrosCuadrados = totalm2;
		}

		private int _numeroLote;
		public int NumeroLote
		{
			get { return _numeroLote; }
			set { _numeroLote = value; }
		}

		private string _nombrePropietario;
		public string NombrePropietario
		{
			get { return _nombrePropietario; }
			set { _nombrePropietario = value; }
		}

		private int _medidaFrente;

		public int MedidaFrente
		{
			get { return _medidaFrente; }
			set { _medidaFrente = value; }
		}

		private int medidaFondo;
		public int MedidaFondo
		{
			get { return medidaFondo; }
			set { medidaFondo = value; }
		}

		private int totalMetrosCudrados;
		public int TotalMetrosCuadrados
		{
            get { return totalMetrosCudrados; }
            set { totalMetrosCudrados = value; }
        }

        public int MetrosCalculados
        {
            get { return medidaFondo * _medidaFrente; }
        }



    }
}
