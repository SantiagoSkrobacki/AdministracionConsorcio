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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void agregarLoteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AgregarLote agregarLote = new AgregarLote();
            agregarLote.MdiParent = this;
            agregarLote.Show();
        }

        private void agregarUbicacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AgregarUbicacion agregarUbicacion = new AgregarUbicacion();
            agregarUbicacion.MdiParent = this;
            agregarUbicacion.Show();
        }

        private void agregarPagoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AgregarPago agregarPago = new AgregarPago();
            agregarPago.MdiParent = this;
            agregarPago.Show();
        }
    }
}
