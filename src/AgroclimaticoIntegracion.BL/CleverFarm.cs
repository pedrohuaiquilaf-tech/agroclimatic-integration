using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class CleverFarm
    {
        public string name { get; set; }
        public string signal { get; set; }
        public Geometry geometry { get; set; }
        public DateTime time { get; set; }
        public Sensor[] sensors { get; set; }

        public class Geometry
        {
            public string type { get; set; }
            public float[] coordinates { get; set; }
        }

        public class Sensor
        {
            public string feature { get; set; }
            public float value { get; set; }
        }
        public static CleverFarm traerDatosMeteorologicos(string idEstacion)
        {
            List<ParAPI> listR = ParAPI.txTraer("CLEVERFARM");
            CleverFarm farm = new CleverFarm();
            if (listR.Count == 0) throw new Exception("Configuración inexistente para API");
            var url = listR[0].IPoURL + "/" + idEstacion + "/last";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.PreAuthenticate = true;
            try
            {
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null) throw new Exception("Error al leer Respuesta Json");
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            string responseBody = objReader.ReadToEnd();
                            farm = Newtonsoft.Json.JsonConvert.DeserializeObject<CleverFarm>(responseBody);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
            return farm;
        }
        public static void txCrearArchivo(int periodicidad)
        {
            List<EMA> lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "CLEVERFARM");
            lEma = lEma.Where(o => o.estado == 1).ToList();
            string filePath = string.Empty;
            string fileName = String.Empty;
            int auxPeriodicidadNvoRegistroDatos = 0;

            foreach (EMA e in lEma)
            {
                if (int.TryParse(e.periodicidadNvoRegistroDatos, out auxPeriodicidadNvoRegistroDatos))
                {
                    
                    if (periodicidad == auxPeriodicidadNvoRegistroDatos)
                    {
                        fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", DateTime.Now) + ".csv";
                        fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                        filePath = ParGeneral.txTraerPathPorPeriodicidad(auxPeriodicidadNvoRegistroDatos);
                        if (auxPeriodicidadNvoRegistroDatos != 60)
                        {
                            crearArchivoNoHorario(filePath, fileName, e);
                        }
                    }
                    else if (periodicidad == 60)
                    {
                        fileName = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", DateTime.Now) + ".csv";
                        fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                        filePath = ParGeneral.txTraerPathPorPeriodicidad(periodicidad);
                        crearArchivoHorario(filePath, fileName, e);
                    }
                }
            }
        }
        private static void crearArchivoNoHorario(string filePath, string fileName, EMA e)
        {
            string ln = string.Empty;
            string contentFile = string.Empty;
            StringBuilder sb = new StringBuilder();
            CleverFarm datosEma = traerDatosMeteorologicos(e.idEstacion);

            if (File.Exists(filePath + fileName))
            {
                contentFile = File.ReadAllText(filePath + fileName);
                if (contentFile.Length == 0)
                {
                    ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\"";
                    sb.Append(ln + "\r\n");
                }
            }
            else
            {
                ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\"";
                sb.Append(ln + "\r\n");
            }
            using (StreamWriter sw = new StreamWriter(filePath + fileName, true, System.Text.Encoding.Default))
            {
                Log.agregarEvento("Cleverfarm: time="
                    + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.time) + "; validada= " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.time), "x", "CleverFarm.crearArchivoNoHorario");
                ln = string.Empty;
                ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.time);
                ln += "\",\"" + "0.0";//viento pendiente
                ln += "\",\"" + "0.0";
                ln += "\",\"" + String.Format("{0:0.0}", datosEma.sensors.Where(o => o.feature == "RAINFALL").Select(o => o.value).ToList()[0]).Replace(",", ".");
                ln += "\",\"" + String.Format("{0:0.0}", datosEma.sensors.Where(o => o.feature == "HUMIDITY").Select(o => o.value).ToList()[0]).Replace(",", ".");
                ln += "\",\"" + String.Format("{0:0.0}", datosEma.sensors.Where(o => o.feature == "TEMPERATURE").Select(o => o.value).ToList()[0]).Replace(",", ".");
                ln += "\",\"" + String.Format("{0:0.0}", datosEma.sensors.Where(o => o.feature == "TEMPERATURE").Select(o => o.value).ToList()[0]).Replace(",", ".");
                ln += "\",\"" + String.Format("{0:0.0}", datosEma.sensors.Where(o => o.feature == "TEMPERATURE").Select(o => o.value).ToList()[0]).Replace(",", ".");
                ln += "\"";
                if (!contentFile.Contains(ln))
                {
                    sb.Append(ln + "\r\n");
                    sw.Write(sb.ToString());
                }
            }
        }
        private static void crearArchivoHorario(string filePath, string fileName, EMA e)
        {
            string ln = string.Empty;
            string contentFile = string.Empty;
            StringBuilder sb = new StringBuilder();
            DateTime fecProceso = DateTime.Now.Date;
            DateTime ultimaFechaHoraProcesadaAux = fecProceso.Date;
            //PHA20220722: los registros de borde del día anterior, serán completados por la tarea programada diaria
            //if (int.Parse(string.Format("{0:HHmm}", fecProceso)) > 0 && int.Parse(string.Format("{0:HHmm}", fecProceso)) < 1)
            //{
            //    fecProceso.AddDays(-1);
            //}
            List<EstrucArchivoSalida> datosEma = EMA.traerDatosMeteorologicosHorario(int.Parse(e.idEstacionGeneracionArchivoSalida), fecProceso, int.Parse(e.periodicidadNvoRegistroDatos), ref ultimaFechaHoraProcesadaAux);
            if (datosEma.Count > 0)
            {
                if (File.Exists(filePath + fileName))
                {
                    contentFile = File.ReadAllText(filePath + fileName);
                    if (contentFile.Length == 0)
                    {
                        ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                        sb.Append(ln + "\r\n");
                    }
                }
                else
                {
                    ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                    sb.Append(ln + "\r\n");
                }
                using (StreamWriter sw = new StreamWriter(filePath + fileName, true, System.Text.Encoding.Default))
                {
                    Log.agregarEvento("Cleverfarm: time="
                    + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.Max(o => o.fechaTiempo)), "x", "CleverFarm.crearArchivoHorario");
                    ln = string.Empty;
                    ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", ultimaFechaHoraProcesadaAux);//datosEma.Max(o => o.fechaTiempo));
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Max(o => o.velViento)).Replace(",", ".");
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Max(o => o.radSolar)).Replace(",", ".");
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Sum(o => o.precipitacion)).Replace(",", ".");
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Average(o => o.humedadRelativa)).Replace(",", ".");
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Min(o => o.tempMin)).Replace(",", ".");
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Average(o => o.tempMed)).Replace(",", ".");
                    ln += "\",\"" + String.Format("{0:0.0}", datosEma.Max(o => o.tempMax)).Replace(",", ".");
                    ln += "\",\"" + "*";
                    ln += "\"";
                    if (!contentFile.Contains(ln))
                    {
                        sb.Append(ln + "\r\n");
                        sw.Write(sb.ToString());
                    }
                }
                ControlArchivoHorario cAH = new ControlArchivoHorario();
                cAH.fechaProceso = fecProceso;
                cAH.idEstacionGeneracionArchivoSalida = int.Parse(e.idEstacionGeneracionArchivoSalida);
                cAH.ultimaFechaHoraProcesada = ultimaFechaHoraProcesadaAux; //datosEma.Max(o => o.fechaTiempo);
                cAH.txGuardar();
            }
        }
    }
}
