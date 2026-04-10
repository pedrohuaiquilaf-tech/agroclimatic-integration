namespace Inguz.Win.AgroclimaticoIntegracion
{
    partial class fParametrosGenerales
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
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtRutaCarpeta15min = new System.Windows.Forms.TextBox();
            this.txtRutaCarpeta30min = new System.Windows.Forms.TextBox();
            this.txtRutaCarpetaHorario = new System.Windows.Forms.TextBox();
            this.txtRutaCarpetaLogs = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtHoraLecturaDiaAnt = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ruta de Carpeta para 15 minutos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(43, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ruta de Carpeta para 30 minutos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(43, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Ruta de Carpeta para Horarios";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(43, 181);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 13);
            this.label4.TabIndex = 5;
            this.label4.Text = "Ruta de Carpeta de Logs";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "Hora lectura día anterior";
            // 
            // txtRutaCarpeta15min
            // 
            this.txtRutaCarpeta15min.Location = new System.Drawing.Point(227, 48);
            this.txtRutaCarpeta15min.Name = "txtRutaCarpeta15min";
            this.txtRutaCarpeta15min.Size = new System.Drawing.Size(548, 20);
            this.txtRutaCarpeta15min.TabIndex = 7;
            // 
            // txtRutaCarpeta30min
            // 
            this.txtRutaCarpeta30min.Location = new System.Drawing.Point(227, 90);
            this.txtRutaCarpeta30min.Name = "txtRutaCarpeta30min";
            this.txtRutaCarpeta30min.Size = new System.Drawing.Size(548, 20);
            this.txtRutaCarpeta30min.TabIndex = 8;
            // 
            // txtRutaCarpetaHorario
            // 
            this.txtRutaCarpetaHorario.Location = new System.Drawing.Point(227, 131);
            this.txtRutaCarpetaHorario.Name = "txtRutaCarpetaHorario";
            this.txtRutaCarpetaHorario.Size = new System.Drawing.Size(548, 20);
            this.txtRutaCarpetaHorario.TabIndex = 9;
            // 
            // txtRutaCarpetaLogs
            // 
            this.txtRutaCarpetaLogs.Location = new System.Drawing.Point(227, 174);
            this.txtRutaCarpetaLogs.Name = "txtRutaCarpetaLogs";
            this.txtRutaCarpetaLogs.Size = new System.Drawing.Size(548, 20);
            this.txtRutaCarpetaLogs.TabIndex = 10;
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnGuardar.Location = new System.Drawing.Point(340, 255);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(129, 42);
            this.btnGuardar.TabIndex = 18;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtHoraLecturaDiaAnt
            // 
            this.txtHoraLecturaDiaAnt.Location = new System.Drawing.Point(227, 212);
            this.txtHoraLecturaDiaAnt.Name = "txtHoraLecturaDiaAnt";
            this.txtHoraLecturaDiaAnt.Size = new System.Drawing.Size(129, 20);
            this.txtHoraLecturaDiaAnt.TabIndex = 19;
            // 
            // fParametrosGenerales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 309);
            this.Controls.Add(this.txtHoraLecturaDiaAnt);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtRutaCarpetaLogs);
            this.Controls.Add(this.txtRutaCarpetaHorario);
            this.Controls.Add(this.txtRutaCarpeta30min);
            this.Controls.Add(this.txtRutaCarpeta15min);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "fParametrosGenerales";
            this.Text = "Parámetros Generales";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtRutaCarpeta15min;
        private System.Windows.Forms.TextBox txtRutaCarpeta30min;
        private System.Windows.Forms.TextBox txtRutaCarpetaHorario;
        private System.Windows.Forms.TextBox txtRutaCarpetaLogs;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.DateTimePicker txtHoraLecturaDiaAnt;
    }
}