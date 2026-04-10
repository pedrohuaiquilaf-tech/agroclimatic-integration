using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

using System.Threading;
namespace serviceAgroclimaticoIntegracion
{
    public partial class ServiceAgroclimaticoIntegracion : ServiceBase
    {
        private System.Timers.Timer temporizador15;
        private int intervalo15 = 900000;//int.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("Orion.Seguros.ServiciosWin.ProcesoBatch.IntervaloEjecucion"));//PHA20180323: parametrizar intervalo //16000; //cada 16 segundos

        private System.Timers.Timer temporizador30;
        private int intervalo30 = 1800000;//int.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("Orion.Seguros.ServiciosWin.ProcesoBatch.IntervaloEjecucion"));//PHA20180323: parametrizar intervalo //16000; //cada 16 segundos

        private System.Timers.Timer temporizador60;//+ 3 min
        private int intervalo60 = 3600000;//int.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("Orion.Seguros.ServiciosWin.ProcesoBatch.IntervaloEjecucion"));//PHA20180323: parametrizar intervalo //16000; //cada 16 segundos

        public ServiceAgroclimaticoIntegracion()
        {
            InitializeComponent();
            CanPauseAndContinue = true;
        }

        protected override void OnStart(string[] args)
        {
            temporizador15 = new System.Timers.Timer(100);
            temporizador15.Elapsed += new System.Timers.ElapsedEventHandler(temporizador15_Elapsed);
            temporizador15.Start();

            temporizador30 = new System.Timers.Timer(100);
            temporizador30.Elapsed += new System.Timers.ElapsedEventHandler(temporizador30_Elapsed);
            temporizador30.Start();

            temporizador60 = new System.Timers.Timer(100);
            temporizador60.Elapsed += new System.Timers.ElapsedEventHandler(temporizador60_Elapsed);
            temporizador60.Start();
        }

        protected override void OnStop()
        {
            temporizador15.Stop();
            temporizador30.Stop();
            temporizador60.Stop();
        }
        protected override void OnPause()
        {
            temporizador15.Stop();
            temporizador30.Stop();
            temporizador60.Stop();
        }
        protected override void OnContinue()
        {
            temporizador15.Start();
            temporizador30.Start();
            temporizador60.Start();
        }

        private void temporizador15_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                temporizador15.Enabled = false;
                //
                // asignar el nuevo valor del temporizador
                //EventLog.WriteEntry(string.Concat("intervalo=", intervalo));
                //EventLog.WriteEntry(string.Concat("temporizador.Interval", temporizador.Interval));
                if (intervalo15 != temporizador15.Interval)
                {
                    temporizador15.Interval = intervalo15;
                    EventLog.WriteEntry(string.Concat("Entra a setear el intervalo a " + intervalo15));
                }
                //else
                //{
                    //************
                    Thread oThread = new Thread(() => ejecutarProceso(15));
                    oThread.Start();
                    //************
                //}
                temporizador15.Enabled = true;
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(ex.ToString());
            }
        }
        private void temporizador30_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                temporizador30.Enabled = false;
                //
                // asignar el nuevo valor del temporizador
                //EventLog.WriteEntry(string.Concat("intervalo=", intervalo));
                //EventLog.WriteEntry(string.Concat("temporizador.Interval", temporizador.Interval));
                if (intervalo30 != temporizador30.Interval)
                {
                    temporizador30.Interval = intervalo30;
                    EventLog.WriteEntry(string.Concat("Entra a setear el intervalo a " + intervalo30));
                }
                //else
                //{
                    //************
                    Thread oThread = new Thread(() => ejecutarProceso(30));
                    oThread.Start();
                    //************
                //}
                temporizador30.Enabled = true;
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(ex.ToString());
            }
        }
        private void temporizador60_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                temporizador60.Enabled = false;
                //
                // asignar el nuevo valor del temporizador
                //EventLog.WriteEntry(string.Concat("intervalo=", intervalo));
                //EventLog.WriteEntry(string.Concat("temporizador.Interval", temporizador.Interval));
                if (intervalo60 != temporizador60.Interval)
                {
                    temporizador60.Interval = intervalo60;
                    EventLog.WriteEntry(string.Concat("Entra a setear el intervalo a " + intervalo60));
                }
                //else
                //{
                    //************
                    Thread oThread = new Thread(() => ejecutarProceso(60));
                    oThread.Start();
                    //************
                //}
                temporizador60.Enabled = true;
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(ex.ToString());
            }
        }
        private void ejecutarProceso(int periodicidadMinutos)
        {
            try
            {
                string mensajeError = string.Empty;
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("EJecuta Proceso " + periodicidadMinutos, "x", "ServiceAgroclimaticoIntegracion");
                try
                {
                    Inguz.BL.AgroclimaticoIntegracion.CleverFarm.txCrearArchivo(periodicidadMinutos);
                }
                catch (Exception ex)
                {
                    EventLog.WriteEntry(ex.ToString());
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", "ServiceAgroclimaticoIntegracion Inguz.BL.AgroclimaticoIntegracion.CleverFarm.txCrearArchivo");
                }
                try
                {
                    Inguz.BL.AgroclimaticoIntegracion.Wiseconn.txCrearArchivo(periodicidadMinutos);
                }
                catch (Exception ex)
                {
                    EventLog.WriteEntry(ex.ToString());
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", "ServiceAgroclimaticoIntegracion Inguz.BL.AgroclimaticoIntegracion.Wiseconn.txCrearArchivo");
                }
                try
                {
                    Inguz.BL.AgroclimaticoIntegracion.FieldClimate.txCrearArchivo(periodicidadMinutos, new List<string>());
                }
                catch (Exception ex)
                {
                    EventLog.WriteEntry(ex.ToString());
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", "ServiceAgroclimaticoIntegracion Inguz.BL.AgroclimaticoIntegracion.FieldClimate.txCrearArchivo");
                }
                try
                {
                    Inguz.BL.AgroclimaticoIntegracion.WeatherLink.txCrearArchivo(periodicidadMinutos);
                }
                catch (Exception ex)
                {
                    EventLog.WriteEntry(ex.ToString());
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", "ServiceAgroclimaticoIntegracion Inguz.BL.AgroclimaticoIntegracion.WeatherLink.txCrearArchivo");
                }
            }
            catch (Exception ex)
            {
                EventLog.WriteEntry(ex.ToString());
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", "ServiceAgroclimaticoIntegracion");
            }
        }
    }
}
