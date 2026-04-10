namespace Inguz.Win.AgroclimaticoIntegracion
{
    partial class fConfiguracionEMA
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
            this.ddlTipoAPI = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtApiKey = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ddlFarm = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.ddlRegion = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.ddlComuna = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtidEstacion = new System.Windows.Forms.TextBox();
            this.btnGuardarEMA = new System.Windows.Forms.Button();
            this.btnAgregarEMA = new System.Windows.Forms.Button();
            this.gridEMA = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.ddlPeriodicidadNvoRegDatos = new System.Windows.Forms.ComboBox();
            this.ddlAccount = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIDEstacionGeneracionArchivoSalida = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.ddlEstado = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.ddlZones = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPrivateAPIKey = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.colTipoAPI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAPIKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrivateApiKey = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFarm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAccount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRegion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colComuna = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIdSalidaEnArchivo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPeriodicidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridEMA)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(72, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Tipo API";
            // 
            // ddlTipoAPI
            // 
            this.ddlTipoAPI.FormattingEnabled = true;
            this.ddlTipoAPI.Location = new System.Drawing.Point(162, 19);
            this.ddlTipoAPI.Name = "ddlTipoAPI";
            this.ddlTipoAPI.Size = new System.Drawing.Size(121, 21);
            this.ddlTipoAPI.TabIndex = 1;
            this.ddlTipoAPI.SelectedIndexChanged += new System.EventHandler(this.ddlTipoAPI_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(72, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "API Key";
            // 
            // txtApiKey
            // 
            this.txtApiKey.Location = new System.Drawing.Point(162, 52);
            this.txtApiKey.Name = "txtApiKey";
            this.txtApiKey.Size = new System.Drawing.Size(332, 20);
            this.txtApiKey.TabIndex = 2;
            this.txtApiKey.Leave += new System.EventHandler(this.txtApiKey_Leave);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(72, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Account";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(72, 107);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 9;
            this.label5.Text = "Farm";
            // 
            // ddlFarm
            // 
            this.ddlFarm.FormattingEnabled = true;
            this.ddlFarm.Location = new System.Drawing.Point(162, 104);
            this.ddlFarm.Name = "ddlFarm";
            this.ddlFarm.Size = new System.Drawing.Size(210, 21);
            this.ddlFarm.TabIndex = 4;
            this.ddlFarm.SelectedIndexChanged += new System.EventHandler(this.ddlFarm_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(531, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 11;
            this.label6.Text = "Región";
            // 
            // ddlRegion
            // 
            this.ddlRegion.FormattingEnabled = true;
            this.ddlRegion.Location = new System.Drawing.Point(729, 24);
            this.ddlRegion.Name = "ddlRegion";
            this.ddlRegion.Size = new System.Drawing.Size(315, 21);
            this.ddlRegion.TabIndex = 7;
            this.ddlRegion.SelectedIndexChanged += new System.EventHandler(this.ddlRegion_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(531, 52);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Comuna";
            // 
            // ddlComuna
            // 
            this.ddlComuna.FormattingEnabled = true;
            this.ddlComuna.Location = new System.Drawing.Point(729, 49);
            this.ddlComuna.Name = "ddlComuna";
            this.ddlComuna.Size = new System.Drawing.Size(315, 21);
            this.ddlComuna.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(531, 79);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "ID Estación";
            // 
            // txtidEstacion
            // 
            this.txtidEstacion.Location = new System.Drawing.Point(729, 76);
            this.txtidEstacion.Name = "txtidEstacion";
            this.txtidEstacion.Size = new System.Drawing.Size(315, 20);
            this.txtidEstacion.TabIndex = 9;
            this.txtidEstacion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtidEstacion_KeyPress);
            // 
            // btnGuardarEMA
            // 
            this.btnGuardarEMA.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnGuardarEMA.Location = new System.Drawing.Point(488, 189);
            this.btnGuardarEMA.Name = "btnGuardarEMA";
            this.btnGuardarEMA.Size = new System.Drawing.Size(129, 42);
            this.btnGuardarEMA.TabIndex = 13;
            this.btnGuardarEMA.Text = "Guardar";
            this.btnGuardarEMA.UseVisualStyleBackColor = false;
            this.btnGuardarEMA.Click += new System.EventHandler(this.btnGuardarEMA_Click);
            // 
            // btnAgregarEMA
            // 
            this.btnAgregarEMA.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnAgregarEMA.Location = new System.Drawing.Point(26, 18);
            this.btnAgregarEMA.Name = "btnAgregarEMA";
            this.btnAgregarEMA.Size = new System.Drawing.Size(129, 42);
            this.btnAgregarEMA.TabIndex = 18;
            this.btnAgregarEMA.Text = "Agregar EMA";
            this.btnAgregarEMA.UseVisualStyleBackColor = false;
            this.btnAgregarEMA.Click += new System.EventHandler(this.btnAgregarEMA_Click);
            // 
            // gridEMA
            // 
            this.gridEMA.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridEMA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEMA.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTipoAPI,
            this.colAPIKey,
            this.colPrivateApiKey,
            this.colFarm,
            this.colZone,
            this.colAccount,
            this.colRegion,
            this.colComuna,
            this.colIdSalidaEnArchivo,
            this.Column1,
            this.colPeriodicidad,
            this.colEstado});
            this.gridEMA.Location = new System.Drawing.Point(26, 19);
            this.gridEMA.MultiSelect = false;
            this.gridEMA.Name = "gridEMA";
            this.gridEMA.Size = new System.Drawing.Size(1115, 196);
            this.gridEMA.TabIndex = 20;
            this.gridEMA.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridEMA_CellDoubleClick);
            this.gridEMA.SelectionChanged += new System.EventHandler(this.gridEMA_SelectionChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(531, 139);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(194, 13);
            this.label10.TabIndex = 21;
            this.label10.Text = "Periodicidad de nuevo registro de datos";
            // 
            // ddlPeriodicidadNvoRegDatos
            // 
            this.ddlPeriodicidadNvoRegDatos.FormattingEnabled = true;
            this.ddlPeriodicidadNvoRegDatos.Location = new System.Drawing.Point(729, 131);
            this.ddlPeriodicidadNvoRegDatos.Name = "ddlPeriodicidadNvoRegDatos";
            this.ddlPeriodicidadNvoRegDatos.Size = new System.Drawing.Size(121, 21);
            this.ddlPeriodicidadNvoRegDatos.TabIndex = 11;
            // 
            // ddlAccount
            // 
            this.ddlAccount.Enabled = false;
            this.ddlAccount.FormattingEnabled = true;
            this.ddlAccount.Location = new System.Drawing.Point(162, 153);
            this.ddlAccount.Name = "ddlAccount";
            this.ddlAccount.Size = new System.Drawing.Size(210, 21);
            this.ddlAccount.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(531, 111);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 13);
            this.label1.TabIndex = 22;
            this.label1.Text = "ID Estación Generación Archivo Salida";
            // 
            // txtIDEstacionGeneracionArchivoSalida
            // 
            this.txtIDEstacionGeneracionArchivoSalida.Location = new System.Drawing.Point(729, 102);
            this.txtIDEstacionGeneracionArchivoSalida.Name = "txtIDEstacionGeneracionArchivoSalida";
            this.txtIDEstacionGeneracionArchivoSalida.Size = new System.Drawing.Size(315, 20);
            this.txtIDEstacionGeneracionArchivoSalida.TabIndex = 10;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(531, 165);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(40, 13);
            this.label12.TabIndex = 25;
            this.label12.Text = "Estado";
            // 
            // ddlEstado
            // 
            this.ddlEstado.FormattingEnabled = true;
            this.ddlEstado.Location = new System.Drawing.Point(729, 157);
            this.ddlEstado.Name = "ddlEstado";
            this.ddlEstado.Size = new System.Drawing.Size(121, 21);
            this.ddlEstado.TabIndex = 12;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(72, 131);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(37, 13);
            this.label11.TabIndex = 27;
            this.label11.Text = "Zones";
            // 
            // ddlZones
            // 
            this.ddlZones.FormattingEnabled = true;
            this.ddlZones.Location = new System.Drawing.Point(162, 128);
            this.ddlZones.Name = "ddlZones";
            this.ddlZones.Size = new System.Drawing.Size(210, 21);
            this.ddlZones.TabIndex = 5;
            this.ddlZones.SelectedIndexChanged += new System.EventHandler(this.ddlZones_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.AutoSize = true;
            this.groupBox1.Controls.Add(this.txtPrivateAPIKey);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.ddlZones);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.btnGuardarEMA);
            this.groupBox1.Controls.Add(this.ddlTipoAPI);
            this.groupBox1.Controls.Add(this.ddlEstado);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txtApiKey);
            this.groupBox1.Controls.Add(this.txtIDEstacionGeneracionArchivoSalida);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.ddlAccount);
            this.groupBox1.Controls.Add(this.ddlFarm);
            this.groupBox1.Controls.Add(this.ddlPeriodicidadNvoRegDatos);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.ddlRegion);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.ddlComuna);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtidEstacion);
            this.groupBox1.Location = new System.Drawing.Point(15, 74);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1161, 250);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos EMA";
            // 
            // txtPrivateAPIKey
            // 
            this.txtPrivateAPIKey.Location = new System.Drawing.Point(162, 78);
            this.txtPrivateAPIKey.Name = "txtPrivateAPIKey";
            this.txtPrivateAPIKey.Size = new System.Drawing.Size(332, 20);
            this.txtPrivateAPIKey.TabIndex = 3;
            this.txtPrivateAPIKey.Leave += new System.EventHandler(this.txtPrivateAPIKey_Leave);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(72, 85);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(81, 13);
            this.label9.TabIndex = 29;
            this.label9.Text = "Private API Key";
            // 
            // groupBox2
            // 
            this.groupBox2.AutoSize = true;
            this.groupBox2.Controls.Add(this.gridEMA);
            this.groupBox2.Location = new System.Drawing.Point(15, 347);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1161, 234);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Listado de Estaciones";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnAgregarEMA);
            this.groupBox3.Location = new System.Drawing.Point(15, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1161, 66);
            this.groupBox3.TabIndex = 31;
            this.groupBox3.TabStop = false;
            // 
            // colTipoAPI
            // 
            this.colTipoAPI.DataPropertyName = "nombreAPI";
            this.colTipoAPI.HeaderText = "Tipo API";
            this.colTipoAPI.Name = "colTipoAPI";
            // 
            // colAPIKey
            // 
            this.colAPIKey.DataPropertyName = "apiKey";
            this.colAPIKey.HeaderText = "API Key";
            this.colAPIKey.Name = "colAPIKey";
            // 
            // colPrivateApiKey
            // 
            this.colPrivateApiKey.DataPropertyName = "privateApiKey";
            this.colPrivateApiKey.HeaderText = "Private API Key";
            this.colPrivateApiKey.Name = "colPrivateApiKey";
            // 
            // colFarm
            // 
            this.colFarm.DataPropertyName = "farmName";
            this.colFarm.HeaderText = "Farm";
            this.colFarm.Name = "colFarm";
            // 
            // colZone
            // 
            this.colZone.DataPropertyName = "glsZone";
            this.colZone.HeaderText = "Zone";
            this.colZone.Name = "colZone";
            // 
            // colAccount
            // 
            this.colAccount.DataPropertyName = "accountName";
            this.colAccount.HeaderText = "Account";
            this.colAccount.Name = "colAccount";
            // 
            // colRegion
            // 
            this.colRegion.DataPropertyName = "glsRegion";
            this.colRegion.HeaderText = "Región";
            this.colRegion.Name = "colRegion";
            // 
            // colComuna
            // 
            this.colComuna.DataPropertyName = "glsComuna";
            this.colComuna.HeaderText = "Comuna";
            this.colComuna.Name = "colComuna";
            // 
            // colIdSalidaEnArchivo
            // 
            this.colIdSalidaEnArchivo.DataPropertyName = "idEstacion";
            this.colIdSalidaEnArchivo.HeaderText = "Id Estación";
            this.colIdSalidaEnArchivo.Name = "colIdSalidaEnArchivo";
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "idEstacionGeneracionArchivoSalida";
            this.Column1.HeaderText = "ID Estación Generación Archivo Salida";
            this.Column1.Name = "Column1";
            // 
            // colPeriodicidad
            // 
            this.colPeriodicidad.DataPropertyName = "periodicidadNvoRegistroDatos";
            this.colPeriodicidad.HeaderText = "Periodicidad";
            this.colPeriodicidad.Name = "colPeriodicidad";
            // 
            // colEstado
            // 
            this.colEstado.DataPropertyName = "glsEstado";
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            // 
            // fConfiguracionEMA
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1199, 591);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "fConfiguracionEMA";
            this.Text = "Configuración de EMA";
            this.SizeChanged += new System.EventHandler(this.fConfiguracionEMA_SizeChanged);
            ((System.ComponentModel.ISupportInitialize)(this.gridEMA)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddlTipoAPI;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtApiKey;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox ddlFarm;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox ddlRegion;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox ddlComuna;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtidEstacion;
        private System.Windows.Forms.Button btnGuardarEMA;
        private System.Windows.Forms.Button btnAgregarEMA;
        private System.Windows.Forms.DataGridView gridEMA;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox ddlPeriodicidadNvoRegDatos;
        private System.Windows.Forms.ComboBox ddlAccount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIDEstacionGeneracionArchivoSalida;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox ddlEstado;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox ddlZones;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtPrivateAPIKey;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipoAPI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAPIKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrivateApiKey;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFarm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZone;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRegion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colComuna;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIdSalidaEnArchivo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPeriodicidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}