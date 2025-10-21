namespace _3OLIDTS_RodrigoNandayapa_09_c_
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
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.tbLimiteTemp = new System.Windows.Forms.TextBox();
            this.lbLimiteTemp = new System.Windows.Forms.Label();
            this.lbTemperatura = new System.Windows.Forms.Label();
            this.lbTituloTempe = new System.Windows.Forms.Label();
            this.lbConexion = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnConectar
            // 
            this.btnConectar.BackColor = System.Drawing.Color.DarkSlateBlue;
            this.btnConectar.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConectar.Location = new System.Drawing.Point(77, 420);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(137, 56);
            this.btnConectar.TabIndex = 0;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.BackColor = System.Drawing.Color.MediumPurple;
            this.btnDesconectar.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDesconectar.Location = new System.Drawing.Point(424, 420);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(162, 56);
            this.btnDesconectar.TabIndex = 1;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = false;
            this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click);
            // 
            // tbLimiteTemp
            // 
            this.tbLimiteTemp.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbLimiteTemp.Location = new System.Drawing.Point(84, 131);
            this.tbLimiteTemp.Name = "tbLimiteTemp";
            this.tbLimiteTemp.Size = new System.Drawing.Size(142, 39);
            this.tbLimiteTemp.TabIndex = 2;
            this.tbLimiteTemp.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lbLimiteTemp
            // 
            this.lbLimiteTemp.AutoSize = true;
            this.lbLimiteTemp.BackColor = System.Drawing.Color.Transparent;
            this.lbLimiteTemp.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbLimiteTemp.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbLimiteTemp.Location = new System.Drawing.Point(78, 58);
            this.lbLimiteTemp.Name = "lbLimiteTemp";
            this.lbLimiteTemp.Size = new System.Drawing.Size(259, 32);
            this.lbLimiteTemp.TabIndex = 3;
            this.lbLimiteTemp.Text = "Limite de Temperatura:";
            // 
            // lbTemperatura
            // 
            this.lbTemperatura.AutoSize = true;
            this.lbTemperatura.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbTemperatura.Font = new System.Drawing.Font("Nirmala UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTemperatura.Location = new System.Drawing.Point(546, 225);
            this.lbTemperatura.Name = "lbTemperatura";
            this.lbTemperatura.Size = new System.Drawing.Size(95, 45);
            this.lbTemperatura.TabIndex = 4;
            this.lbTemperatura.Text = "00.00";
            // 
            // lbTituloTempe
            // 
            this.lbTituloTempe.AutoSize = true;
            this.lbTituloTempe.BackColor = System.Drawing.Color.Transparent;
            this.lbTituloTempe.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTituloTempe.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbTituloTempe.Location = new System.Drawing.Point(523, 161);
            this.lbTituloTempe.Name = "lbTituloTempe";
            this.lbTituloTempe.Size = new System.Drawing.Size(153, 32);
            this.lbTituloTempe.TabIndex = 5;
            this.lbTituloTempe.Text = "Temperatura:";
            // 
            // lbConexion
            // 
            this.lbConexion.AutoSize = true;
            this.lbConexion.BackColor = System.Drawing.Color.Transparent;
            this.lbConexion.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbConexion.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lbConexion.Location = new System.Drawing.Point(66, 359);
            this.lbConexion.Name = "lbConexion";
            this.lbConexion.Size = new System.Drawing.Size(155, 32);
            this.lbConexion.TabIndex = 6;
            this.lbConexion.Text = "Sin Conexion";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3OLIDTS_RodrigoNandayapa_09_c_.Properties.Resources.pre_01;
            this.ClientSize = new System.Drawing.Size(739, 589);
            this.Controls.Add(this.lbConexion);
            this.Controls.Add(this.lbTituloTempe);
            this.Controls.Add(this.lbTemperatura);
            this.Controls.Add(this.lbLimiteTemp);
            this.Controls.Add(this.tbLimiteTemp);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.btnConectar);
            this.Name = "Form1";
            this.Text = "Actividad 09 - Servor Motor y Sensor de Temperatura";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.TextBox tbLimiteTemp;
        private System.Windows.Forms.Label lbLimiteTemp;
        private System.Windows.Forms.Label lbTemperatura;
        private System.Windows.Forms.Label lbTituloTempe;
        private System.Windows.Forms.Label lbConexion;
    }
}

