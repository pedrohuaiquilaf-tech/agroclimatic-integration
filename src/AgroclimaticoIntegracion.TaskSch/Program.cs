using Inguz.BL.AgroclimaticoIntegracion;

namespace winAgroclimaticoIntegracionTaskSch
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            try
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Inicia proceso", "auto", "task scheduler");
                List<string> lfilesGenerados = new List<string>();
                List<int> lFarm = new List<int>();
                List<string> lFarmField = new List<string>();

                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Inicia WISECONN", "auto", "task scheduler");

                List<Inguz.BL.AgroclimaticoIntegracion.EMA> lEMA = Inguz.BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "WISECONN");
                lEMA = lEMA.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
                Inguz.BL.AgroclimaticoIntegracion.ControlArchivoHorario.txEliminarPorAPI("WISECONN");
                foreach (Inguz.BL.AgroclimaticoIntegracion.EMA e in lEMA)
                {
                    lFarm.Add(int.Parse(e.idEstacion));
                }
                //Application.Run();
                if (lFarm.Count > 0)
                {
                    Inguz.BL.AgroclimaticoIntegracion.Measure.General.cargarDatos(lFarm, DateTime.Now.AddDays(-1).Date, DateTime.Now.Date, ref lfilesGenerados);
                    for (int i = 0; i < lfilesGenerados.Count; i++)
                    {
                        Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(lfilesGenerados[i], "auto", "task scheduler");
                    }
                }
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Fin WISECONN", "auto", "task scheduler");
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Inicia FIELDCLIMATE", "auto", "task scheduler");
                lEMA = Inguz.BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "FIELDCLIMATE");
                lEMA = lEMA.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
                foreach (Inguz.BL.AgroclimaticoIntegracion.EMA e in lEMA)
                {
                    lFarmField.Add(e.idEstacion);
                }
                if (lFarmField.Count > 0)
                {
                    List<string> filesGeneradosFC = await Inguz.BL.AgroclimaticoIntegracion.FieldClimate.txCrearArchivoPorRangoFecha(lFarmField, DateTime.Now.AddDays(-1).Date, DateTime.Now.Date);
                    for (int i = 0; i < filesGeneradosFC.Count; i++)
                    {
                        Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(filesGeneradosFC[i], "auto", "task scheduler");
                    }
                }
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Fin FIELDCLIMATE", "auto", "task scheduler");
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Inicia WEATHERLINK", "auto", "task scheduler");
                lEMA = Inguz.BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "WEATHERLINK");
                lEMA = lEMA.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
                foreach (Inguz.BL.AgroclimaticoIntegracion.EMA e in lEMA)
                {
                    lFarmField.Add(e.idEstacion);
                }
                if (lFarmField.Count > 0)
                {
                    lfilesGenerados = Inguz.BL.AgroclimaticoIntegracion.WeatherLink.txCrearArchivoPorRangoFecha(lFarmField, DateTime.Now.AddDays(-1).Date, DateTime.Now.Date);
                    for (int i = 0; i < lfilesGenerados.Count; i++)
                    {
                        Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(lfilesGenerados[i], "auto", "task scheduler");
                    }
                }
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Fin WEATHERLINK", "auto", "task scheduler");
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Fin proceso", "auto", "task scheduler");
            }
            catch (Exception ex)
            {
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "auto", "task scheduler");
            }
        }
    }
}