namespace GUI
{
    partial class AgregarLote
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
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.nombrePropietarioBOX = new System.Windows.Forms.TextBox();
            this.medidaFrenteBOX = new System.Windows.Forms.TextBox();
            this.medidaFondoBOX = new System.Windows.Forms.TextBox();
            this.AgregarBTN = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(36, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "nombre propietario";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "medida fondo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(36, 139);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "medida frente";
            // 
            // nombrePropietarioBOX
            // 
            this.nombrePropietarioBOX.Location = new System.Drawing.Point(227, 96);
            this.nombrePropietarioBOX.Name = "nombrePropietarioBOX";
            this.nombrePropietarioBOX.Size = new System.Drawing.Size(100, 20);
            this.nombrePropietarioBOX.TabIndex = 6;
            // 
            // medidaFrenteBOX
            // 
            this.medidaFrenteBOX.Location = new System.Drawing.Point(227, 137);
            this.medidaFrenteBOX.Name = "medidaFrenteBOX";
            this.medidaFrenteBOX.Size = new System.Drawing.Size(100, 20);
            this.medidaFrenteBOX.TabIndex = 7;
            // 
            // medidaFondoBOX
            // 
            this.medidaFondoBOX.Location = new System.Drawing.Point(227, 180);
            this.medidaFondoBOX.Name = "medidaFondoBOX";
            this.medidaFondoBOX.Size = new System.Drawing.Size(100, 20);
            this.medidaFondoBOX.TabIndex = 8;
            // 
            // AgregarBTN
            // 
            this.AgregarBTN.Location = new System.Drawing.Point(120, 232);
            this.AgregarBTN.Name = "AgregarBTN";
            this.AgregarBTN.Size = new System.Drawing.Size(151, 40);
            this.AgregarBTN.TabIndex = 10;
            this.AgregarBTN.Text = "Agregar";
            this.AgregarBTN.UseVisualStyleBackColor = true;
            this.AgregarBTN.Click += new System.EventHandler(this.AgregarBTN_Click);
            // 
            // AgregarLote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.AgregarBTN);
            this.Controls.Add(this.medidaFondoBOX);
            this.Controls.Add(this.medidaFrenteBOX);
            this.Controls.Add(this.nombrePropietarioBOX);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Name = "AgregarLote";
            this.Text = "AgregarLote";
            this.Load += new System.EventHandler(this.AgregarLote_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox nombrePropietarioBOX;
        private System.Windows.Forms.TextBox medidaFrenteBOX;
        private System.Windows.Forms.TextBox medidaFondoBOX;
        private System.Windows.Forms.Button AgregarBTN;
    }
}