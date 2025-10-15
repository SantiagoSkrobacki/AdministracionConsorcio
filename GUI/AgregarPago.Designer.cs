namespace GUI
{
    partial class AgregarPago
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nroLoteBOX = new System.Windows.Forms.TextBox();
            this.ubicacionBOX = new System.Windows.Forms.TextBox();
            this.agregarPagoBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(48, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nro Lote";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(48, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Ubicacion";
            // 
            // nroLoteBOX
            // 
            this.nroLoteBOX.Location = new System.Drawing.Point(167, 82);
            this.nroLoteBOX.Name = "nroLoteBOX";
            this.nroLoteBOX.Size = new System.Drawing.Size(100, 20);
            this.nroLoteBOX.TabIndex = 7;
            // 
            // ubicacionBOX
            // 
            this.ubicacionBOX.Location = new System.Drawing.Point(167, 118);
            this.ubicacionBOX.Name = "ubicacionBOX";
            this.ubicacionBOX.Size = new System.Drawing.Size(100, 20);
            this.ubicacionBOX.TabIndex = 8;
            // 
            // agregarPagoBTN
            // 
            this.agregarPagoBTN.Location = new System.Drawing.Point(82, 168);
            this.agregarPagoBTN.Name = "agregarPagoBTN";
            this.agregarPagoBTN.Size = new System.Drawing.Size(154, 36);
            this.agregarPagoBTN.TabIndex = 12;
            this.agregarPagoBTN.Text = "Agregar Pago";
            this.agregarPagoBTN.UseVisualStyleBackColor = true;
            this.agregarPagoBTN.Click += new System.EventHandler(this.agregarPagoBTN_Click);
            // 
            // AgregarPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.agregarPagoBTN);
            this.Controls.Add(this.ubicacionBOX);
            this.Controls.Add(this.nroLoteBOX);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Name = "AgregarPago";
            this.Text = "AgregarPago";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox nroLoteBOX;
        private System.Windows.Forms.TextBox ubicacionBOX;
        private System.Windows.Forms.Button agregarPagoBTN;
    }
}