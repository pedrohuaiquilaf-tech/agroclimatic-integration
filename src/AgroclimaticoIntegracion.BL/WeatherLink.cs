using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class WeatherLink
    {
        public static void txCrearArchivo(int periodicidad)
        {
            List<BL.AgroclimaticoIntegracion.EMA> lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "WEATHERLINK");
            lEma = lEma.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
            string filePath = ParGeneral.txTraerPathPorPeriodicidad(periodicidad);
            string fileName = String.Empty;
            DateTime fecIni = DateTime.Now.AddMinutes(-(periodicidad));
            DateTime fecFin = DateTime.Now;

            foreach (BL.AgroclimaticoIntegracion.EMA e in lEma)
            {
                if (periodicidad == 15)
                {
                    fileName = "EMA<nnn>h<yyyyMMdd>.csv";
                    fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    crearArchivoNoHorario(filePath, ref fileName, e, fecIni, fecFin);
                }
                else if (periodicidad == 60)
                {
                    fileName = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", DateTime.Now) + ".csv";
                    fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    crearArchivoHorario(filePath, fileName, e, DateTime.Now.Date);
                }
            }
        }
        public static void txCrearArchivoNoHorarioXRangoFecha(int periodicidad, string idEstacionGeneracionArchivoSalida, DateTime fecIni, DateTime fecFin, ref List<string> lfilesGenerados)
        {
            List<BL.AgroclimaticoIntegracion.EMA> lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "WEATHERLINK");
            lEma = lEma.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
            if (idEstacionGeneracionArchivoSalida.Length > 0)
            {
                lEma = lEma.Where(o => o.idEstacionGeneracionArchivoSalida == idEstacionGeneracionArchivoSalida).ToList();
            }

            string filePath = ParGeneral.txTraerPathPorPeriodicidad(periodicidad);
            string fileName = String.Empty;

            foreach (BL.AgroclimaticoIntegracion.EMA e in lEma)
            {
                if (periodicidad == 15)//Esta API está ligada a 15 minutos
                {
                    fileName = "EMA<nnn>h<yyyyMMdd>.csv";
                    fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    crearArchivoNoHorario(filePath, ref fileName, e, fecIni, fecFin);
                    lfilesGenerados.Add(filePath + fileName);
                }
                else if (periodicidad == 60)
                {
                    throw new System.Exception("El proceso txCrearArchivoNoHorarioXRangoFecha no ejecuta archivos horarios.");
                }
            }
        }
        private static void crearArchivoNoHorario(string filePath, ref string fileName, BL.AgroclimaticoIntegracion.EMA e, DateTime fecIni, DateTime fecFin)
        {
            string ln = string.Empty;
            string contentFile = string.Empty;
            StringBuilder sb = new StringBuilder();
            List<EMAWL.Sensor> lSensor = new List<EMAWL.Sensor>();
            //DateTime fecIni = DateTime.Now.AddMinutes(-(periodicidad));
            //DateTime fecFin = DateTime.Now;
            WeatherLink.EMAWL.DatoMeteorologico lMeasureGeneral = WeatherLink.EMAWL.traerDatosMeteorologicos(e.apiKey, e.privateApiKey, e.idEstacion, fecIni, fecFin);
            if (lMeasureGeneral.sensors != null)
            {
                if (lMeasureGeneral.sensors.Length > 0)
                {
                    if (lMeasureGeneral.sensors.Length > 1)
                    {
                        lSensor = lMeasureGeneral.sensors.Where(o => o.data_structure_type == 11).ToList();//Siempre debiera ser 1
                    }
                    else
                    {
                        lSensor.Add(lMeasureGeneral.sensors[0]);
                    }
                }
            }
            if (lSensor.Count > 0)
            {
                for (int i = 0; i < lSensor[0].data.Length; i++)
                {
                    sb = new StringBuilder();
                    DateTime fecArchivo = General.convertirTSUnixToFecha( lSensor[0].data[i].ts, true);
                    if (int.Parse(fecArchivo.ToString("HHmm")) == 0)
                    {
                        fecArchivo = fecArchivo.AddDays(-1);
                    }
                    fileName = fileName.Replace("<yyyyMMdd>", string.Format("{0:yyyyMMdd}", fecArchivo));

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
                        List<FarmSensor> lIndicadores = FarmSensor.txTraer(e.idAPI, int.Parse(e.idZone));
                        if (lIndicadores.Count == 0) throw new System.Exception("Indicadores de medición no registreados para " + e.idAPI);

                        Log.agregarEvento("WeatherLink: idEstacion=" + e.idEstacion + "; Fecha=" + General.convertirTSUnixToFecha( lSensor[0].data[i].ts, true), "x", "WeatherLink.crearArchivoNoHorario");
                        ln = string.Empty;

                        ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", General.convertirTSUnixToFecha( lSensor[0].data[i].ts, true));
                        Type t =  lSensor[0].data[i].GetType();
                        System.Reflection.PropertyInfo p = t.GetProperty(lIndicadores[0].idVelViento);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", p.GetValue( lSensor[0].data[i])).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idVelViento, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idVelViento, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        p = t.GetProperty(lIndicadores[0].idRadSolar);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", p.GetValue( lSensor[0].data[i])).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idRadSolar, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idRadSolar, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        p = t.GetProperty(lIndicadores[0].idPrecipitacion);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", p.GetValue( lSensor[0].data[i])).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idPrecipitacion, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idPrecipitacion, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        p = t.GetProperty(lIndicadores[0].idHumedadRelativa);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", p.GetValue( lSensor[0].data[i])).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idHumedadRelativa, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idHumedadRelativa, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        p = t.GetProperty(lIndicadores[0].idTemperaturaBaja);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", Math.Round((double.Parse(p.GetValue( lSensor[0].data[i]).ToString()) - 32) / 1.8, 1)).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idTemperaturaBaja, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idTemperaturaBaja, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        p = t.GetProperty(lIndicadores[0].idTemperatura);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", Math.Round((double.Parse(p.GetValue( lSensor[0].data[i]).ToString()) - 32) / 1.8, 1)).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idTemperatura, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idTemperatura, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        p = t.GetProperty(lIndicadores[0].idTemperaturaAlta);
                        if (p != null)
                        {
                            if (p.GetValue( lSensor[0].data[i]) != null)
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", Math.Round((double.Parse(p.GetValue( lSensor[0].data[i]).ToString()) - 32) / 1.8, 1)).Replace(",", ".");
                            }
                            else
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                                Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador NULL: " + lIndicadores[0].idTemperaturaAlta, "x", "WeatherLink.crearArchivoNoHorario");
                            }
                        }
                        else
                        {
                            ln += "\",\"" + String.Format("{0:0.0}", 0).Replace(",", ".");
                            Log.agregarEvento("EMA: " + e.idEstacionGeneracionArchivoSalida + "->Indicador No encontrado: " + lIndicadores[0].idTemperaturaAlta, "x", "WeatherLink.crearArchivoNoHorario");
                        }
                        ln += "\"";
                        if (!contentFile.Contains(ln))
                        {
                            sb.Append(ln + "\r\n");
                        }
                        if (sb.ToString().Length > 0) sw.Write(sb.ToString());
                    }
                }//for (int i = 0; i <  lSensor[0].data.Length; i++)
            }//if ( lSensor[0].data.Length > 0)
        }
        private static void crearArchivoHorario(string filePath, string fileName, BL.AgroclimaticoIntegracion.EMA e, DateTime fecProceso)
        {

            Log.agregarEvento("WeatherLink: idEstacionGeneracionArchivoSalida=" + e.idEstacionGeneracionArchivoSalida + "->INICIA HORARIO", "x", "WeatherLink.crearArchivoHorario");
            string ln = string.Empty;
            string contentFile = string.Empty;
            StringBuilder sb = new StringBuilder();
            //DateTime fecProceso = DateTime.Now.Date;
            DateTime ultimaFechaHoraProcesadaAux = fecProceso.Date;
            Log.agregarEvento("WeatherLink: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() +
                "; ultimaFechaHoraProcesadaAux paso 1="+ string.Format("{0:dd/MM/yyyy HH:mm:ss}", ultimaFechaHoraProcesadaAux),
                "x", "WeatherLink.crearArchivoHorario");
            List<EstrucArchivoSalida> datosEma = BL.AgroclimaticoIntegracion.EMA.traerDatosMeteorologicosHorario(int.Parse(e.idEstacionGeneracionArchivoSalida), fecProceso, 15, ref ultimaFechaHoraProcesadaAux);
            Log.agregarEvento("WeatherLink: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() +
                "; ultimaFechaHoraProcesadaAux paso 2=" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", ultimaFechaHoraProcesadaAux),
                "x", "WeatherLink.crearArchivoHorario");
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
                    Log.agregarEvento("WeatherLink: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() + "; lastDataDate="
                    + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.Max(o => o.fechaTiempo)), "x", "WeatherLink.crearArchivoHorario");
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
            }
            Log.agregarEvento("WeatherLink: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() +
               "; ultimaFechaHoraProcesadaAux paso 3=" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", ultimaFechaHoraProcesadaAux),
               "x", "WeatherLink.crearArchivoHorario");
            ControlArchivoHorario cAH = new ControlArchivoHorario();
            cAH.fechaProceso = fecProceso;
            cAH.idEstacionGeneracionArchivoSalida = int.Parse(e.idEstacionGeneracionArchivoSalida);
            cAH.ultimaFechaHoraProcesada = ultimaFechaHoraProcesadaAux; //datosEma.Max(o => o.fechaTiempo);
            cAH.txGuardar();
            Log.agregarEvento("WeatherLink: idEstacionGeneracionArchivoSalida=" + e.idEstacionGeneracionArchivoSalida + "->TERMINA HORARIO", "x", "WeatherLink.crearArchivoHorario");
        }
        public static List<string> txCrearArchivoPorRangoFecha(List<string> lIdEstacion, DateTime fecProcesoIni, DateTime fecProcesoFin)
        {
            List<string> lfilesGenerados = new List<string>();
            string fileNameNoHora = String.Empty;
            string fileNameHora = String.Empty;
            string filePathHora = ParGeneral.txTraerPathPorPeriodicidad(60);
            string filePathNoHora = ParGeneral.txTraerPathPorPeriodicidad(15);
            List<EMA> lEMA = new List<EMA>();
            string ln = string.Empty;
            StringBuilder sb = new StringBuilder();
            DateTime fecProceso = fecProcesoIni;
            DateTime fecProcesoHasta = fecProceso;
            //bool procesaFechaFin = false;
            DateTime fecArchivo = fecProceso.AddDays(-300); //No importa la cantidad de días, es sólo para establecer un valor inicial distinto a la fecha de proceso

            var hours = (fecProcesoFin - fecProcesoIni).TotalHours;
            if (hours < 1) throw new System.Exception("Debe informar al menos 1 hora de diferencia en el rango de Fechas informado");

            Inguz.BL.AgroclimaticoIntegracion.ControlArchivoHorario.txEliminarPorAPI("WEATHERLINK");//Limpiar Control Horario

            for (int i = 0; i < lIdEstacion.Count; i++)
            {
                fecProceso = fecProcesoIni;
                fecProcesoHasta = fecProceso;
                fecArchivo = fecProceso.AddDays(-300);
                lEMA = EMA.txTraer(lIdEstacion[i], string.Empty, "WEATHERLINK");
                txCrearArchivoNoHorarioXRangoFecha(15, lEMA[0].idEstacionGeneracionArchivoSalida, fecProcesoIni, fecProcesoFin, ref lfilesGenerados);//Debe llenar los huecos, si un valor a cierta hora es diferente al momento del proceso, habrán 2 líneas a la misma hora
                while (fecProceso <= fecProcesoFin)
                {
                    fecProcesoHasta = fecProcesoHasta.AddMinutes(60);
                    //if (!procesaFechaFin)
                    //{
                    if (fecProcesoHasta > fecProcesoFin)
                    {
                        //fecProcesoHasta = fecProcesoFin;
                        //procesaFechaFin = true;
                        break;
                    }

                    fileNameHora = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", fecProceso) + ".csv";
                    fileNameHora = fileNameHora.Replace("<nnn>", lEMA[0].idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));

                    fileNameNoHora = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", fecProceso) + ".csv";
                    fileNameNoHora = fileNameNoHora.Replace("<nnn>", lEMA[0].idEstacionGeneracionArchivoSalida.ToString().PadLeft(3, '0'));

                    List<EstrucArchivoSalida> lFileEma = EMA.extraerDatosArchivosNoHorario(filePathNoHora, fileNameNoHora);
                    lFileEma = lFileEma.Where(o => (o.fechaTiempo > fecProceso) &&
                                                        o.fechaTiempo <= fecProcesoHasta).OrderBy(o => o.fechaTiempo).ToList();

                    if (lFileEma.Count > 0)
                    {
                        sb = new StringBuilder();
                        if (fecProceso.Date != fecArchivo.Date)
                        {
                            if (File.Exists(filePathHora + fileNameHora))
                            {
                                File.Delete(filePathHora + fileNameHora);
                            }
                            fecArchivo = fecProceso.Date;
                            ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MAX)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                            sb.Append(ln + "\r\n");
                        }
                        using (StreamWriter sw = new StreamWriter(filePathHora + fileNameHora, true, System.Text.Encoding.Default))
                        {
                            Log.agregarEvento("WeatherLink: idEstacion=" + lEMA[0].idEstacion + "-idZone=" + lEMA[0].idZone.ToString() + "; lastDataDate="
                            + string.Format("{0:dd/MM/yyyy HH:mm:ss}", lFileEma.Max(o => o.fechaTiempo)), "x", "WeatherLink.crearArchivoHorario");
                            ln = string.Empty;
                            ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", fecProcesoHasta);//datosEma.Max(o => o.fechaTiempo));
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Max(o => o.velViento)).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Max(o => o.radSolar)).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Sum(o => o.precipitacion)).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Average(o => o.humedadRelativa)).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Min(o => o.tempMin)).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Average(o => o.tempMed)).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", lFileEma.Max(o => o.tempMax)).Replace(",", ".");
                            ln += "\",\"" + "*";
                            ln += "\"";

                            sb.Append(ln + "\r\n");
                            sw.Write(sb.ToString());
                            if (!lfilesGenerados.Contains(filePathHora + fileNameHora)) lfilesGenerados.Add(filePathHora + fileNameHora);
                        }
                    }
                    fecProceso = fecProcesoHasta;

                    ControlArchivoHorario cAH = new ControlArchivoHorario();
                    cAH.fechaProceso = fecProceso.Date;
                    cAH.idEstacionGeneracionArchivoSalida = int.Parse(lEMA[0].idEstacionGeneracionArchivoSalida);
                    cAH.ultimaFechaHoraProcesada = fecProceso; //datosEma.Max(o => o.fechaTiempo);
                    cAH.txGuardar();
                    //}
                    //else {
                    //    fecProceso = fecProcesoHasta;
                    //}
                }
            }
            return lfilesGenerados;
        }
        public static Estaciones traerEstaciones(string apiKey, string secretKey)
        {
            string responseJson = string.Empty;
            double ts = Math.Round(General.convertirFechaToTSUnix(DateTime.Now, false));
            responseJson = consumirServicio("stations?api-key=" + apiKey + "&t=" + ts.ToString() + "&api-signature=" + General.ComputeHashHMACSHA256(secretKey, "api-key" + apiKey + "t" + ts.ToString()));
            Estaciones r = Newtonsoft.Json.JsonConvert.DeserializeObject<Estaciones>(responseJson);
            return r;
        }
        public static string consumirServicio(string pathService)
        {
            List<ParAPI> listR = ParAPI.txTraer("WEATHERLINK");
            if (listR.Count == 0) throw new Exception("Configuración inexistente para API");
            var url = listR[0].IPoURL + "/" + pathService;
            string responseBody = string.Empty;
            //string apiKey = "vges3pyub2maootogmtmrdhdvtb6by5w";
            //string secretKey = "ldp8c5dy66qqwnowtdvexnhe9rlmpzve";
            //double ts = Math.Round(Util.convertirFechaToTSUnix(DateTime.Now, false));

            //var url = "https://api.weatherlink.com/v2" + "/stations?api-key=" + apiKey + "&t=" + ts.ToString() + "&api-signature=" + ComputeHash(secretKey, "api-key" + apiKey + "t" + ts.ToString());
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null) throw new Exception("Error al leer Respuesta Json");
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            responseBody = objReader.ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("pathService=" + pathService + "; ===>" + ex.ToString(), "x", "Inguz.BL.AgroclimaticoIntegracion.WeatherLink.consumirServicio");
            }
            return responseBody;
        }
        public class Estaciones
        {
            public Station[] stations { get; set; }
            public int generated_at { get; set; }
        }

        public class Station
        {
            public int station_id { get; set; }
            public string station_name { get; set; }
            public int gateway_id { get; set; }
            public string gateway_id_hex { get; set; }
            public string product_number { get; set; }
            public string username { get; set; }
            public string user_email { get; set; }
            public string company_name { get; set; }
            public bool active { get; set; }
            public bool _private { get; set; }
            public int recording_interval { get; set; }
            public string firmware_version { get; set; }
            public int registered_date { get; set; }
            public string time_zone { get; set; }
            public string city { get; set; }
            public string region { get; set; }
            public string country { get; set; }
            public float latitude { get; set; }
            public float longitude { get; set; }
            public float elevation { get; set; }
        }
        #region Medición EMA
        public class EMAWL
        {

            public static WeatherLink.EMAWL.DatoMeteorologico traerDatosMeteorologicos(string apiKey, string secretKey, string idEstacion, DateTime fecIni, DateTime fecFin)
            {
                string responseJson = string.Empty;
                double tsIni = Math.Round(General.convertirFechaToTSUnix(fecIni, false));
                double tsFin = Math.Round(General.convertirFechaToTSUnix(fecFin, false));
                double ts = Math.Round(General.convertirFechaToTSUnix(DateTime.Now.AddSeconds(-40), false));
                WeatherLink.EMAWL.DatoMeteorologico r = new DatoMeteorologico();

                responseJson = consumirServicio("historic/" + idEstacion + "?api-key=" + apiKey + "&t=" + ts.ToString() + "&start-timestamp=" + tsIni.ToString() + "&end-timestamp=" + tsFin.ToString() +
                                "&api-signature=" + General.ComputeHashHMACSHA256(
                                                                                    secretKey, "api-key" + apiKey + "end-timestamp" + tsFin.ToString() + "start-timestamp" + tsIni.ToString() + "station-id" + idEstacion + "t" + ts.ToString()
                                                                                    )
                                                );

                if (responseJson.Length > 0)
                {
                    r = Newtonsoft.Json.JsonConvert.DeserializeObject<WeatherLink.EMAWL.DatoMeteorologico>(responseJson);
                }
                return r;
            }
            public class DatoMeteorologico
            {
                public Sensor[] sensors { get; set; }
                public int generated_at { get; set; }
                public int station_id { get; set; }
            }

            public class Sensor
            {
                public int lsid { get; set; }
                public Datum[] data { get; set; }
                public int sensor_type { get; set; }
                public int data_structure_type { get; set; }
            }

            public class Datum
            {
                public float? wind_speed_avg { get; set; }
                public decimal? dew_point_hi_at { get; set; }
                public object supercap_volt_last { get; set; }
                public float? uv_dose { get; set; }
                public float? wind_chill_last { get; set; }
                public decimal? solar_rad_hi { get; set; }
                public object solar_volt_last { get; set; }
                public decimal? dew_point_lo_at { get; set; }
                public decimal? thsw_index_hi_at { get; set; }
                public float? dew_point_last { get; set; }
                public decimal? rain_size { get; set; }
                public float? thsw_index_lo { get; set; }
                public float? uv_index_hi { get; set; }
                public float? thsw_index_hi { get; set; }
                public decimal? thsw_index_lo_at { get; set; }
                public decimal? solar_rad_hi_at { get; set; }
                public float? heat_index_hi { get; set; }
                public decimal? arch_int { get; set; }
                public decimal? good_packets_streak { get; set; }
                public float? wind_run { get; set; }
                public decimal? rain_rate_hi_at { get; set; }
                public decimal? tx_id { get; set; }
                public float? temp_hi { get; set; }
                public float? temp_lo { get; set; }
                public decimal? wind_dir_of_prevail { get; set; }
                public float? thw_index_last { get; set; }
                public decimal? rain_rate_hi_clicks { get; set; }
                public float? et { get; set; }
                public decimal? rainfall_in { get; set; }
                public decimal? wind_chill_lo_at { get; set; }
                public decimal? rainfall_mm { get; set; }
                public float? wet_bulb_last { get; set; }
                public object trans_battery { get; set; }
                public decimal? rain_rate_hi_in { get; set; }
                public float? hum_lo { get; set; }
                public float? heat_index_last { get; set; }
                public float? hum_hi { get; set; }
                public decimal? heat_index_hi_at { get; set; }
                public decimal? rain_rate_hi_mm { get; set; }
                public decimal? rainfall_clicks { get; set; }
                public decimal? wet_bulb_hi_at { get; set; }
                public float? solar_rad_volt_last { get; set; }
                public decimal? wind_speed_hi { get; set; }
                public float? temp_last { get; set; }
                public float? temp_avg { get; set; }
                public decimal? trans_battery_flag { get; set; }
                public float? hum_last { get; set; }
                public float? wind_chill_lo { get; set; }
                public float? wet_bulb_hi { get; set; }
                public decimal? wind_speed_hi_at { get; set; }
                public decimal? reception { get; set; }
                public decimal? wet_bulb_lo_at { get; set; }
                public decimal? solar_rad_avg { get; set; }
                public decimal? error_packets { get; set; }
                public decimal? afc { get; set; }
                public float? cooling_degree_days { get; set; }
                public decimal? rssi { get; set; }
                public float? wet_bulb_lo { get; set; }
                public decimal? wind_speed_hi_dir { get; set; }
                public decimal? temp_lo_at { get; set; }
                public float? dew_point_hi { get; set; }
                public float? thw_index_lo { get; set; }
                public decimal? uv_index_hi_at { get; set; }
                public float? dew_point_lo { get; set; }
                public float? solar_energy { get; set; }
                public decimal? resynchs { get; set; }
                public decimal? temp_hi_at { get; set; }
                public float? thw_index_hi { get; set; }
                public decimal? hum_lo_at { get; set; }
                public decimal? thw_index_lo_at { get; set; }
                public decimal? thw_index_hi_at { get; set; }
                public float? thsw_index_last { get; set; }
                public decimal? hum_hi_at { get; set; }
                public float? uv_index_avg { get; set; }
                public float? uv_volt_last { get; set; }
                public float? heating_degree_days { get; set; }
                public int ts { get; set; }
                public decimal? temp_in_lo_at { get; set; }
                public float? temp_in_hi { get; set; }
                public decimal? temp_in_hi_at { get; set; }
                public float? hum_in_hi { get; set; }
                public float? temp_in_last { get; set; }
                public float? temp_in_lo { get; set; }
                public float? hum_in_lo { get; set; }
                public float? hum_in_last { get; set; }
                public float? dew_point_in { get; set; }
                public decimal? hum_in_lo_at { get; set; }
                public float? heat_index_in { get; set; }
                public decimal? hum_in_hi_at { get; set; }
                public decimal? battery_voltage { get; set; }
                public object wifi_rssi { get; set; }
                public object network_error { get; set; }
                public string ip_v4_gateway { get; set; }
                public object bluetooth_version { get; set; }
                public object bgn { get; set; }
                public decimal? firmware_version { get; set; }
                public decimal? local_api_queries { get; set; }
                public decimal? rx_bytes { get; set; }
                public decimal? health_version { get; set; }
                public decimal? radio_version { get; set; }
                public decimal? ip_address_type { get; set; }
                public decimal? link_uptime { get; set; }
                public decimal? input_voltage { get; set; }
                public decimal? tx_bytes { get; set; }
                public string ip_v4_netmask { get; set; }
                public decimal? rapid_records_sent { get; set; }
                public decimal? uptime { get; set; }
                public decimal? touchpad_wakeups { get; set; }
                public string ip_v4_address { get; set; }
                public decimal? bootloader_version { get; set; }
                public decimal? espressif_version { get; set; }
                public object dns_type_used { get; set; }
                public decimal? network_type { get; set; }
                public float? bar_absolute { get; set; }
                public decimal? bar_hi_at { get; set; }
                public float? bar_sea_level { get; set; }
                public float? bar_lo { get; set; }
                public float? bar_hi { get; set; }
                public decimal? bar_lo_at { get; set; }
                /// <summary>
                /// Campos agreagados manualmente, no todas las estaciones tienen la misma salida
                /// </summary>
                public float? hum_out { get; set; }
                public float? temp_out { get; set; }
                public float? temp_out_lo { get; set; }
                public float? temp_out_hi { get; set; }

            }
        }
        #endregion
    }
}