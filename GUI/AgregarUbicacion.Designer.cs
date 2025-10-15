namespace GUI
{
    partial class AgregarUbicacion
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.idUbicacionBOX = new System.Windows.Forms.TextBox();
            this.descripcionBOX = new System.Windows.Forms.TextBox();
            this.valorm2BOX = new System.Windows.Forms.TextBox();
            this.AgregarUbicacionBOX = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(43, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID ubicacion";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(43, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Descripcion";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(43, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Valor m2";
            // 
            // idUbicacionBOX
            // 
            this.idUbicacionBOX.Location = new System.Drawing.Point(167, 51);
            this.idUbicacionBOX.Name = "idUbicacionBOX";
            this.idUbicacionBOX.Size = new System.Drawing.Size(100, 20);
            this.idUbicacionBOX.TabIndex = 3;
            // 
            // descripcionBOX
            // 
            this.descripcionBOX.Location = new System.Drawing.Point(167, 92);
            this.descripcionBOX.Name = "descripcionBOX";
            this.descripcionBOX.Size = new System.Drawing.Size(100, 20);
            this.descripcionBOX.TabIndex = 4;
            // 
            // valorm2BOX
            // 
            this.valorm2BOX.Location = new System.Drawing.Point(167, 139);
            this.valorm2BOX.Name = "valorm2BOX";
            this.valorm2BOX.Size = new System.Drawing.Size(100, 20);
            this.valorm2BOX.TabIndex = 5;
            // 
            // AgregarUbicacionBOX
            // 
            this.AgregarUbicacionBOX.Location = new System.Drawing.Point(92, 180);
            this.AgregarUbicacionBOX.Name = "AgregarUbicacionBOX";
            this.AgregarUbicacionBOX.Size = new System.Drawing.Size(131, 48);
            this.AgregarUbicacionBOX.TabIndex = 6;
            this.AgregarUbicacionBOX.Text = "Agregar Ubicacion";
            this.AgregarUbicacionBOX.UseVisualStyleBackColor = true;
            this.AgregarUbicacionBOX.Click += new System.EventHandler(this.AgregarUbicacionBOX_Click);
            // 
            // AgregarUbicacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AgregarUbicacionBOX);
            this.Controls.Add(this.valorm2BOX);
            this.Controls.Add(this.descripcionBOX);
            this.Controls.Add(this.idUbicacionBOX);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "AgregarUbicacion";
            this.Text = "AgregarUbicacion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox idUbicacionBOX;
        private System.Windows.Forms.TextBox descripcionBOX;
        private System.Windows.Forms.TextBox valorm2BOX;
        private System.Windows.Forms.Button AgregarUbicacionBOX;
    }
}