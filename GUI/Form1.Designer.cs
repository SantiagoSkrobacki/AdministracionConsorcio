namespace GUI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.lotesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarLoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ubicacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarUbicacionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pagoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.agregarPagoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lotesToolStripMenuItem,
            this.ubicacionToolStripMenuItem,
            this.pagoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // lotesToolStripMenuItem
            // 
            this.lotesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarLoteToolStripMenuItem});
            this.lotesToolStripMenuItem.Name = "lotesToolStripMenuItem";
            this.lotesToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.lotesToolStripMenuItem.Text = "Lotes";
            // 
            // agregarLoteToolStripMenuItem
            // 
            this.agregarLoteToolStripMenuItem.Name = "agregarLoteToolStripMenuItem";
            this.agregarLoteToolStripMenuItem.Size = new System.Drawing.Size(142, 22);
            this.agregarLoteToolStripMenuItem.Text = "Agregar Lote";
            this.agregarLoteToolStripMenuItem.Click += new System.EventHandler(this.agregarLoteToolStripMenuItem_Click);
            // 
            // ubicacionToolStripMenuItem
            // 
            this.ubicacionToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarUbicacionToolStripMenuItem});
            this.ubicacionToolStripMenuItem.Name = "ubicacionToolStripMenuItem";
            this.ubicacionToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.ubicacionToolStripMenuItem.Text = "Ubicacion";
            // 
            // agregarUbicacionToolStripMenuItem
            // 
            this.agregarUbicacionToolStripMenuItem.Name = "agregarUbicacionToolStripMenuItem";
            this.agregarUbicacionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.agregarUbicacionToolStripMenuItem.Text = "Agregar Ubicacion";
            this.agregarUbicacionToolStripMenuItem.Click += new System.EventHandler(this.agregarUbicacionToolStripMenuItem_Click);
            // 
            // pagoToolStripMenuItem
            // 
            this.pagoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.agregarPagoToolStripMenuItem});
            this.pagoToolStripMenuItem.Name = "pagoToolStripMenuItem";
            this.pagoToolStripMenuItem.Size = new System.Drawing.Size(46, 20);
            this.pagoToolStripMenuItem.Text = "Pago";
            // 
            // agregarPagoToolStripMenuItem
            // 
            this.agregarPagoToolStripMenuItem.Name = "agregarPagoToolStripMenuItem";
            this.agregarPagoToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.agregarPagoToolStripMenuItem.Text = "Agregar Pago";
            this.agregarPagoToolStripMenuItem.Click += new System.EventHandler(this.agregarPagoToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem lotesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarLoteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ubicacionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarUbicacionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pagoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem agregarPagoToolStripMenuItem;
    }
}