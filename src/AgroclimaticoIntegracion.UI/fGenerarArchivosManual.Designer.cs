namespace Inguz.Win.AgroclimaticoIntegracion
{
    partial class fGenerarArchivosManual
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
            this.grBxGeneral = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lstArchivosGenerados = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstEMAProcesar = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lstEMA = new System.Windows.Forms.ListBox();
            this.btnGenerarArchivoHora = new System.Windows.Forms.Button();
            this.btnDesagregar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnTodas = new System.Windows.Forms.Button();
            this.txtFecHoraFin = new System.Windows.Forms.DateTimePicker();
            this.txtFecHoraInicio = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.grBxGeneral.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // grBxGeneral
            // 
            this.grBxGeneral.Controls.Add(this.groupBox3);
            this.grBxGeneral.Controls.Add(this.groupBox2);
            this.grBxGeneral.Controls.Add(this.groupBox1);
            this.grBxGeneral.Controls.Add(this.btnGenerarArchivoHora);
            this.grBxGeneral.Controls.Add(this.btnDesagregar);
            this.grBxGeneral.Controls.Add(this.btnAgregar);
            this.grBxGeneral.Controls.Add(this.btnTodas);
            this.grBxGeneral.Controls.Add(this.txtFecHoraFin);
            this.grBxGeneral.Controls.Add(this.txtFecHoraInicio);
            this.grBxGeneral.Controls.Add(this.label2);
            this.grBxGeneral.Controls.Add(this.label1);
            this.grBxGeneral.Location = new System.Drawing.Point(25, 12);
            this.grBxGeneral.Name = "grBxGeneral";
            this.grBxGeneral.Size = new System.Drawing.Size(816, 644);
            this.grBxGeneral.TabIndex = 25;
            this.grBxGeneral.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lstArchivosGenerados);
            this.groupBox3.Location = new System.Drawing.Point(31, 403);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(755, 227);
            this.groupBox3.TabIndex = 35;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Listado de Archivos Generados";
            // 
            // lstArchivosGenerados
            // 
            this.lstArchivosGenerados.FormattingEnabled = true;
            this.lstArchivosGenerados.Location = new System.Drawing.Point(23, 32);
            this.lstArchivosGenerados.Name = "lstArchivosGenerados";
            this.lstArchivosGenerados.Size = new System.Drawing.Size(707, 186);
            this.lstArchivosGenerados.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstEMAProcesar);
            this.groupBox2.Location = new System.Drawing.Point(492, 123);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(294, 211);
            this.groupBox2.TabIndex = 34;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Listado EMA para Procesar";
            // 
            // lstEMAProcesar
            // 
            this.lstEMAProcesar.FormattingEnabled = true;
            this.lstEMAProcesar.Location = new System.Drawing.Point(30, 19);
            this.lstEMAProcesar.Name = "lstEMAProcesar";
            this.lstEMAProcesar.Size = new System.Drawing.Size(239, 173);
            this.lstEMAProcesar.TabIndex = 7;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lstEMA);
            this.groupBox1.Location = new System.Drawing.Point(31, 123);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(294, 211);
            this.groupBox1.TabIndex = 33;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Listado EMA";
            // 
            // lstEMA
            // 
            this.lstEMA.FormattingEnabled = true;
            this.lstEMA.Location = new System.Drawing.Point(23, 19);
            this.lstEMA.Name = "lstEMA";
            this.lstEMA.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstEMA.Size = new System.Drawing.Size(239, 173);
            this.lstEMA.TabIndex = 7;
            // 
            // btnGenerarArchivoHora
            // 
            this.btnGenerarArchivoHora.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.btnGenerarArchivoHora.Location = new System.Drawing.Point(308, 351);
            this.btnGenerarArchivoHora.Name = "btnGenerarArchivoHora";
            this.btnGenerarArchivoHora.Size = new System.Drawing.Size(199, 42);
            this.btnGenerarArchivoHora.TabIndex = 32;
            this.btnGenerarArchivoHora.Text = "Generar Archivos";
            this.btnGenerarArchivoHora.UseVisualStyleBackColor = false;
            this.btnGenerarArchivoHora.Click += new System.EventHandler(this.btnGenerarArchivoHora_Click);
            // 
            // btnDesagregar
            // 
            this.btnDesagregar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDesagregar.Location = new System.Drawing.Point(331, 258);
            this.btnDesagregar.Name = "btnDesagregar";
            this.btnDesagregar.Size = new System.Drawing.Size(129, 42);
            this.btnDesagregar.TabIndex = 31;
            this.btnDesagregar.Text = "<<";
            this.btnDesagregar.UseVisualStyleBackColor = false;
            this.btnDesagregar.Click += new System.EventHandler(this.btnDesagregar_Click);
            // 
            // btnAgregar
            // 
            this.btnAgregar.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnAgregar.Location = new System.Drawing.Point(331, 210);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(129, 42);
            this.btnAgregar.TabIndex = 30;
            this.btnAgregar.Text = ">>";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnTodas
            // 
            this.btnTodas.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnTodas.Location = new System.Drawing.Point(331, 162);
            this.btnTodas.Name = "btnTodas";
            this.btnTodas.Size = new System.Drawing.Size(129, 42);
            this.btnTodas.TabIndex = 29;
            this.btnTodas.Text = "Todas";
            this.btnTodas.UseVisualStyleBackColor = false;
            this.btnTodas.Click += new System.EventHandler(this.btnTodas_Click);
            // 
            // txtFecHoraFin
            // 
            this.txtFecHoraFin.Location = new System.Drawing.Point(148, 46);
            this.txtFecHoraFin.Name = "txtFecHoraFin";
            this.txtFecHoraFin.Size = new System.Drawing.Size(152, 20);
            this.txtFecHoraFin.TabIndex = 28;
            // 
            // txtFecHoraInicio
            // 
            this.txtFecHoraInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtFecHoraInicio.Location = new System.Drawing.Point(148, 14);
            this.txtFecHoraInicio.Name = "txtFecHoraInicio";
            this.txtFecHoraInicio.Size = new System.Drawing.Size(152, 20);
            this.txtFecHoraInicio.TabIndex = 27;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 52);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 26;
            this.label2.Text = "Fecha Término";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(45, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 13);
            this.label1.TabIndex = 25;
            this.label1.Text = "Fecha Inicio";
            // 
            // fGenerarArchivosManual
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 668);
            this.Controls.Add(this.grBxGeneral);
            this.Name = "fGenerarArchivosManual";
            this.Text = "Consulta de Datos";
            this.SizeChanged += new System.EventHandler(this.fConsultaArchivosGenerados_SizeChanged);
            this.grBxGeneral.ResumeLayout(false);
            this.grBxGeneral.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grBxGeneral;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox lstArchivosGenerados;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lstEMAProcesar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox lstEMA;
        private System.Windows.Forms.Button btnGenerarArchivoHora;
        private System.Windows.Forms.Button btnDesagregar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnTodas;
        private System.Windows.Forms.DateTimePicker txtFecHoraFin;
        private System.Windows.Forms.DateTimePicker txtFecHoraInicio;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}