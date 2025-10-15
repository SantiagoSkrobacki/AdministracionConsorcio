using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class AgregarUbicacion : Form
    {
        public AgregarUbicacion()
        {
            InitializeComponent();
        }

        BLL.Ubicacion bllUbicacion = new BLL.Ubicacion();
        private void AgregarUbicacionBOX_Click(object sender, EventArgs e)
        {
            try
            {
                BE.Ubicacion ubicacion = new BE.Ubicacion();
                ubicacion.ID = idUbicacionBOX.Text;
                ubicacion.Descripcion = descripcionBOX.Text;
                int fa = bllUbicacion.Agregar(ubicacion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ubicacion agregada");
            }
        }
    }
}
