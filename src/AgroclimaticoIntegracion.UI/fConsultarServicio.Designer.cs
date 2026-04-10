namespace Inguz.Win.AgroclimaticoIntegracion
{
    partial class fConsultarServicio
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblNombreServicio = new System.Windows.Forms.Label();
            this.lblEstadoServicio = new System.Windows.Forms.Label();
            this.btnIniciarSwin = new System.Windows.Forms.Button();
            this.btnDetenerSwin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(70, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nombre Servicio:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 75);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Estado Servicio:";
            // 
            // lblNombreServicio
            // 
            this.lblNombreServicio.AutoSize = true;
            this.lblNombreServicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreServicio.Location = new System.Drawing.Point(179, 45);
            this.lblNombreServicio.Name = "lblNombreServicio";
            this.lblNombreServicio.Size = new System.Drawing.Size(109, 13);
            this.lblNombreServicio.TabIndex = 6;
            this.lblNombreServicio.Text = "lblNombreServicio";
            // 
            // lblEstadoServicio
            // 
            this.lblEstadoServicio.AutoSize = true;
            this.lblEstadoServicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadoServicio.Location = new System.Drawing.Point(179, 75);
            this.lblEstadoServicio.Name = "lblEstadoServicio";
            this.lblEstadoServicio.Size = new System.Drawing.Size(105, 13);
            this.lblEstadoServicio.TabIndex = 7;
            this.lblEstadoServicio.Text = "lblEstadoServicio";
            // 
            // btnIniciarSwin
            // 
            this.btnIniciarSwin.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnIniciarSwin.Location = new System.Drawing.Point(403, 16);
            this.btnIniciarSwin.Name = "btnIniciarSwin";
            this.btnIniciarSwin.Size = new System.Drawing.Size(129, 42);
            this.btnIniciarSwin.TabIndex = 11;
            this.btnIniciarSwin.Text = "Iniciar";
            this.btnIniciarSwin.UseVisualStyleBackColor = false;
            this.btnIniciarSwin.Click += new System.EventHandler(this.btnIniciarSwin_Click);
            // 
            // btnDetenerSwin
            // 
            this.btnDetenerSwin.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDetenerSwin.Location = new System.Drawing.Point(403, 75);
            this.btnDetenerSwin.Name = "btnDetenerSwin";
            this.btnDetenerSwin.Size = new System.Drawing.Size(129, 42);
            this.btnDetenerSwin.TabIndex = 12;
            this.btnDetenerSwin.Text = "Detener";
            this.btnDetenerSwin.UseVisualStyleBackColor = false;
            this.btnDetenerSwin.Click += new System.EventHandler(this.btnDetenerSwin_Click);
            // 
            // fConsultarServicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 134);
            this.Controls.Add(this.btnDetenerSwin);
            this.Controls.Add(this.btnIniciarSwin);
            this.Controls.Add(this.lblEstadoServicio);
            this.Controls.Add(this.lblNombreServicio);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Name = "fConsultarServicio";
            this.Text = "Consultar Servicio";
            this.Load += new System.EventHandler(this.fConsultarServicio_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNombreServicio;
        private System.Windows.Forms.Label lblEstadoServicio;
        private System.Windows.Forms.Button btnIniciarSwin;
        private System.Windows.Forms.Button btnDetenerSwin;
    }
}