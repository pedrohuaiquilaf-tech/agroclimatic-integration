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
    public partial class fAsignarSensorToFarm : Form
    {
        public fAsignarSensorToFarm()
        {
            InitializeComponent();
            try
            {
                List<BL.AgroclimaticoIntegracion.EMA> lEMA = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, String.Empty);
                foreach (BL.AgroclimaticoIntegracion.EMA f in lEMA)
                {
                    if (f.idAPI == "WISECONN")
                    {
                        ddlFarm.Items.Add(new UI.ComboboxItem() { Text = f.idAPI + "/" + f.farmName, Value = f.farm });
                    }
                    else if (f.idAPI == "WEATHERLINK")
                    {
                        ddlFarm.Items.Add(new UI.ComboboxItem() { Text = f.idAPI + "/" + f.glsZone, Value = f.idZone });
                    }
                }
                ddlFarm.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
                ddlFarm.Text = "Seleccione";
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
                BL.AgroclimaticoIntegracion.FarmSensor farmSensor = new BL.AgroclimaticoIntegracion.FarmSensor();
                UI.ComboboxItem farm = (UI.ComboboxItem)ddlFarm.SelectedItem;

                farmSensor.idAPI = (farm.Text.Split('/'))[0];
                farmSensor.farm = int.Parse(farm.Value.ToString());
                farmSensor.idVelViento = txtIdVelViento.Text;
                farmSensor.idRadSolar = txtIdRadSolar.Text;
                farmSensor.idPrecipitacion = txtIdPrecipitacion.Text;
                farmSensor.idHumedadRelativa = txtIdHumedadRelativa.Text;
                farmSensor.idTemperatura = txtIdTemperatura.Text;
                farmSensor.idTemperaturaBaja = txtIdTemperaturaBaja.Text;
                farmSensor.idTemperaturaAlta = txtIdTemperaturaAlta.Text;

                farmSensor.txGuardar();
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

        private void ddlFarm_SelectedIndexChanged(object sender, EventArgs e)
        {

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                UI.ComboboxItem farm = (UI.ComboboxItem)ddlFarm.SelectedItem;
                if (int.Parse(farm.Value.ToString()) > 0)
                {
                    if ((farm.Text.Split('/'))[0] == "WEATHERLINK")
                    {
                        lblTempBaja.Visible = true;
                        txtIdTemperaturaBaja.Visible = true;
                        lblTempAlta.Visible = true;
                        txtIdTemperaturaAlta.Visible = true;
                    }
                    else
                    {
                        lblTempBaja.Visible = false;
                        txtIdTemperaturaBaja.Visible = false;
                        lblTempAlta.Visible = false;
                        txtIdTemperaturaAlta.Visible = false;
                    }
                    List<Inguz.BL.AgroclimaticoIntegracion.FarmSensor> lSensor = Inguz.BL.AgroclimaticoIntegracion.FarmSensor.txTraer((farm.Text.Split('/'))[0], int.Parse(farm.Value.ToString()));
                    if (lSensor.Count > 0)
                    {
                        txtIdVelViento.Text = lSensor[0].idVelViento;
                        txtIdRadSolar.Text = lSensor[0].idRadSolar;
                        txtIdPrecipitacion.Text = lSensor[0].idPrecipitacion;
                        txtIdHumedadRelativa.Text = lSensor[0].idHumedadRelativa;
                        txtIdTemperatura.Text = lSensor[0].idTemperatura;
                        txtIdTemperaturaBaja.Text = lSensor[0].idTemperaturaBaja;
                        txtIdTemperaturaAlta.Text = lSensor[0].idTemperaturaAlta;
                    }
                    else
                    {
                        txtIdVelViento.Text = String.Empty;
                        txtIdRadSolar.Text = String.Empty;
                        txtIdPrecipitacion.Text = String.Empty;
                        txtIdHumedadRelativa.Text = String.Empty;
                        txtIdTemperatura.Text = String.Empty;
                        txtIdTemperaturaBaja.Text = String.Empty;
                        txtIdTemperaturaAlta.Text = String.Empty;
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

        private void fAsignarSensorToFarm_SizeChanged(object sender, EventArgs e)
        {
            int centerForm = 0;
            int centerGroup = 0;

            centerForm = this.Width / 2;
            centerGroup = groupBox1.Width / 2;
            groupBox1.Left = centerForm - centerGroup;
            groupBox2.Left = centerForm - centerGroup;
        }
    }
}
