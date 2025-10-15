using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Ubicacion
    {
		private string id;
		public string ID
		{
			get { return id; }
			set { id = value;}
		}

		private string descripcion;
		public string Descripcion
		{
			get { return descripcion; }
			set { descripcion = value; }
		}

		private double valorm2;
		public double Valorm2
		{
			get {
				if (id == "A1") { valorm2 = 1500; }
                if (id == "M1") { valorm2 = 1200; }
                if (id == "F1") { valorm2 = 1000; }
				return valorm2;
                ; }
			set { valorm2 = value; }
		}



	}
}
