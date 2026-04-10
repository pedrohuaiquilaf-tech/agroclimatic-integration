namespace Inguz.Win.AgroclimaticoIntegracion
{
    partial class fAsignarSensorToFarm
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtIdTemperatura = new System.Windows.Forms.TextBox();
            this.txtIdHumedadRelativa = new System.Windows.Forms.TextBox();
            this.txtIdPrecipitacion = new System.Windows.Forms.TextBox();
            this.txtIdRadSolar = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtIdVelViento = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ddlFarm = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTempBaja = new System.Windows.Forms.Label();
            this.txtIdTemperaturaBaja = new System.Windows.Forms.TextBox();
            this.lblTempAlta = new System.Windows.Forms.Label();
            this.txtIdTemperaturaAlta = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtIdTemperaturaAlta);
            this.groupBox1.Controls.Add(this.lblTempAlta);
            this.groupBox1.Controls.Add(this.txtIdTemperaturaBaja);
            this.groupBox1.Controls.Add(this.lblTempBaja);
            this.groupBox1.Controls.Add(this.txtIdTemperatura);
            this.groupBox1.Controls.Add(this.txtIdHumedadRelativa);
            this.groupBox1.Controls.Add(this.txtIdPrecipitacion);
            this.groupBox1.Controls.Add(this.txtIdRadSolar);
            this.groupBox1.Controls.Add(this.btnGuardar);
            this.groupBox1.Controls.Add(this.txtIdVelViento);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(233, 96);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(343, 316);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtIdTemperatura
            // 
            this.txtIdTemperatura.Location = new System.Drawing.Point(176, 157);
            this.txtIdTemperatura.Name = "txtIdTemperatura";
            this.txtIdTemperatura.Size = new System.Drawing.Size(100, 20);
            this.txtIdTemperatura.TabIndex = 19;
            // 
            // txtIdHumedadRelativa
            // 
            this.txtIdHumedadRelativa.Location = new System.Drawing.Point(176, 121);
            this.txtIdHumedadRelativa.Name = "txtIdHumedadRelativa";
            this.txtIdHumedadRelativa.Size = new System.Drawing.Size(100, 20);
            this.txtIdHumedadRelativa.TabIndex = 18;
            // 
            // txtIdPrecipitacion
            // 
            this.txtIdPrecipitacion.Location = new System.Drawing.Point(176, 86);
            this.txtIdPrecipitacion.Name = "txtIdPrecipitacion";
            this.txtIdPrecipitacion.Size = new System.Drawing.Size(100, 20);
            this.txtIdPrecipitacion.TabIndex = 17;
            // 
            // txtIdRadSolar
            // 
            this.txtIdRadSolar.Location = new System.Drawing.Point(176, 53);
            this.txtIdRadSolar.Name = "txtIdRadSolar";
            this.txtIdRadSolar.Size = new System.Drawing.Size(100, 20);
            this.txtIdRadSolar.TabIndex = 16;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(116, 263);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(112, 34);
            this.btnGuardar.TabIndex = 10;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtIdVelViento
            // 
            this.txtIdVelViento.Location = new System.Drawing.Point(176, 18);
            this.txtIdVelViento.Name = "txtIdVelViento";
            this.txtIdVelViento.Size = new System.Drawing.Size(100, 20);
            this.txtIdVelViento.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(55, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "Vel. Viento";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(55, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Temperatura";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(55, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Radiación Solar";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(55, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 13);
            this.label4.TabIndex = 13;
            this.label4.Text = "Humedad Relativa";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Precipitación";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ddlFarm);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(61, 30);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(733, 60);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            // 
            // ddlFarm
            // 
            this.ddlFarm.FormattingEnabled = true;
            this.ddlFarm.Location = new System.Drawing.Point(170, 20);
            this.ddlFarm.Name = "ddlFarm";
            this.ddlFarm.Size = new System.Drawing.Size(345, 21);
            this.ddlFarm.TabIndex = 16;
            this.ddlFarm.SelectedIndexChanged += new System.EventHandler(this.ddlFarm_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(49, 28);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(101, 13);
            this.label6.TabIndex = 15;
            this.label6.Text = "Seleccione Farm";
            // 
            // lblTempBaja
            // 
            this.lblTempBaja.AutoSize = true;
            this.lblTempBaja.Location = new System.Drawing.Point(55, 198);
            this.lblTempBaja.Name = "lblTempBaja";
            this.lblTempBaja.Size = new System.Drawing.Size(91, 13);
            this.lblTempBaja.TabIndex = 20;
            this.lblTempBaja.Text = "Temperatura Baja";
            this.lblTempBaja.Visible = false;
            // 
            // txtIdTemperaturaBaja
            // 
            this.txtIdTemperaturaBaja.Location = new System.Drawing.Point(176, 191);
            this.txtIdTemperaturaBaja.Name = "txtIdTemperaturaBaja";
            this.txtIdTemperaturaBaja.Size = new System.Drawing.Size(100, 20);
            this.txtIdTemperaturaBaja.TabIndex = 21;
            this.txtIdTemperaturaBaja.Visible = false;
            // 
            // lblTempAlta
            // 
            this.lblTempAlta.AutoSize = true;
            this.lblTempAlta.Location = new System.Drawing.Point(55, 230);
            this.lblTempAlta.Name = "lblTempAlta";
            this.lblTempAlta.Size = new System.Drawing.Size(88, 13);
            this.lblTempAlta.TabIndex = 22;
            this.lblTempAlta.Text = "Temperatura Alta";
            this.lblTempAlta.Visible = false;
            // 
            // txtIdTemperaturaAlta
            // 
            this.txtIdTemperaturaAlta.Location = new System.Drawing.Point(176, 223);
            this.txtIdTemperaturaAlta.Name = "txtIdTemperaturaAlta";
            this.txtIdTemperaturaAlta.Size = new System.Drawing.Size(100, 20);
            this.txtIdTemperaturaAlta.TabIndex = 23;
            this.txtIdTemperaturaAlta.Visible = false;
            // 
            // fAsignarSensorToFarm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(825, 438);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "fAsignarSensorToFarm";
            this.Text = "Asignación Sensor";
            this.SizeChanged += new System.EventHandler(this.fAsignarSensorToFarm_SizeChanged);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txtIdTemperatura;
        private System.Windows.Forms.TextBox txtIdHumedadRelativa;
        private System.Windows.Forms.TextBox txtIdPrecipitacion;
        private System.Windows.Forms.TextBox txtIdRadSolar;
        private System.Windows.Forms.TextBox txtIdVelViento;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox ddlFarm;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtIdTemperaturaAlta;
        private System.Windows.Forms.Label lblTempAlta;
        private System.Windows.Forms.TextBox txtIdTemperaturaBaja;
        private System.Windows.Forms.Label lblTempBaja;
    }
}