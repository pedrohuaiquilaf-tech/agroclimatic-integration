using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ControlArchivoHorario
    {
        public int idEstacionGeneracionArchivoSalida;
        public DateTime fechaProceso;
        public DateTime ultimaFechaHoraProcesada;
        //public void txGuardar()
        //{
        //    string data = Newtonsoft.Json.JsonConvert.SerializeObject(this);
        //    Data.escribirData(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario"), data);
        //}
        public void txGuardar()
        {
            string origen = "ControlArchivoHorario.txGuardar";
            Log.agregarEvento($"[INICIO] idEstacion={idEstacionGeneracionArchivoSalida}, fechaProceso={fechaProceso:dd-MM-yyyy}", "x", origen);

            List<ControlArchivoHorario> lControlArchivoHorario = txTraer(0, fechaProceso);
            Log.agregarEvento($"txTraer() retornó {lControlArchivoHorario.Count} registros", "x", origen);

            var toUpdate = lControlArchivoHorario.SingleOrDefault(o =>
                o.idEstacionGeneracionArchivoSalida == idEstacionGeneracionArchivoSalida &&
                o.fechaProceso == fechaProceso);

            if (toUpdate != null)
            {
                Log.agregarEvento($"Registro existente encontrado. Actualizando ultimaFechaHoraProcesada a {ultimaFechaHoraProcesada:dd-MM-yyyy HH:mm}", "x", origen);
                toUpdate.ultimaFechaHoraProcesada = ultimaFechaHoraProcesada;
            }
            else
            {
                Log.agregarEvento("Registro no encontrado. Agregando nuevo registro a la lista.", "x", origen);
                lControlArchivoHorario.Add(this);
            }

            string data = Newtonsoft.Json.JsonConvert.SerializeObject(lControlArchivoHorario);
            string path = System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario");

            Log.agregarEvento($"Guardando {lControlArchivoHorario.Count} registros en archivo JSON: {path}", "x", origen);
            Log.agregarEvento($"Guardando data==>{data} en archivo JSON: {path}", "x", origen);
            Data.escribirData(path, data);

            Log.agregarEvento("[FIN] txGuardar ejecutado correctamente", "x", origen);
        }

        public static List<ControlArchivoHorario> txTraer(int idEstacionGeneracionArchivoSalida, DateTime fecProceso)
        {
            List<ControlArchivoHorario> data = new List<ControlArchivoHorario>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario")))
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ControlArchivoHorario>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario")));
                if (data == null)
                {
                    data = new List<ControlArchivoHorario>();
                }
                else
                {
                    if (idEstacionGeneracionArchivoSalida > 0)
                    {
                        data = data.Where(o => (o.idEstacionGeneracionArchivoSalida == idEstacionGeneracionArchivoSalida) && (o.fechaProceso == fecProceso)).ToList();
                    }
                }
            }
            return data;
        }
        public static List<ControlArchivoHorario> txEliminarPorAPI(string idAPI)
        {
            List<ControlArchivoHorario> data = new List<ControlArchivoHorario>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario")))
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ControlArchivoHorario>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario")));
                if (data == null)
                {
                    data = new List<ControlArchivoHorario>();
                }
                else
                {
                    List<Inguz.BL.AgroclimaticoIntegracion.EMA> lEMA = Inguz.BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, idAPI);
                    foreach (Inguz.BL.AgroclimaticoIntegracion.EMA e in lEMA)
                    {
                        data.RemoveAll(o => o.idEstacionGeneracionArchivoSalida.ToString() == e.idEstacionGeneracionArchivoSalida);
                    }
                }
            }
            List<ControlArchivoHorario> lControlArchivoHorario = new List<ControlArchivoHorario>();
            foreach (Inguz.BL.AgroclimaticoIntegracion.ControlArchivoHorario c in data)
            {
                lControlArchivoHorario.Add(c);
            }
            string dataJson = Newtonsoft.Json.JsonConvert.SerializeObject(lControlArchivoHorario);
            Data.escribirData(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ControlArchivoHorario"), dataJson);
            return data;
        }
    }
}
