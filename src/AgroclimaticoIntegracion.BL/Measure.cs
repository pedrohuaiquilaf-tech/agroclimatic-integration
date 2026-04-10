using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class Measure
    {
        public class Data
        {
            public DateTime time { get; set; }
            public float value { get; set; }
        }
        public class General
        {
            public int farm { get; set; }
            public string glsSensor { get; set; }
            public DateTime time { get; set; }
            public float value { get; set; }
            public static void cargarDatos(List<int> lFarm, DateTime fecProcesoIni, DateTime fecProcesoFin, ref List<string> lfilesGenerados)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    string fileName = string.Empty;
                    string fileNameHorario = string.Empty;
                    string filePath15 = ParGeneral.txTraerPathPorPeriodicidad(15);
                    List<Measure.General> lMeasureGeneral = new List<General>();
                    Measure.General general = new Measure.General();
                    string ln = string.Empty;
                    if (fecProcesoIni.Hour + fecProcesoIni.Minute == 0)
                    {
                        fecProcesoIni = fecProcesoIni.AddMinutes(15);
                    }
                    for (int i = 0; i < lFarm.Count; i++)
                    {
                        List<FarmSensor> lFarmSensor = FarmSensor.txTraer("WISECONN", lFarm[i]);
                        List<EMA> lEMA = EMA.txTraer(lFarm[i].ToString(), string.Empty, "WISECONN");
                        if (lEMA.Count == 0) throw new System.Exception("No hay EMAs configuradas para WISECONN. Se cancela la operación.");
                        lMeasureGeneral = new List<General>();
                        foreach (FarmSensor farmSensor in lFarmSensor)
                        {
                            List<Measure.Data> lData = new List<Measure.Data>();

                            lData = traerMediciones(farmSensor.idVelViento, lEMA[0].apiKey, fecProcesoIni, fecProcesoFin);
                            foreach (Measure.Data data in lData)
                            {
                                general = new General();
                                general.farm = farmSensor.farm;
                                general.glsSensor = "VELOC_VIENTO";
                                general.time = data.time;
                                general.value = data.value;
                                lMeasureGeneral.Add(general);
                            }
                            lData = traerMediciones(farmSensor.idRadSolar, lEMA[0].apiKey, fecProcesoIni, fecProcesoFin);
                            foreach (Measure.Data data in lData)
                            {
                                general = new General();
                                general.farm = farmSensor.farm;
                                general.glsSensor = "RAD_SOLAR";
                                general.time = data.time;
                                general.value = data.value;
                                lMeasureGeneral.Add(general);
                            }
                            lData = traerMediciones(farmSensor.idPrecipitacion, lEMA[0].apiKey, fecProcesoIni, fecProcesoFin);
                            foreach (Measure.Data data in lData)
                            {
                                general = new General();
                                general.farm = farmSensor.farm;
                                general.glsSensor = "LLUVIA";
                                general.time = data.time;
                                general.value = data.value;
                                lMeasureGeneral.Add(general);
                            }
                            lData = traerMediciones(farmSensor.idHumedadRelativa, lEMA[0].apiKey, fecProcesoIni, fecProcesoFin);
                            foreach (Measure.Data data in lData)
                            {
                                general = new General();
                                general.farm = farmSensor.farm;
                                general.glsSensor = "HUMEDAD";
                                general.time = data.time;
                                general.value = data.value;
                                lMeasureGeneral.Add(general);
                            }
                            lData = traerMediciones(farmSensor.idTemperatura, lEMA[0].apiKey, fecProcesoIni, fecProcesoFin);
                            foreach (Measure.Data data in lData)
                            {
                                general = new General();
                                general.farm = farmSensor.farm;
                                general.glsSensor = "TEMPERATURA";
                                general.time = data.time;
                                general.value = data.value;
                                lMeasureGeneral.Add(general);
                            }
                        }
                        var qFarmFecha = lMeasureGeneral.GroupBy(c => new { FARM = c.farm, TIMESHORT = c.time.Date })
                            .Select(g => new
                            {
                                Farm = g.Key.FARM,
                                Fecha = g.Key.TIMESHORT
                            });

                        //Filtrar por fecha
                        foreach (var oFechaShort in qFarmFecha)
                        {
                            var query = lMeasureGeneral.Where(c => c.time.Date == oFechaShort.Fecha).GroupBy(c => new { FARM = c.farm, TIME = c.time })
                            .Select(g => new
                            {
                                Farm = g.Key.FARM,
                                FechaTiempo = g.Key.TIME,
                                VELOC_VIENTO = g.Where(c => c.glsSensor == "VELOC_VIENTO").Sum(c => c.value),
                                RAD_SOLAR = g.Where(c => c.glsSensor == "RAD_SOLAR").Sum(c => c.value),
                                LLUVIA = g.Where(c => c.glsSensor == "LLUVIA").Sum(c => c.value),
                                HUMEDAD = g.Where(c => c.glsSensor == "HUMEDAD").Sum(c => c.value),
                                TEMPERATURA = g.Where(c => c.glsSensor == "TEMPERATURA").Sum(c => c.value)
                            });
                            
                            foreach (EMA e in lEMA)
                            {
                                try
                                {
                                    //fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", oFechaShort.Fecha) + ".csv";
                                    //////////////////
                                    //fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));

                                    fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", oFechaShort.Fecha) + ".csv";
                                    fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                                    if (File.Exists(filePath15 + fileName))
                                    {
                                        File.Delete(filePath15 + fileName);
                                    }
                                    var query2 = query.Where(x => x.Farm == e.farm);
                                    foreach (var o in query2)
                                    {
                                        if ((o.FechaTiempo.Hour + o.FechaTiempo.Minute) == 0 && o.FechaTiempo.Date > qFarmFecha.Min(c => c.Fecha))
                                        {
                                            fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", oFechaShort.Fecha.AddDays(-1)) + ".csv";
                                            fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                                        }
                                        else
                                        {
                                            fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", oFechaShort.Fecha) + ".csv";
                                            fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                                            if (File.Exists(filePath15 + fileName))
                                            {
                                                string contentFile = File.ReadAllText(filePath15 + fileName);
                                                if (contentFile.Length == 0)
                                                {
                                                    ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\"";
                                                    ln = ln + "\r\n";
                                                }
                                            }
                                            else
                                            {
                                                ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\"";
                                                ln = ln + "\r\n";
                                            }
                                        }

                                        using (StreamWriter sw = new StreamWriter(filePath15 + fileName, true, System.Text.Encoding.Default))
                                        {

                                            ln += "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", o.FechaTiempo);
                                            ln += "\",\"" + String.Format("{0:0.0}", o.VELOC_VIENTO).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", o.RAD_SOLAR).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", o.LLUVIA).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", o.HUMEDAD).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", o.TEMPERATURA).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", o.TEMPERATURA).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", o.TEMPERATURA).Replace(",", ".");
                                            ln += "\"";

                                            sw.Write(ln + "\r\n");
                                            ln = string.Empty;
                                        }
                                    }
                                    if (!lfilesGenerados.Contains(filePath15 + fileName)) lfilesGenerados.Add(filePath15 + fileName);
                                }
                                catch (Exception ex)
                                {
                                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "auto", "task scheduler");
                                }

                            }
                        }//foreach (var oFechaShort in qFarmFecha)

                        sb = new StringBuilder();
                        foreach (var oFechaShort in qFarmFecha)
                        {
                            foreach (EMA e in lEMA)
                            {
                                fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", oFechaShort.Fecha) + ".csv";
                                fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                                if (File.Exists(filePath15 + fileName))
                                {
                                    List<EstrucArchivoSalida> lFileEma = EMA.extraerDatosArchivosNoHorario(filePath15, fileName);

                                    DateTime fecProceso = oFechaShort.Fecha.AddMinutes(60);
                                    string filePathHorario = ParGeneral.txTraerPathPorPeriodicidad(60);
                                    fileNameHorario = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", oFechaShort.Fecha) + ".csv";
                                    fileNameHorario = fileNameHorario.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));

                                    sb = new StringBuilder();
                                    ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                                    sb.Append(ln + "\r\n");

                                    if (File.Exists(filePathHorario + fileNameHorario))
                                    {
                                        File.Delete(filePathHorario + fileNameHorario);
                                    }
                                    using (StreamWriter sw = new StreamWriter(filePathHorario + fileNameHorario, true, System.Text.Encoding.Default))
                                    {
                                        while (fecProceso <= lFileEma.Max(x => x.fechaTiempo))
                                        {
                                            var queryH = lFileEma.Where(x => (x.fechaTiempo > fecProceso.AddMinutes(-60) && x.fechaTiempo <= fecProceso));

                                            ln = string.Empty;
                                            ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", fecProceso);
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Max(o => o.velViento)).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Max(o => o.radSolar)).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Sum(o => o.precipitacion)).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Average(o => o.humedadRelativa)).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Min(o => o.tempMin)).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Average(o => o.tempMed)).Replace(",", ".");
                                            ln += "\",\"" + String.Format("{0:0.0}", queryH.Max(o => o.tempMax)).Replace(",", ".");
                                            ln += "\",\"" + "*";
                                            ln += "\"";
                                            sb.Append(ln + "\r\n");
                                            fecProceso = fecProceso.AddMinutes(60);

                                        }
                                        sw.Write(sb.ToString());
                                        lfilesGenerados.Add(filePathHorario + fileNameHorario);
                                    }
                                    ControlArchivoHorario cAH = new ControlArchivoHorario();
                                    cAH.fechaProceso = oFechaShort.Fecha;
                                    cAH.idEstacionGeneracionArchivoSalida = int.Parse(e.idEstacionGeneracionArchivoSalida);
                                    cAH.ultimaFechaHoraProcesada = fecProceso.AddMinutes(-60);
                                    cAH.txGuardar();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "auto", "task scheduler");
                }
            }
            public static List<Measure.Data> traerMediciones(string idSensor, string apiKey, DateTime fecProcesoIni, DateTime fecProcesoFin)
            {
                List<Measure.Data> lData = new List<Measure.Data>();
                List<ParAPI> listR = ParAPI.txTraer("WISECONN");
                if (listR.Count == 0) throw new Exception("Configuración inexistente para API");
                var url = listR[0].IPoURL + "/measures/" + idSensor + "/data?initTime=" + string.Format("{0:yyyy-MM-ddTHH:mm:ss}", fecProcesoIni) + "&endTime=" + string.Format("{0:yyyy-MM-ddTHH:mm:ss}", fecProcesoFin);
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Accept = "application/json";
                request.PreAuthenticate = true;
                request.Headers.Add("api_key", apiKey);
                try
                {
                    using (WebResponse response = request.GetResponse())
                    {
                        using (Stream strReader = response.GetResponseStream())
                        {
                            if (strReader == null) throw new Exception("Error al leer Respuesta Json para Farm");
                            using (StreamReader objReader = new StreamReader(strReader))
                            {
                                string responseBody = objReader.ReadToEnd();
                                lData = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Measure.Data>>(responseBody);
                            }
                        }
                    }
                }
                catch
                {
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("Error al traer medición, idSensor=" + idSensor + "; apiKey=" + apiKey + "; url=" + url, "x", "Measure"); 
                    throw;
                }
                return lData;
            }
        }

    }
}

