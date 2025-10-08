namespace Lista_sencilla
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtDato = new System.Windows.Forms.TextBox();
            this.btnInicio = new System.Windows.Forms.Button();
            this.btnFinal = new System.Windows.Forms.Button();
            this.btnnMostrar = new System.Windows.Forms.Button();
            this.lstElementos = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtDato
            // 
            this.txtDato.Location = new System.Drawing.Point(30, 93);
            this.txtDato.Name = "txtDato";
            this.txtDato.Size = new System.Drawing.Size(148, 22);
            this.txtDato.TabIndex = 0;
            // 
            // btnInicio
            // 
            this.btnInicio.Location = new System.Drawing.Point(30, 136);
            this.btnInicio.Name = "btnInicio";
            this.btnInicio.Size = new System.Drawing.Size(148, 52);
            this.btnInicio.TabIndex = 1;
            this.btnInicio.Text = "Insertar al inicio";
            this.btnInicio.UseVisualStyleBackColor = true;
            this.btnInicio.Click += new System.EventHandler(this.btnInicio_Click_1);
            // 
            // btnFinal
            // 
            this.btnFinal.Location = new System.Drawing.Point(30, 194);
            this.btnFinal.Name = "btnFinal";
            this.btnFinal.Size = new System.Drawing.Size(148, 52);
            this.btnFinal.TabIndex = 2;
            this.btnFinal.Text = "Insertar al final";
            this.btnFinal.UseVisualStyleBackColor = true;
            this.btnFinal.Click += new System.EventHandler(this.btnFinal_Click_1);
            // 
            // btnnMostrar
            // 
            this.btnnMostrar.Location = new System.Drawing.Point(30, 252);
            this.btnnMostrar.Name = "btnnMostrar";
            this.btnnMostrar.Size = new System.Drawing.Size(148, 52);
            this.btnnMostrar.TabIndex = 3;
            this.btnnMostrar.Text = "Mostrar";
            this.btnnMostrar.UseVisualStyleBackColor = true;
            this.btnnMostrar.Click += new System.EventHandler(this.btnnMostrar_Click);
            // 
            // lstElementos
            // 
            this.lstElementos.FormattingEnabled = true;
            this.lstElementos.ItemHeight = 16;
            this.lstElementos.Location = new System.Drawing.Point(221, 136);
            this.lstElementos.Name = "lstElementos";
            this.lstElementos.Size = new System.Drawing.Size(215, 164);
            this.lstElementos.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(27, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Inserte un numero: ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(495, 339);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstElementos);
            this.Controls.Add(this.btnnMostrar);
            this.Controls.Add(this.btnFinal);
            this.Controls.Add(this.btnInicio);
            this.Controls.Add(this.txtDato);
            this.Name = "Form1";
            this.Text = "Lista sencilla";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDato;
        private System.Windows.Forms.Button btnInicio;
        private System.Windows.Forms.Button btnFinal;
        private System.Windows.Forms.Button btnnMostrar;
        private System.Windows.Forms.ListBox lstElementos;
        private System.Windows.Forms.Label label1;
    }
}

