using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inguz.Win.AgroclimaticoIntegracion
{
    public partial class mdiPrincipal : Form
    {
        private int childFormNumber = 0;

        public mdiPrincipal()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Ventana " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void eMASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fConfiguracionEMA f = new fConfiguracionEMA();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fConfiguracionEMA")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fConfiguracionEMA f = new fConfiguracionEMA();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
            
        }

        private void consultasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fGenerarArchivosManual f = new fGenerarArchivosManual();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fConsultaArchivosGenerados")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fGenerarArchivosManual f = new fGenerarArchivosManual();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
        }

        private void aPISToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fParametrosAPI f = new fParametrosAPI();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fParametrosAPI")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fParametrosAPI f = new fParametrosAPI();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
            
        }

        private void generalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fParametrosGenerales f = new fParametrosGenerales();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fParametrosGenerales")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fParametrosGenerales f = new fParametrosGenerales();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
            
        }

        private void servicioWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fConsultarServicio f = new fConsultarServicio();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fConsultarServicio")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fConsultarServicio f = new fConsultarServicio();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
        }

        private void asignarSensorAFarmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fAsignarSensorToFarm f = new fAsignarSensorToFarm();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fAsignarSensorToFarm")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fAsignarSensorToFarm f = new fAsignarSensorToFarm();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
        }

        private void relaciónFarmSensorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool fYaAbierto = false;
            if (this.MdiChildren.Count() == 0)
            {
                fAsignarSensorToFarm f = new fAsignarSensorToFarm();
                f.MdiParent = this;
                f.StartPosition = FormStartPosition.CenterScreen;
                f.Show();
            }
            else
            {
                foreach (Form form in this.MdiChildren)
                {
                    if (form.Name == "fAsignarSensorToFarm")
                    {
                        form.Focus();
                        fYaAbierto = true;
                    }
                    else
                    {
                        form.Close();
                    }
                }
                if (!fYaAbierto)
                {
                    fAsignarSensorToFarm f = new fAsignarSensorToFarm();
                    f.MdiParent = this;
                    f.StartPosition = FormStartPosition.CenterScreen;
                    f.Show();
                }
            }
        }
    }
}
