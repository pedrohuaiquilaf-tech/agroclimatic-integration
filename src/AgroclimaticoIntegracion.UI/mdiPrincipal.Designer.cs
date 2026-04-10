namespace Inguz.Win.AgroclimaticoIntegracion
{
    partial class mdiPrincipal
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.configuraciónToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generalesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aPISToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.eMASToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.relaciónFarmSensorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.servicioWindowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acercaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.configuraciónToolStripMenuItem,
            this.consultasToolStripMenuItem,
            this.servicioWindowToolStripMenuItem,
            this.acercaDeToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(632, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // configuraciónToolStripMenuItem
            // 
            this.configuraciónToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.generalesToolStripMenuItem,
            this.aPISToolStripMenuItem,
            this.eMASToolStripMenuItem,
            this.relaciónFarmSensorToolStripMenuItem});
            this.configuraciónToolStripMenuItem.Name = "configuraciónToolStripMenuItem";
            this.configuraciónToolStripMenuItem.Size = new System.Drawing.Size(95, 20);
            this.configuraciónToolStripMenuItem.Text = "Configuración";
            // 
            // generalesToolStripMenuItem
            // 
            this.generalesToolStripMenuItem.Name = "generalesToolStripMenuItem";
            this.generalesToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.generalesToolStripMenuItem.Text = "Generales";
            this.generalesToolStripMenuItem.Click += new System.EventHandler(this.generalesToolStripMenuItem_Click);
            // 
            // aPISToolStripMenuItem
            // 
            this.aPISToolStripMenuItem.Name = "aPISToolStripMenuItem";
            this.aPISToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.aPISToolStripMenuItem.Text = "APIS";
            this.aPISToolStripMenuItem.Click += new System.EventHandler(this.aPISToolStripMenuItem_Click);
            // 
            // eMASToolStripMenuItem
            // 
            this.eMASToolStripMenuItem.Name = "eMASToolStripMenuItem";
            this.eMASToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.eMASToolStripMenuItem.Text = "EMAS";
            this.eMASToolStripMenuItem.Click += new System.EventHandler(this.eMASToolStripMenuItem_Click);
            // 
            // relaciónFarmSensorToolStripMenuItem
            // 
            this.relaciónFarmSensorToolStripMenuItem.Name = "relaciónFarmSensorToolStripMenuItem";
            this.relaciónFarmSensorToolStripMenuItem.Size = new System.Drawing.Size(187, 22);
            this.relaciónFarmSensorToolStripMenuItem.Text = "Relación Farm Sensor";
            this.relaciónFarmSensorToolStripMenuItem.Click += new System.EventHandler(this.relaciónFarmSensorToolStripMenuItem_Click);
            // 
            // consultasToolStripMenuItem
            // 
            this.consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            this.consultasToolStripMenuItem.Size = new System.Drawing.Size(71, 20);
            this.consultasToolStripMenuItem.Text = "Consultas";
            this.consultasToolStripMenuItem.Click += new System.EventHandler(this.consultasToolStripMenuItem_Click);
            // 
            // servicioWindowToolStripMenuItem
            // 
            this.servicioWindowToolStripMenuItem.Checked = true;
            this.servicioWindowToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.servicioWindowToolStripMenuItem.Name = "servicioWindowToolStripMenuItem";
            this.servicioWindowToolStripMenuItem.Size = new System.Drawing.Size(107, 20);
            this.servicioWindowToolStripMenuItem.Text = "Servicio Window";
            this.servicioWindowToolStripMenuItem.Click += new System.EventHandler(this.servicioWindowToolStripMenuItem_Click);
            // 
            // acercaDeToolStripMenuItem
            // 
            this.acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            this.acercaDeToolStripMenuItem.Size = new System.Drawing.Size(80, 20);
            this.acercaDeToolStripMenuItem.Text = "Acerca de...";
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 431);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(632, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(42, 17);
            this.toolStripStatusLabel.Text = "Estado";
            // 
            // mdiPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 453);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "mdiPrincipal";
            this.Text = "Interfaz de Integración con Sistemas WiseConn, CleverFarm, FieldClimate y Weather" +
    "Link";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem configuraciónToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generalesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aPISToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem eMASToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acercaDeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem servicioWindowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem relaciónFarmSensorToolStripMenuItem;
    }
}



