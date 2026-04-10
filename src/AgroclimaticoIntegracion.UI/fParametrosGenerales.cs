using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.IO;
namespace Inguz.Win.AgroclimaticoIntegracion
{
    public partial class fParametrosGenerales : Form
    {
        public fParametrosGenerales()
        {
            InitializeComponent();
            try
            {
                BL.AgroclimaticoIntegracion.ParGeneral data = BL.AgroclimaticoIntegracion.ParGeneral.txTraer();

                txtRutaCarpeta15min.Text = data.rutaCarpeta15minutos;
                txtRutaCarpeta30min.Text = data.rutaCarpeta30minutos;
                txtRutaCarpetaHorario.Text = data.rutaCarpetaHorarios;
                txtRutaCarpetaLogs.Text = data.rutaCarpetaLogs;
                txtHoraLecturaDiaAnt.Value= data.horaLecturaDiaAnterior;
                txtHoraLecturaDiaAnt.Format = DateTimePickerFormat.Time;
                txtHoraLecturaDiaAnt.ShowUpDown = true;
            }
            catch (Inguz.Net.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Mensaje");
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Error interno");
                BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", this.Name);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                BL.AgroclimaticoIntegracion.ParGeneral pG = new BL.AgroclimaticoIntegracion.ParGeneral();
                pG.rutaCarpeta15minutos = txtRutaCarpeta15min.Text;
                pG.rutaCarpeta30minutos = txtRutaCarpeta30min.Text;
                pG.rutaCarpetaHorarios = txtRutaCarpetaHorario.Text;
                pG.rutaCarpetaLogs = txtRutaCarpetaLogs.Text;
                pG.horaLecturaDiaAnterior = txtHoraLecturaDiaAnt.Value;

                pG.txGuardar();
                System.Windows.Forms.MessageBox.Show("Operación Exitosa", "Mensaje");
            }
            catch (Inguz.Net.Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Mensaje");
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message, "Error interno");
                BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", this.Name);
            }
        }
    }
}
