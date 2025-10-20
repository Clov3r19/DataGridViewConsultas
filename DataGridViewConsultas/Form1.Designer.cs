namespace DataGridViewConsultas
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
            this.PARAMETRO = new System.Windows.Forms.Label();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.tbParametro = new System.Windows.Forms.TextBox();
            this.dtwParametro = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dtwParametro)).BeginInit();
            this.SuspendLayout();
            // 
            // PARAMETRO
            // 
            this.PARAMETRO.AutoSize = true;
            this.PARAMETRO.Location = new System.Drawing.Point(284, 44);
            this.PARAMETRO.Name = "PARAMETRO";
            this.PARAMETRO.Size = new System.Drawing.Size(75, 13);
            this.PARAMETRO.TabIndex = 0;
            this.PARAMETRO.Text = "PARAMETRO";
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(373, 312);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(75, 23);
            this.btnBuscar.TabIndex = 1;
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.UseVisualStyleBackColor = true;
            // 
            // tbParametro
            // 
            this.tbParametro.Location = new System.Drawing.Point(287, 60);
            this.tbParametro.Name = "tbParametro";
            this.tbParametro.Size = new System.Drawing.Size(251, 20);
            this.tbParametro.TabIndex = 2;
            // 
            // dtwParametro
            // 
            this.dtwParametro.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtwParametro.Location = new System.Drawing.Point(166, 86);
            this.dtwParametro.Name = "dtwParametro";
            this.dtwParametro.Size = new System.Drawing.Size(509, 209);
            this.dtwParametro.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dtwParametro);
            this.Controls.Add(this.tbParametro);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.PARAMETRO);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dtwParametro)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label PARAMETRO;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox tbParametro;
        private System.Windows.Forms.DataGridView dtwParametro;
    }
}

