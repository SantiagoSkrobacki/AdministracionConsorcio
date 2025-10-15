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
    public partial class AgregarLote : Form
    {
        public AgregarLote()
        {
            InitializeComponent();
        }

        BLL.Lote bllote = new BLL.Lote();
        private void AgregarLote_Load(object sender, EventArgs e)
        {

        }

        private void AgregarBTN_Click(object sender, EventArgs e)
        {        
            try
            {
                BE.Lote lote = new BE.Lote(Convert.ToInt32(bllote.ObtenerNuevoID()), nombrePropietarioBOX.Text, Convert.ToInt32(medidaFrenteBOX.Text), Convert.ToInt32(medidaFondoBOX.Text));
                bllote.Agregar(lote);
                MessageBox.Show("lote agregado");
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
