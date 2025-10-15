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
    public partial class AgregarPago : Form
    {
        public AgregarPago()
        {
            InitializeComponent();
        }

        BLL.Lote bllLote = new BLL.Lote();  
        BLL.Pago bllPago = new BLL.Pago();
        BLL.Ubicacion bllUbicacion = new BLL.Ubicacion();
        private void agregarPagoBTN_Click(object sender, EventArgs e)
        {
            try
            {
                BE.Ubicacion ubicacion = new BE.Ubicacion();
                BE.Lote lote = new BE.Lote();
                BE.Pago pago = new BE.Pago();
                ubicacion.ID = ubicacionBOX.Text;
                lote.NumeroLote = Convert.ToInt32(nroLoteBOX.Text);
                lote.TotalMetrosCuadrados = bllLote.ObtenerM2(lote.NumeroLote);
                pago.Ubicacion = ubicacion;
                pago.Lote = lote;
                pago.NroPago = Convert.ToInt32(bllPago.ObtenerNuevoID());
                bllPago.Agregar(pago);
                MessageBox.Show("Pago agregado");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
