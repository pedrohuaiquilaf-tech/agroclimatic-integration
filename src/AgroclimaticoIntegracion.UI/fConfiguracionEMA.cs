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
    public partial class fConfiguracionEMA : Form
    {
        public List<BL.AgroclimaticoIntegracion.Farm> lFarm = new List<BL.AgroclimaticoIntegracion.Farm>();
        public List<BL.AgroclimaticoIntegracion.Zone> lZone = new List<BL.AgroclimaticoIntegracion.Zone>();
        public string accion = string.Empty;
        public fConfiguracionEMA()
        {
            InitializeComponent();
            try
            {

                //BL.AgroclimaticoIntegracion.TareaProgramada.programar(24, new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 3, 30, 0));
                //BL.AgroclimaticoIntegracion.Wiseconn.txCrearArchivo(15);
                //BL.AgroclimaticoIntegracion.Measure.General.cargarDatos(DateTime.Now.Date, DateTime.Now);
                //double ts= Math.Round(Inguz.BL.AgroclimaticoIntegracion.General.convertirFechaToTSUnix(DateTime.Now, false));
                //DateTime fec = Inguz.BL.AgroclimaticoIntegracion.General.convertirTSUnixToFecha(1680974100, true);
                //Inguz.BL.AgroclimaticoIntegracion.WeatherLink.txCrearArchivo(60);

                cargarTipoAPI();
                cargarRegion();
                cargarPeriodicidadNvoRegDato();
                cargarEstadoEMA();
                gridEMA.AutoGenerateColumns = false;
                gridEMA.DataSource = BL.AgroclimaticoIntegracion.EMA.txTraerConJoin(string.Empty);
                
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
        private void cargarTipoAPI()
        {
            List<BL.AgroclimaticoIntegracion.ParAPI> data = BL.AgroclimaticoIntegracion.ParAPI.txTraer(string.Empty);
            if (data.Count > 0)
            {
                foreach (BL.AgroclimaticoIntegracion.ParAPI o in data)
                {
                    ddlTipoAPI.Items.Add(new UI.ComboboxItem() { Text = o.nombreAPI, Value = o.idAPI });
                }
            }
            ddlTipoAPI.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
            ddlTipoAPI.Text = "Seleccione";
        }
        private void cargarFarm(string idAPI, string apiKey)
        {
            //wiseconn: "mP4b19XIUawh4rJ7WBbi"
            if (apiKey.Length > 0 && idAPI == "WISECONN")
            {
                string textFarm = string.Empty;
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlFarm.SelectedItem;
                if (accion == "editar" && apiKey.Trim().Length > 0)
                {
                    if (itm != null) textFarm = itm.Text;
                }
                ddlFarm.Items.Clear();

                lFarm = Inguz.BL.AgroclimaticoIntegracion.ParFarm.txTraer(apiKey);
                foreach (BL.AgroclimaticoIntegracion.Farm f in lFarm)
                {
                    ddlFarm.Items.Add(new UI.ComboboxItem() { Text = f.name, Value = f.id });
                    //ddlAccount.Items.Add(new UI.ComboboxItem() { Text = f.account.name, Value = f.account.id });//PHA20220721
                }
                ddlFarm.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
                if (accion == "editar" && apiKey.Trim().Length > 0)
                {
                    if (itm != null)
                    {
                        int index = ddlFarm.FindString(textFarm);
                        if (index != -1)
                        {
                            ddlFarm.Text = textFarm;
                            btnGuardarEMA.Enabled = true;
                        }
                        else
                        {
                            btnGuardarEMA.Enabled = false;
                            throw new Exception("No es posible modificar ApiKey porque no tiene relación con Farm");
                        }
                    }
                }
                else
                {
                    ddlFarm.Text = "Seleccione";
                }
            }
        }

        private void ddlTipoAPI_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                setValorDefecto();
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlTipoAPI.SelectedItem;
                habilitarControlesPorAPI(itm.Value.ToString(), "crear");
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
        private void habilitarControlesPorAPI(string idAPI, string tipoOperacion)
        {

            ddlFarm.Text = "Seleccione";
            if (idAPI == "WISECONN")
            {
                if (tipoOperacion == "crear")
                {
                    ddlTipoAPI.Enabled = true;
                    txtApiKey.Enabled = true;
                    txtPrivateAPIKey.Enabled = false;
                    ddlFarm.Enabled = true;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = false;
                    ddlEstado.Enabled = true;
                }
                else if (tipoOperacion == "editar")
                {
                    ddlTipoAPI.Enabled = false;
                    txtApiKey.Enabled = true;
                    txtPrivateAPIKey.Enabled = false;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = false;
                    ddlEstado.Enabled = true;
                }
            }
            else if (idAPI == "CLEVERFARM")
            {
                if (tipoOperacion == "crear")
                {
                    txtApiKey.Enabled = false;
                    txtPrivateAPIKey.Enabled = false;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = true;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = true;
                    ddlEstado.Enabled = true;
                }
                else if (tipoOperacion == "editar")
                {
                    txtApiKey.Enabled = false;
                    txtPrivateAPIKey.Enabled = false;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = true;
                    ddlEstado.Enabled = true;
                }
            }
            else if (idAPI == "FIELDCLIMATE")
            {
                if (tipoOperacion == "crear")
                {
                    txtApiKey.Enabled = true;
                    txtPrivateAPIKey.Enabled = true;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = false;
                    ddlEstado.Enabled = true;
                }
                else if (tipoOperacion == "editar")
                {
                    txtApiKey.Enabled = true;
                    txtPrivateAPIKey.Enabled = true;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = false;
                    ddlEstado.Enabled = true;
                }
            }
            else if (idAPI == "WEATHERLINK")
            {
                if (tipoOperacion == "crear")
                {
                    txtApiKey.Enabled = true;
                    txtPrivateAPIKey.Enabled = true;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = false;
                    ddlEstado.Enabled = true;
                }
                else if (tipoOperacion == "editar")
                {
                    txtApiKey.Enabled = true;
                    txtPrivateAPIKey.Enabled = true;
                    ddlFarm.Enabled = false;
                    ddlAccount.Enabled = false;
                    ddlRegion.Enabled = true;
                    ddlComuna.Enabled = true;
                    txtidEstacion.Enabled = false;
                    txtIDEstacionGeneracionArchivoSalida.Enabled = true;
                    ddlPeriodicidadNvoRegDatos.Enabled = false;
                    ddlEstado.Enabled = true;
                }
            }
        }
        private void ddlFarm_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ddlAccount.Items.Clear();//PHA20220721
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlFarm.SelectedItem;
                foreach (BL.AgroclimaticoIntegracion.Farm f in lFarm)
                {
                    if (f.id == itm.Value.ToString())
                    {
                        ddlAccount.Items.Add(new UI.ComboboxItem() { Text = f.account.name, Value = f.account.id });//PHA20220721
                        ddlAccount.Text = f.account.name;
                        txtidEstacion.Text = f.id;
                        cargarZones(f.id);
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
        private void cargarRegion()
        {
            List<BL.AgroclimaticoIntegracion.ParRegion> data = BL.AgroclimaticoIntegracion.ParRegion.txTraer();
            if (data.Count > 0)
            {
                foreach (BL.AgroclimaticoIntegracion.ParRegion o in data)
                {
                    ddlRegion.Items.Add(new UI.ComboboxItem() { Text = o.glsRegion, Value = o.codRegion });
                }
                ddlRegion.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
                ddlRegion.Text = "Seleccione";
            }
        }
        private void cargarComuna(int codRegion)
        {
            ddlComuna.Items.Clear();
            List<BL.AgroclimaticoIntegracion.ParComuna> data = BL.AgroclimaticoIntegracion.ParComuna.txTraer(codRegion);
            if (data.Count > 0)
            {
                foreach (BL.AgroclimaticoIntegracion.ParComuna o in data)
                {
                    ddlComuna.Items.Add(new UI.ComboboxItem() { Text = o.glsComuna, Value = o.codComuna });
                }
                ddlComuna.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
                ddlComuna.Text = "Seleccione";
            }
        }

        private void ddlRegion_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlRegion.SelectedItem;
                cargarComuna(int.Parse(itm.Value.ToString()));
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
        private void cargarPeriodicidadNvoRegDato()
        {
            ddlPeriodicidadNvoRegDatos.Items.Add(new UI.ComboboxItem() { Text = "15 min", Value = 15 });
            ddlPeriodicidadNvoRegDatos.Items.Add(new UI.ComboboxItem() { Text = "30 min", Value = 30 });
            ddlPeriodicidadNvoRegDatos.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
            ddlPeriodicidadNvoRegDatos.Text = "Seleccione";
        }
        private void setValorDefecto()
        {
            //ddlTipoAPI.Text = "Seleccione";
            //txtCodigo.Text = string.Empty;
            ddlTipoAPI.Enabled = true;
            txtApiKey.Text = string.Empty;
            txtPrivateAPIKey.Text = String.Empty;
            ddlFarm.Text = "Seleccione";
            ddlAccount.Text = "Seleccione";
            ddlRegion.Text = "Seleccione";
            ddlComuna.Text = "Seleccione";
            txtidEstacion.Text = string.Empty;
            txtIDEstacionGeneracionArchivoSalida.Text = string.Empty;
            ddlPeriodicidadNvoRegDatos.Text = "Seleccione";
            ddlEstado.Text = "Seleccione";
            ddlZones.Items.Clear();
            ddlZones.Text = String.Empty;
            //
            //txtCodigo.Enabled = false;
            txtApiKey.Enabled = false;
            ddlFarm.Enabled = false;
            ddlAccount.Enabled = false;
            ddlRegion.Enabled = false;
            ddlComuna.Enabled = false;
            txtidEstacion.Enabled = false;
            txtIDEstacionGeneracionArchivoSalida.Enabled = true;
            ddlPeriodicidadNvoRegDatos.Enabled = false;
            ddlEstado.Enabled = false;
        }

        private void btnAgregarEMA_Click(object sender, EventArgs e)
        {
            accion = "crear";
            try
            {
                ddlTipoAPI.Text = "Seleccione";
                setValorDefecto();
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

        private void txtApiKey_Leave(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlTipoAPI.SelectedItem;
                cargarFarm(itm.Value.ToString(), txtApiKey.Text);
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

        private void btnGuardarEMA_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                BL.AgroclimaticoIntegracion.EMA ema = new BL.AgroclimaticoIntegracion.EMA();
                UI.ComboboxItem itmTipoAPI = (UI.ComboboxItem)ddlTipoAPI.SelectedItem;
                UI.ComboboxItem itm;

                ema.idAPI = itmTipoAPI.Value.ToString();
                if (txtidEstacion.Text.Trim().Length == 0) throw new Inguz.Net.Exception(1, "ID Estación no informado");
                if (txtApiKey.Text.Trim().Length == 0 && (itmTipoAPI.Value.ToString() == "WISECONN"
                                                        ||
                                                        itmTipoAPI.Value.ToString() == "FIELDCLIMATE")) throw new Inguz.Net.Exception(1, "API Key no informado");
                if (txtPrivateAPIKey.Text.Trim().Length == 0 && itmTipoAPI.Value.ToString() == "FIELDCLIMATE")
                    throw new Inguz.Net.Exception(1, "Private API Key no informado");
                ema.apiKey = txtApiKey.Text;
                ema.privateApiKey = txtPrivateAPIKey.Text;
                itm = (UI.ComboboxItem)ddlFarm.SelectedItem;
                if (itm != null && itmTipoAPI.Value.ToString() == "WISECONN")
                {
                    if (int.Parse(itm.Value.ToString()) == 0) throw new Inguz.Net.Exception(1, "Farm no informado");
                    ema.farm = int.Parse(itm.Value.ToString());
                    ema.farmName = itm.Text;
                    itm = (UI.ComboboxItem)ddlAccount.SelectedItem;
                    ema.account = int.Parse(itm.Value.ToString());
                    ema.accountName = itm.Text;
                }
                itm = (UI.ComboboxItem)ddlZones.SelectedItem;
                if (itm != null)
                {
                    ema.idZone = itm.Value.ToString();
                    ema.glsZone = itm.Value.ToString() + " - " + itm.Text.ToString();
                }
                else {
                    ema.idZone = "0";
                    ema.glsZone = String.Empty;
                }
                itm = (UI.ComboboxItem)ddlRegion.SelectedItem;
                if (itm.Value.ToString() == "0") throw new Inguz.Net.Exception(1, "Región no informado");
                ema.codRegion = int.Parse(itm.Value.ToString());
                itm = (UI.ComboboxItem)ddlComuna.SelectedItem;
                if (itm.Value.ToString() == "0") throw new Inguz.Net.Exception(1, "Comuna no informada");
                ema.codComuna = int.Parse(itm.Value.ToString());
                ema.idEstacion = txtidEstacion.Text;
                ema.idEstacionGeneracionArchivoSalida = txtIDEstacionGeneracionArchivoSalida.Text;
                itm = (UI.ComboboxItem)ddlPeriodicidadNvoRegDatos.SelectedItem;
                if (itmTipoAPI.Value.ToString() == "CLEVERFARM")
                {
                    if (itm.Value.ToString() == "0") throw new Inguz.Net.Exception(1, "Periodicidad de nuevo registro de datos no informado");
                    ema.periodicidadNvoRegistroDatos = itm.Value.ToString();
                }
                itm = (UI.ComboboxItem)ddlEstado.SelectedItem;
                if (itm.Value.ToString() == "-1") throw new Inguz.Net.Exception(1, "Estado no informado");
                ema.estado = int.Parse(itm.Value.ToString());

                ema.txGuardar();
                gridEMA.DataSource = BL.AgroclimaticoIntegracion.EMA.txTraerConJoin(string.Empty);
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

        private async void gridEMA_SelectionChanged(object sender, EventArgs e)
        {
            accion = "editar";
            try
            {
                foreach (DataGridViewRow row in gridEMA.SelectedRows)
                {
                    List<BL.AgroclimaticoIntegracion.EMA> ema = BL.AgroclimaticoIntegracion.EMA.txTraer(row.Cells[8].Value.ToString(), string.Empty, string.Empty);

                    foreach (BL.AgroclimaticoIntegracion.EMA o in ema)
                    {
                        foreach (UI.ComboboxItem cb in ddlTipoAPI.Items)
                        {
                            if (cb.Value.ToString() == o.idAPI)
                            {
                                ddlTipoAPI.SelectedItem = cb;
                                habilitarControlesPorAPI(cb.Value.ToString(), "editar");
                            }
                        }

                        //txtCodigo.Text = o.codigo;
                        txtApiKey.Text = o.apiKey;
                        txtPrivateAPIKey.Text = o.privateApiKey;
                        if (o.idAPI == "WISECONN")
                        {
                            if (ddlFarm.Items.Count == 0 && o.apiKey.Trim().Length > 0)
                            {
                                cargarFarm(o.idAPI, o.apiKey);
                            }
                            foreach (UI.ComboboxItem cb in ddlFarm.Items)
                            {
                                if (cb.Value.ToString() == o.farm.ToString())
                                {
                                    ddlFarm.SelectedItem = cb;
                                    if (cb.Value.ToString() != "0")
                                    {
                                        cargarZones(cb.Value.ToString());
                                    }
                                }
                            }
                        }
                        else if (o.idAPI == "FIELDCLIMATE")
                        {
                            await cargarZones(string.Empty);
                        }
                        else if (o.idAPI == "WEATHERLINK")
                        {
                             cargarZones(string.Empty);
                        }
                        foreach (UI.ComboboxItem cbz in ddlZones.Items)
                        {
                            if (cbz.Value.ToString() == o.idZone.ToString()) ddlZones.SelectedItem = cbz;
                        }
                        foreach (UI.ComboboxItem cb in ddlAccount.Items)
                        {
                            if (cb.Value.ToString() == o.account.ToString()) ddlAccount.SelectedItem = cb;
                        }
                        foreach (UI.ComboboxItem cb in ddlRegion.Items)
                        {
                            if (cb.Value.ToString() == o.codRegion.ToString()) ddlRegion.SelectedItem = cb;
                        }
                        foreach (UI.ComboboxItem cb in ddlComuna.Items)
                        {
                            if (cb.Value.ToString() == o.codComuna.ToString()) ddlComuna.SelectedItem = cb;
                        }
                        txtidEstacion.Text = o.idEstacion;
                        txtIDEstacionGeneracionArchivoSalida.Text = o.idEstacionGeneracionArchivoSalida;
                        if (o.periodicidadNvoRegistroDatos != null)
                        {
                            foreach (UI.ComboboxItem cb in ddlPeriodicidadNvoRegDatos.Items)
                            {
                                if (cb.Value.ToString() == o.periodicidadNvoRegistroDatos.ToString()) ddlPeriodicidadNvoRegDatos.SelectedItem = cb;
                            }
                        }
                        foreach (UI.ComboboxItem cb in ddlEstado.Items)
                        {
                            if (cb.Value.ToString() == o.estado.ToString()) ddlEstado.SelectedItem = cb;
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

        private void txtidEstacion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // only allow one decimal point
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }
        private void cargarEstadoEMA()
        {
            ddlEstado.Items.Add(new UI.ComboboxItem() { Text = "Vigente", Value = 1 });
            ddlEstado.Items.Add(new UI.ComboboxItem() { Text = "No Vigente", Value = 0 });
            ddlEstado.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = -1 });
            ddlEstado.Text = "Seleccione";
        }
        private async Task cargarZones(string idEstacion)
        {
            ddlZones.Items.Clear();
            UI.ComboboxItem itm = (UI.ComboboxItem)ddlTipoAPI.SelectedItem;
            if (itm.Value.ToString() == "WISECONN" || itm.Value.ToString() == "CLEVERFARM")
            {
                lZone = Inguz.BL.AgroclimaticoIntegracion.ParZones.txTraer(idEstacion, string.Empty, txtApiKey.Text, itm.Value.ToString());
                foreach (BL.AgroclimaticoIntegracion.Zone z in lZone)
                {
                    ddlZones.Items.Add(new UI.ComboboxItem() { Text = z.name, Value = z.id });
                }
            }
            else if (itm.Value.ToString() == "FIELDCLIMATE")
            {
                if (txtApiKey.Text.Trim().Length > 0 && txtPrivateAPIKey.Text.Trim().Length > 0)
                {
                    List<BL.AgroclimaticoIntegracion.FieldClimate.Stations.Class1> s = await BL.AgroclimaticoIntegracion.FieldClimate.traerEstaciones(txtApiKey.Text.Trim(),
                       txtPrivateAPIKey.Text.Trim());
                    if (s == null) throw new Exception("EMA no encontrada");
                    for (int i = 0; i < s.Count; i++)
                    {
                        ddlZones.Items.Add(new UI.ComboboxItem() { Text = s[i].name.custom, Value = s[i].name.original });
                    }
                }
            }
            else if (itm.Value.ToString() == "WEATHERLINK")
            {
                if (txtApiKey.Text.Trim().Length > 0 && txtPrivateAPIKey.Text.Trim().Length > 0)
                {
                    BL.AgroclimaticoIntegracion.WeatherLink.Estaciones s = BL.AgroclimaticoIntegracion.WeatherLink.traerEstaciones(txtApiKey.Text.Trim(), txtPrivateAPIKey.Text.Trim());
                    if (s == null) throw new Exception("EMA no encontrada");
                    for (int i = 0; i < s.stations.Length; i++)
                    {
                        ddlZones.Items.Add(new UI.ComboboxItem() { Text = s.stations[i].station_name, Value = s.stations[i].station_id });
                    }
                }
            }
            ddlZones.Items.Insert(0, new UI.ComboboxItem() { Text = "Seleccione", Value = 0 });
            ddlZones.Text = "Seleccione";
        }

        private void fConfiguracionEMA_SizeChanged(object sender, EventArgs e)
        {
            int centerForm=0;
            int centerGroup=0;

            centerForm = this.Width / 2;
            centerGroup = groupBox1.Width / 2;
            groupBox1.Left = centerForm - centerGroup;
            groupBox2.Left = centerForm - centerGroup;
            groupBox3.Left = centerForm - centerGroup;
        }

        private void gridEMA_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            ((DataGridView)sender).Rows[e.RowIndex].Selected = true;
        }

        private void txtPrivateAPIKey_Leave(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlTipoAPI.SelectedItem;
                cargarZones(string.Empty);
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

        private void ddlZones_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                UI.ComboboxItem itm = (UI.ComboboxItem)ddlZones.SelectedItem;

                txtidEstacion.Text = itm.Value.ToString();
               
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
