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
    public partial class fGenerarArchivosManual : Form
    {
        /*
         * el objetivo de esta funcionalidad es poder generar un archivo de salida con los datos consultados manualmente. Por ejemplo si un dia en especifico en el horario consultado,  no hubo servicio disponible o los datos de alguna ema no estuvo disponible.
           Se genera el archivo horario de las ema que se han seleccionado y se procesan, haciendo la consulta a los servicios por rango de fecha.
         */
        public fGenerarArchivosManual()
        {
            InitializeComponent();
            try
            {
                List<BL.AgroclimaticoIntegracion.EMA> lEMA = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty,"WISECONN");
                foreach (BL.AgroclimaticoIntegracion.EMA e in lEMA)
                {
                    if (e.estado == 1)
                    {
                        lstEMA.Items.Add(new UI.ListItem() { Text = e.idAPI + ": " + e.idEstacion + " - " + e.farmName, Value = e.idEstacion });
                    }
                }
                lEMA = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "FIELDCLIMATE");
                foreach (BL.AgroclimaticoIntegracion.EMA e in lEMA)
                {
                    if (e.estado == 1)
                    {
                        lstEMA.Items.Add(new UI.ListItem() { Text = e.idAPI + ": " + e.glsZone, Value = e.idEstacion });
                    }
                }
                lEMA = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "WEATHERLINK");
                foreach (BL.AgroclimaticoIntegracion.EMA e in lEMA)
                {
                    if (e.estado == 1)
                    {
                        lstEMA.Items.Add(new UI.ListItem() { Text = e.idAPI + ": " + e.glsZone, Value = e.idEstacion });
                    }
                }
                txtFecHoraInicio.Format = DateTimePickerFormat.Custom;
                txtFecHoraInicio.CustomFormat = "dd/MM/yyyy HH:mm:ss";
                txtFecHoraInicio.Value = DateTime.Now.Date;

                txtFecHoraFin.Format = DateTimePickerFormat.Custom;
                txtFecHoraFin.CustomFormat = "dd/MM/yyyy HH:mm:ss";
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

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                List<UI.ListItem> lItmSel = new List<UI.ListItem>();
                foreach (object itmSel in lstEMA.SelectedItems)
                {
                    //UI.ListItem itm = (UI.ListItem)lstEMA.SelectedItem;
                    UI.ListItem itm = (UI.ListItem)itmSel;
                    if (itm == null) throw new Inguz.Net.Exception(1, "EMA no seleccionada");
                    lstEMAProcesar.Items.Add(new UI.ListItem() { Text = itm.Text, Value = itm.Value });
                    lItmSel.Add(itm);
                }
                for (int i = 0; i < lItmSel.Count; i++)
                {
                    lstEMA.Items.Remove(lItmSel[i]);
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

        private void btnDesagregar_Click(object sender, EventArgs e)
        {
            try
            {
                UI.ListItem itm = (UI.ListItem)lstEMAProcesar.SelectedItem;
                if (itm == null) throw new Inguz.Net.Exception(1, "EMA no seleccionada");
                lstEMA.Items.Add(new UI.ListItem() { Text = itm.Text, Value = itm.Value });
                lstEMAProcesar.Items.Remove(itm);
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

        private void btnTodas_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (UI.ListItem itm in lstEMA.Items)
                {
                    lstEMAProcesar.Items.Add(new UI.ListItem() { Text = itm.Text, Value = itm.Value });
                }

                lstEMA.Items.Clear();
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

        private void fConsultaArchivosGenerados_SizeChanged(object sender, EventArgs e)
        {
            int centerForm = 0;
            int centerGroup = 0;

            centerForm = this.Width / 2;
            centerGroup = grBxGeneral.Width / 2;
            grBxGeneral.Left = centerForm - centerGroup;
        }

        private async void btnGenerarArchivoHora_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                lstArchivosGenerados.Items.Clear();
                List<string> lfilesGenerados = new List<string>();
                List<int> lFarm = new List<int>();
                List<string> lIdEstacion = new List<string>();
                List<string> lIdEstacionWeath = new List<string>();

                foreach (UI.ListItem itm in lstEMAProcesar.Items)
                {
                    if (itm.Text.Contains("WISECONN"))
                    {
                        lFarm.Add(int.Parse(itm.Value.ToString()));
                    }
                    if (itm.Text.Contains("FIELDCLIMATE"))
                    {
                        lIdEstacion.Add(itm.Value.ToString());
                    }
                    if (itm.Text.Contains("WEATHERLINK"))
                    {
                        lIdEstacionWeath.Add(itm.Value.ToString());
                    }
                }
                BL.AgroclimaticoIntegracion.Measure.General.cargarDatos(lFarm, txtFecHoraInicio.Value, txtFecHoraFin.Value, ref lfilesGenerados);
                for (int i = 0; i < lfilesGenerados.Count; i++)
                {
                    lstArchivosGenerados.Items.Add(new UI.ListItem() { Text = lfilesGenerados[i], Value = lfilesGenerados[i] });
                }
                List<string> filesGeneradosFC = await BL.AgroclimaticoIntegracion.FieldClimate.txCrearArchivoPorRangoFecha(lIdEstacion, txtFecHoraInicio.Value, txtFecHoraFin.Value);
                for (int i = 0; i < filesGeneradosFC.Count; i++)
                {
                    lstArchivosGenerados.Items.Add(new UI.ListItem() { Text = filesGeneradosFC[i], Value = filesGeneradosFC[i] });
                }
                List<string> filesGeneradosWL = BL.AgroclimaticoIntegracion.WeatherLink.txCrearArchivoPorRangoFecha(lIdEstacionWeath, txtFecHoraInicio.Value, txtFecHoraFin.Value);
                for (int i = 0; i < filesGeneradosWL.Count; i++)
                {
                    lstArchivosGenerados.Items.Add(new UI.ListItem() { Text = filesGeneradosWL[i], Value = filesGeneradosWL[i] });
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
    }
}
