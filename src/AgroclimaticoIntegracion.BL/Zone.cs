using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class Zone
    {
        public int id { get; set; }
        public string name { get; set; }
        //public string description { get; set; }
        //public string latitude { get; set; }
        //public string longitude { get; set; }
        //public string[] type { get; set; }
        //public int farmId { get; set; }
        //public int pumpSystemId { get; set; }
        //public string kc { get; set; }
        //public int theoreticalFlow { get; set; }
        //public string unitTheoreticalFlow { get; set; }
        //public int efficiency { get; set; }
        //public int humidityRetention { get; set; }
        //public int max { get; set; }
        //public int min { get; set; }
        //public int criticalPoint1 { get; set; }
        //public int criticalPoint2 { get; set; }
        //public string BFPressureId { get; set; }
        //public string AFPressureId { get; set; }
        //public Metadata metadata { get; set; }
        //public bool onlyMonitoring { get; set; }
        //public int area { get; set; }
        //public string areaUnit { get; set; }
        //public bool allowPumpSelection { get; set; }
        //public int[] pumpIds { get; set; }
        //public int[] predefinedPumps { get; set; }
        //public Polygon polygon { get; set; }
        public static string traerGlsZone(string idEstacion, string idZone, string apiKey, string idAPI)
        {
            List<Zone> lZone = ParZones.txTraer(idEstacion, idZone, apiKey, idAPI);
            string glosa = string.Empty;
            if (lZone.Count > 0)
            {
                glosa = idZone + " - " + lZone[0].name;
            }
            return glosa;
        }
        //public static List<Zone.Measures> traerDatosMeteorologicos(string idEstacion, string idZone)
        public static List<Measure.General> traerDatosMeteorologicos(string idEstacion, string idZone)
        {
            List<Measure.General> lMeasureGeneral = new List<Measure.General>();
            List<ParAPI> listR = ParAPI.txTraer("WISECONN");
            if (listR.Count == 0) throw new Exception("Configuración inexistente para API");
            List<EMA> lEma = EMA.txTraer(idEstacion, string.Empty, "WISECONN");
            List<Zone.Measures> lMeasures = new List<Measures>();

            string responseBody = String.Empty;
            var url = listR[0].IPoURL + "/zones/" + idZone + "/measures";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.PreAuthenticate = true;
            request.Headers.Add("api_key", lEma[0].apiKey);
            try
            {
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null) throw new Exception("Error al leer Respuesta Json");
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                            responseBody = objReader.ReadToEnd();
                            lMeasures = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Zone.Measures>>(responseBody);
                        }
                    }
                }

                Measure.General general = new Measure.General();
                general.farm = int.Parse(idEstacion);
                general.glsSensor = "VELOC_VIENTO";
                general.time = lMeasures.Where(o => o.sensorType == "Wind Velocity").Select(o => o.lastDataDate).ToList()[0];
                general.value = lMeasures.Where(o => o.sensorType == "Wind Velocity").Select(o => o.lastData).ToList()[0];
                lMeasureGeneral.Add(general);

                general = new Measure.General();
                general.farm = int.Parse(idEstacion);
                general.glsSensor = "RAD_SOLAR";
                general.time = lMeasures.Where(o => o.sensorType == "Solar Radiation").Select(o => o.lastDataDate).ToList()[0];
                general.value = lMeasures.Where(o => o.sensorType == "Solar Radiation").Select(o => o.lastData).ToList()[0];
                lMeasureGeneral.Add(general);

                general = new Measure.General();
                general.farm = int.Parse(idEstacion);
                general.glsSensor = "LLUVIA";
                general.time = lMeasures.Where(o => o.sensorType == "Rain").Select(o => o.lastDataDate).ToList()[0];
                general.value = lMeasures.Where(o => o.sensorType == "Rain").Select(o => o.lastData).ToList()[0];
                lMeasureGeneral.Add(general);

                general = new Measure.General();
                general.farm = int.Parse(idEstacion);
                general.glsSensor = "HUMEDAD";
                general.time = lMeasures.Where(o => o.sensorType == "Humidity").Select(o => o.lastDataDate).ToList()[0];
                general.value = lMeasures.Where(o => o.sensorType == "Humidity").Select(o => o.lastData).ToList()[0];
                lMeasureGeneral.Add(general);

                general = new Measure.General();
                general.farm = int.Parse(idEstacion);
                general.glsSensor = "TEMPERATURA";
                general.time = lMeasures.Where(o => o.sensorType == "Temperature").Select(o => o.lastDataDate).ToList()[0];
                general.value = lMeasures.Where(o => o.sensorType == "Temperature").Select(o => o.lastData).ToList()[0];
                lMeasureGeneral.Add(general);


            }
            catch (Exception e)
            {
                Log.agregarEvento("WISECONN idEstacion=" + idEstacion + "===>" + e.ToString() + "; JSON===>" + responseBody, "x", "Inguz.BL.AgroclimaticoIntegracion.Zone.traerDatosMeteorologicos");
            }
            return lMeasureGeneral;
        }
        public class Measures
        {
            public string id { get; set; }
            public int farmId { get; set; }
            public int zoneId { get; set; }
            //public string name { get; set; }
            //public string unit { get; set; }
            public float lastData { get; set; }
            public DateTime lastDataDate { get; set; }
            //public int monitoringTime { get; set; }
            //public string brand { get; set; }
            //public int nodeId { get; set; }
            //public Physicalconnection physicalConnection { get; set; }
            public string sensorType { get; set; }
            //public DateTime createdAt { get; set; }
            //public class Physicalconnection
            //{
            //    public int expansionPort { get; set; }
            //    public string expansionBoard { get; set; }
            //    public int nodePort { get; set; }
            //}


        }
    }

    public class Metadata
    {
    }

    public class Polygon
    {
        public Path[] path { get; set; }
        public Bounds bounds { get; set; }
    }

    public class Bounds
    {
        public Southwest southWest { get; set; }
        public Northeast northEast { get; set; }
    }

    public class Southwest
    {
        public int lat { get; set; }
        public int lng { get; set; }
    }

    public class Northeast
    {
        public int lat { get; set; }
        public int lng { get; set; }
    }

    public class Path
    {
        public int lat { get; set; }
        public int lng { get; set; }
    }
    
}
