using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class Wiseconn
    {
        public string id { get; set; }
        public int farmId { get; set; }
        public int? zoneId { get; set; }
        public string name { get; set; }
        public float? lastData { get; set; }
        public DateTime? lastDataDate { get; set; }
        public object monitoringTime { get; set; }
        public string brand { get; set; }
        public int nodeId { get; set; }
        public Physicalconnection physicalConnection { get; set; }
        public string sensorType { get; set; }
        public DateTime createdAt { get; set; }
        public string unit { get; set; }
        public string sensorDepth { get; set; }
        public string depthUnit { get; set; }
        public int fieldCapacity { get; set; }
        public float readilyAvailableMoisture { get; set; }
        public string soilMostureSensorType { get; set; }


        public class Physicalconnection
        {
            public int expansionPort { get; set; }
            public string expansionBoard { get; set; }
            public int nodePort { get; set; }
        }

        public static void txCrearArchivo(int periodicidad)
        {
            List<EMA> lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "WISECONN");
            lEma = lEma.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
            string filePath = ParGeneral.txTraerPathPorPeriodicidad(periodicidad);
            string fileName = String.Empty;

            foreach (EMA e in lEma)
            {

                
                //if (periodicidad != 60)//PHA20220718: Miguel indica que Wiseconn no debe generar archivos cada 30 mins
                if (periodicidad == 15) 
                {
                    //fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", DateTime.Now) + ".csv";
                    fileName = "EMA<nnn>h<yyyyMMdd>.csv";
                    fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    crearArchivoNoHorario(filePath, fileName, e);
                }
                else if (periodicidad == 60)
                {
                    //fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", DateTime.Now) + ".csv";
                    //fileName = "EMA<nnn>h<yyyyMMdd>.csv";
                    //fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    //crearArchivoNoHorario(filePath, fileName, e);
                    ////////////
                    fileName = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", DateTime.Now) + ".csv";
                    fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    crearArchivoHorario(filePath, fileName, e);
                }
            }
        }
        private static void crearArchivoNoHorario(string filePath, string fileName, EMA e)
        {
            string ln = string.Empty;
            string contentFile = string.Empty;
            StringBuilder sb = new StringBuilder();
            //List<Zone.Measures> datosEma = Zone.traerDatosMeteorologicos(e.idEstacion, e.idZone.ToString());
            List<Measure.General> lMeasureGeneral = Zone.traerDatosMeteorologicos(e.idEstacion, e.idZone.ToString());
            if (lMeasureGeneral.Count > 0)
            {
                var query = lMeasureGeneral.GroupBy(c => new { FARM = c.farm, TIME = c.time })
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
                foreach (var o in query)//Siempre es 1 registro
                {
                    fileName = fileName.Replace("<yyyyMMdd>", string.Format("{0:yyyyMMdd}", o.FechaTiempo));
                }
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
                    //Log.agregarEvento("Wiseconn: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() + "; lastDataDate="
                    //    + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.Where(o => o.sensorType == "Wind Velocity").Select(o => o.lastDataDate).ToList()[0]), "x", "Wiseconn.crearArchivoNoHorario");
                    //ln = string.Empty;
                    //ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.Where(o => o.sensorType == "Wind Velocity").Select(o => o.lastDataDate).ToList()[0]);
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Wind Velocity").Select(o => o.lastData).ToList()[0]).Replace(",", ".");
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Solar Radiation").Select(o => o.lastData).ToList()[0]).Replace(",", ".");
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Rain").Select(o => o.lastData).ToList()[0], 1).Replace(",", ".");
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Humidity").Select(o => o.lastData).ToList()[0]).Replace(",", ".");
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Temperature").Select(o => o.lastData).ToList()[0]).Replace(",", ".");
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Temperature").Select(o => o.lastData).ToList()[0]).Replace(",", ".");
                    //ln += "\",\"" + String.Format("{0:0.0}", datosEma.Where(o => o.sensorType == "Temperature").Select(o => o.lastData).ToList()[0]).Replace(",", ".");
                    foreach (var o in query)
                    {
                        Log.agregarEvento("Wiseconn: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() + "; lastDataDate="
                        + string.Format("{0:dd/MM/yyyy HH:mm:ss}", o.FechaTiempo) + "; validada= " + string.Format("{0:dd/MM/yyyy HH:mm:ss}", o.FechaTiempo), "x", "Wiseconn.crearArchivoNoHorario");
                        ln = string.Empty;
                        if (o.FechaTiempo.Hour + o.FechaTiempo.Minute > 0)
                        {
                            ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", o.FechaTiempo);
                            ln += "\",\"" + String.Format("{0:0.0}", o.VELOC_VIENTO).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", o.RAD_SOLAR).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", o.LLUVIA).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", o.HUMEDAD).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", o.TEMPERATURA).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", o.TEMPERATURA).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", o.TEMPERATURA).Replace(",", ".");
                            ln += "\"";
                            if (!contentFile.Contains(ln))
                            {
                                sb.Append(ln + "\r\n");
                            }
                        }
                    }
                    if (sb.ToString().Length > 0) sw.Write(sb.ToString());
                }
            }
        }
        private static void crearArchivoHorario(string filePath, string fileName, EMA e)
        {
            Log.agregarEvento("Wiseconn: idEstacionGeneracionArchivoSalida=" + e.idEstacionGeneracionArchivoSalida + "->INICIA HORARIO", "x", "Wiseconn.crearArchivoHorario");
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
            List<EstrucArchivoSalida> datosEma = EMA.traerDatosMeteorologicosHorario(int.Parse(e.idEstacionGeneracionArchivoSalida), fecProceso, 15, ref ultimaFechaHoraProcesadaAux);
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
                    Log.agregarEvento("Wiseconn: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() + "; lastDataDate="
                    + string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.Max(o => o.fechaTiempo)), "x", "Wiseconn.crearArchivoHorario");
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
            ControlArchivoHorario cAH = new ControlArchivoHorario();
            cAH.fechaProceso = fecProceso;
            cAH.idEstacionGeneracionArchivoSalida = int.Parse(e.idEstacionGeneracionArchivoSalida);
            cAH.ultimaFechaHoraProcesada = ultimaFechaHoraProcesadaAux; //datosEma.Max(o => o.fechaTiempo);
            cAH.txGuardar();
            Log.agregarEvento("Wiseconn: idEstacionGeneracionArchivoSalida=" + e.idEstacionGeneracionArchivoSalida + "->TERMINA HORARIO", "x", "Wiseconn.crearArchivoHorario");
        }
    }
}
