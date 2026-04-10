using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.ServiceProcess;
namespace Inguz.Win.AgroclimaticoIntegracion
{
    public partial class fConsultarServicio : Form
    {
        string nombreServicio;
        string nombreServer;
        ServiceController sc;
        public fConsultarServicio()
        {
            InitializeComponent();
            nombreServicio = System.Configuration.ConfigurationManager.AppSettings.Get("ServicioWin.Nombre");
            nombreServer = System.Configuration.ConfigurationManager.AppSettings.Get("ServicioWin.Hostname");
            sc = new ServiceController(nombreServicio, nombreServer);
        }

        private void fConsultarServicio_Load(object sender, EventArgs e)
        {
            try
            {
                
                lblNombreServicio.Text = sc.DisplayName;
                setTextLblSwin();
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

        private void btnIniciarSwin_Click(object sender, EventArgs e)
        {
            try
            {
                if ((sc.Status.Equals(ServiceControllerStatus.Stopped)) || (sc.Status.Equals(ServiceControllerStatus.StopPending)))
                {
                    sc.Start();
                    setTextLblSwin();
                }
                else
                {
                    throw new Inguz.Net.Exception(1, "El servicio ya se encuentra iniciado");
                }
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

        private void btnDetenerSwin_Click(object sender, EventArgs e)
        {
            try
            {
                if ((sc.Status.Equals(ServiceControllerStatus.Stopped)) || (sc.Status.Equals(ServiceControllerStatus.StopPending)))
                {
                    throw new Inguz.Net.Exception(1, "El servicio ya se encuentra detenido");
                }
                else
                {
                    sc.Stop();
                    setTextLblSwin();
                }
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
        private void setTextLblSwin()
        {
            sc = new ServiceController(nombreServicio, nombreServer);
            if ((sc.Status.Equals(ServiceControllerStatus.Stopped)) || (sc.Status.Equals(ServiceControllerStatus.StopPending)))
            {
                lblEstadoServicio.Text = "Detenido";
            }
            else
            {
                lblEstadoServicio.Text = "En Ejecución";
            }
        }
    }
}
