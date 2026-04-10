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
    public partial class fParametrosAPI : Form
    {
        public fParametrosAPI()
        {
            InitializeComponent();
            try
            {
                List<BL.AgroclimaticoIntegracion.ParAPI> data = BL.AgroclimaticoIntegracion.ParAPI.txTraer(string.Empty);
                if (data.Count > 0)
                {
                    foreach (BL.AgroclimaticoIntegracion.ParAPI o in data)
                    {
                        if (o.idAPI == "WISECONN")
                        {
                            txtNombreAPIWC.Text = o.nombreAPI;
                            txtIPoURLWiseConn.Text = o.IPoURL;
                        }
                        else if (o.idAPI == "CLEVERFARM")
                        {
                            txtNombreAPICF.Text = o.nombreAPI;
                            txtIPoURLCleverFarm.Text = o.IPoURL;
                        }
                        else if (o.idAPI == "FIELDCLIMATE")
                        {
                            txtNombreAPIFieldClimate.Text = o.nombreAPI;
                            txtIPoURLAPIFieldClimate.Text = o.IPoURL;
                        }
                        else if (o.idAPI == "WEATHERLINK")
                        {
                            txtNombreAPIWeatherLink.Text = o.nombreAPI;
                            txtIPoURLAPIWeatherLink.Text = o.IPoURL;
                        }
                    }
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

        private void btnGuardarAPI_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                BL.AgroclimaticoIntegracion.ParAPI pAPI = new BL.AgroclimaticoIntegracion.ParAPI();
                List<BL.AgroclimaticoIntegracion.ParAPI> lPAPI = new List<BL.AgroclimaticoIntegracion.ParAPI>();

                pAPI.idAPI = "WISECONN";
                pAPI.nombreAPI = txtNombreAPIWC.Text;
                pAPI.IPoURL = txtIPoURLWiseConn.Text;
                lPAPI.Add(pAPI);

                pAPI = new BL.AgroclimaticoIntegracion.ParAPI();
                pAPI.idAPI = "CLEVERFARM";
                pAPI.nombreAPI = txtNombreAPICF.Text;
                pAPI.IPoURL = txtIPoURLCleverFarm.Text;
                lPAPI.Add(pAPI);

                pAPI = new BL.AgroclimaticoIntegracion.ParAPI();
                pAPI.idAPI = "FIELDCLIMATE";
                pAPI.nombreAPI = txtNombreAPIFieldClimate.Text;
                pAPI.IPoURL = txtIPoURLAPIFieldClimate.Text;
                lPAPI.Add(pAPI);

                pAPI = new BL.AgroclimaticoIntegracion.ParAPI();
                pAPI.idAPI = "WEATHERLINK";
                pAPI.nombreAPI = txtNombreAPIWeatherLink.Text;
                pAPI.IPoURL = txtIPoURLAPIWeatherLink.Text;
                lPAPI.Add(pAPI);

                BL.AgroclimaticoIntegracion.ParAPI.txGuardar(lPAPI);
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

        private void fParametrosAPI_SizeChanged(object sender, EventArgs e)
        {
            int centerForm = 0;
            int centerGroup = 0;

            centerForm = this.Width / 2;
            centerGroup = groupBox1.Width / 2;
            groupBox1.Left = centerForm - centerGroup;
            groupBox2.Left = centerForm - centerGroup;
            groupBox3.Left = centerForm - centerGroup;
        }
    }
}
