using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Globalization;
using System.Security.Cryptography;
using System.IO;

namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class FieldClimate
    {
        private static async Task<string> consumirServicio(string publicKey, string privateKey, string pathService)
        {
            string responseJson = string.Empty;
            var httpHandler = new MetosHttpHandler(new HttpClientHandler());
            httpHandler.PublicKey = publicKey; // API key should be passed as parameter
            httpHandler.PrivateKey = privateKey; // API key should be passed as parameter
            List<ParAPI> data = ParAPI.txTraer("FIELDCLIMATE");
            if (data.Count == 0) throw new Exception("API FieldClimate no parametrizado");
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            httpHandler.ApiUri = new Uri(data[0].IPoURL);

            var httpClient = new HttpClient(httpHandler) { BaseAddress = httpHandler.ApiUri };
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var response = await httpClient.GetAsync(pathService);//"/user/stations"

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                responseJson = await response.Content.ReadAsStringAsync();

            }
            return responseJson;
            //Console.WriteLine("Status {0}:{1} \n", response.StatusCode, await response.Content.ReadAsStringAsync());
        }
        public static void txCrearArchivo(int periodicidad, List<string> lIdEstacion)
        {
            string fun = "Inguz.BL.AgroclimaticoIntegracion.FieldClimate.txCrearArchivo";
            try
            {
                List<EMA> lEma = new List<EMA>();
                if (lIdEstacion.Count == 0) lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, "FIELDCLIMATE");
                lEma = lEma.Where(o => (o.idZone != "0") && (o.estado == 1)).ToList();
                string filePath = ParGeneral.txTraerPathPorPeriodicidad(periodicidad);
                string fileName = String.Empty;
                DateTime fecArchivo = DateTime.Now;
                if (int.Parse(fecArchivo.ToString("HHmm")) < 100)
                {
                    fecArchivo = fecArchivo.AddDays(-1);
                }
                foreach (EMA e in lEma)
                {
                    if (periodicidad == 60)
                    {
                        fileName = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", fecArchivo) + ".csv";
                        fileName = fileName.Replace("<nnn>", e.idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                        crearArchivoHorario(filePath, fileName, e);
                    }
                }
            }
            catch (Exception ex)
            {
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", fun);
            }
        }
        public static async void crearArchivoHorario(string filePath, string fileName, EMA e)
        {
            Log.agregarEvento("FieldClimate: idEstacionGeneracionArchivoSalida=" + e.idEstacionGeneracionArchivoSalida + "->INICIA HORARIO", "x", "FieldClimate.crearArchivoHorario");
            string fun = "Inguz.BL.AgroclimaticoIntegracion.FieldClimate.crearArchivoHorario";
            try
            {
                string responseJson = string.Empty;
                string ln = string.Empty;
                string contentFile = string.Empty;
                StringBuilder sb = new StringBuilder();
                DateTime fecTiempo;
                //////
                responseJson = await consumirServicio(e.apiKey, e.privateApiKey, "/data/" + e.idEstacion + "/raw/last/1h");

                Last.Rootobject r = Newtonsoft.Json.JsonConvert.DeserializeObject<Last.Rootobject>(responseJson);
                Log.agregarEvento("FieldClimate: idEstacion=" + e.idEstacion + "->responseJson===>" + responseJson + ";last/1h",
                    "x", "FieldClimate.crearArchivoHorario");
                if (r == null)
                {
                    Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento("No es obtuvo datos del WS para " + e.idEstacionGeneracionArchivoSalida +
                        "; API WS=" + e.idAPI +
                        "; API KEY=" + e.apiKey +
                        "; PRIVATE API KEY=" + e.privateApiKey, "x", "Inguz.BL.AgroclimaticoIntegracion.FieldClimate.crearArchivoHorario");
                }
                else
                {
                    int rowIndex = r.dates.Length - 1;

                    if (File.Exists(filePath + fileName))
                    {
                        contentFile = File.ReadAllText(filePath + fileName);
                        //R Solar no viene el MAX
                        if (contentFile.Length == 0)
                        {
                            ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MED)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                            sb.Append(ln + "\r\n");
                        }
                    }
                    else
                    {
                        ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MED)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                        sb.Append(ln + "\r\n");
                    }
                    while (rowIndex > 0)
                    {
                        using (StreamWriter sw = new StreamWriter(filePath + fileName, true, System.Text.Encoding.Default))
                        {
                            //Log.agregarEvento("FieldClimate: idEstacion=" + e.idEstacion + "-idZone=" + e.idZone.ToString() + "; lastDataDate="
                            //+ string.Format("{0:dd/MM/yyyy HH:mm:ss}", datosEma.Max(o => o.fechaTiempo)), "x", "Wiseconn.crearArchivoHorario");
                            ln = string.Empty;
                            string[] arrDateTime = r.dates[rowIndex].ToString().Split(' ');
                            string[] arrDate = arrDateTime[0].ToString().Replace("-", "/").Split('/');
                            string[] arrTime = arrDateTime[1].ToString().Split(':');
                            fecTiempo = new DateTime(int.Parse(arrDate[0]), int.Parse(arrDate[1]), int.Parse(arrDate[2]), int.Parse(arrTime[0]), int.Parse(arrTime[1]), int.Parse(arrTime[2]));
                            if (fecTiempo.Minute == 0)
                            {
                                ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", fecTiempo);//datosEma.Max(o => o.fechaTiempo));
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Wind speed max" && o.unit.ToString() == "m/s").Select(o => o.values.max[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    try
                                    {
                                        ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Wind speed max" && o.unit.ToString() == "km/h").Select(o => o.values.max[rowIndex] / 3.6).ToList()[0]).Replace(",", ".");
                                    }
                                    catch (Exception ex2)
                                    {
                                        ln += "\",\"" + "0.0";
                                        Log.agregarEvento("Estacion " + e.idEstacion + "-Wind%: " + ex2.ToString(), "x", "txCrearArchivoPorRangoFecha");
                                    }
                                }
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Solar radiation").Select(o => o.values.avg[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + e.idEstacion + "-Solar radiation: " + ex.ToString(), "x", fun);
                                }
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Precipitation").Select(o => o.values.sum[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + e.idEstacion + "-Precipitation: " + ex.ToString(), "x", fun);
                                }
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Relative humidity").Select(o => o.values.avg[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + e.idEstacion + "-HC Relative humidity: " + ex.ToString(), "x", fun);
                                }
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Air temperature").Select(o => o.values.min[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + e.idEstacion + "-HC Air temperature MIN: " + ex.ToString(), "x", fun);
                                }
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Air temperature").Select(o => o.values.avg[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + e.idEstacion + "HC Air temperature AVG: " + ex.ToString(), "x", fun);
                                }
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Air temperature").Select(o => o.values.max[rowIndex]).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + e.idEstacion + "HC Air temperature MAX: " + ex.ToString(), "x", fun);
                                }
                                ln += "\",\"" + "*";
                                ln += "\"";
                                if (!contentFile.Contains(ln))
                                {
                                    sb.Append(ln + "\r\n");
                                    sw.Write(sb.ToString());
                                }
                                rowIndex = 0;//salir While
                            }
                            else
                            {
                                rowIndex--;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inguz.BL.AgroclimaticoIntegracion.Log.agregarEvento(ex.ToString(), "x", fun);
            }
            Log.agregarEvento("FieldClimate: idEstacionGeneracionArchivoSalida=" + e.idEstacionGeneracionArchivoSalida + "->TERMINA HORARIO", "x", "FieldClimate.crearArchivoHorario");
        }
        public static async Task<List<string>> txCrearArchivoPorRangoFecha(List<string> lIdEstacion, DateTime fecProcesoIni, DateTime fecProcesoFin)
        {
            string ln = string.Empty;
            string contentFile = string.Empty;
            StringBuilder sb = new StringBuilder();
            DateTime fecTiempo;

            string responseJson = string.Empty;
            List<string> lfilesGenerados = new List<string>();
            List<EMA> lEMA = new List<EMA>();
            string filePath = ParGeneral.txTraerPathPorPeriodicidad(60);
            string fileName = String.Empty;
            //----
            List<DateTime> lFechas = new List<DateTime>();
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            int gmt = int.Parse(System.Configuration.ConfigurationManager.AppSettings.Get("GMT"));

            for (int i = 0; i < lIdEstacion.Count; i++)
            {
                lEMA = EMA.txTraer(lIdEstacion[i], string.Empty, "FIELDCLIMATE");
                var unixFecProcesoIni = (fecProcesoIni.AddHours(gmt).ToUniversalTime() - epoch).TotalSeconds;
                var unixFecProcesoFin = (fecProcesoFin.AddHours(gmt).ToUniversalTime() - epoch).TotalSeconds;
                responseJson = await consumirServicio(lEMA[0].apiKey, lEMA[0].privateApiKey, "/data/" + lIdEstacion[i] + "/hourly/from/" + unixFecProcesoIni + "/to/" + unixFecProcesoFin);

                Last.Rootobject r = Newtonsoft.Json.JsonConvert.DeserializeObject<Last.Rootobject>(responseJson);
                Log.agregarEvento("FieldClimate: idEstacion=" + lIdEstacion[i] + "->responseJson===>" + responseJson + "; unixFecProcesoIni=" + unixFecProcesoIni + "; unixFecProcesoFin=" + unixFecProcesoFin,
                    "x", "FieldClimate.txCrearArchivoPorRangoFecha");
                for (int iWS = 0; iWS < r.dates.Length; iWS++)
                {
                    string[] arrDateTime = r.dates[iWS].ToString().Split(' ');
                    string[] arrDate = arrDateTime[0].ToString().Replace("-", "/").Split('/');
                    string[] arrTime = arrDateTime[1].ToString().Split(':');
                    lFechas.Add(new DateTime(int.Parse(arrDate[0]), int.Parse(arrDate[1]), int.Parse(arrDate[2]), 0, 0, 0));
                    lFechas = lFechas.Distinct().ToList();
                }
                for (int iFecha = 0; iFecha < lFechas.Count; iFecha++)
                {
                    fileName = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", lFechas[iFecha]) + ".csv";
                    fileName = fileName.Replace("<nnn>", lEMA[0].idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                    if (File.Exists(filePath + fileName))
                    {
                        File.Delete(filePath + fileName);
                    }
                }
                for (int iWS = 0; iWS < r.dates.Length; iWS++)
                {
                    sb = new StringBuilder();
                    string[] arrDateTime = r.dates[iWS].ToString().Split(' ');
                    string[] arrDate = arrDateTime[0].ToString().Replace("-", "/").Split('/');
                    string[] arrTime = arrDateTime[1].ToString().Split(':');
                    fecTiempo = new DateTime(int.Parse(arrDate[0]), int.Parse(arrDate[1]), int.Parse(arrDate[2]), int.Parse(arrTime[0]), int.Parse(arrTime[1]), int.Parse(arrTime[2]));
                    if (fecTiempo.Minute == 0)
                    {
                        DateTime fecArchivo = fecTiempo;
                        if (int.Parse(fecArchivo.ToString("HHmm")) < 100)
                        {
                            fecArchivo = fecArchivo.AddDays(-1);
                        }
                        fileName = "EMA<nnn>-" + string.Format("{0:yyyyMMdd}", fecArchivo) + ".csv";
                        fileName = fileName.Replace("<nnn>", lEMA[0].idEstacionGeneracionArchivoSalida.PadLeft(3, '0'));
                        if (File.Exists(filePath + fileName))
                        {
                            contentFile = File.ReadAllText(filePath + fileName);
                            //R Solar no viene el MAX
                            if (contentFile.Length == 0)
                            {
                                ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MED)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                                sb.Append(ln + "\r\n");
                            }
                        }
                        else
                        {
                            ln = "\"Fecha Tiempo\",\"Vel. Viento (MAX)\",\"R. Solar (MED)\",\"Precipitacion (SUM)\",\"H.Relativa(MED)\",\"Temp. (MIN)\",\"Temp. (MED)\",\"Temp. (MAX)\",\"ETo\"";
                            sb.Append(ln + "\r\n");
                            lfilesGenerados.Add(filePath + fileName);
                        }
                        using (StreamWriter sw = new StreamWriter(filePath + fileName, true, System.Text.Encoding.Default))
                        {
                            ln = string.Empty;
                            ln = "\"" + string.Format("{0:dd/MM/yyyy HH:mm:ss}", fecTiempo);//datosEma.Max(o => o.fechaTiempo));
                            try
                            {
                                ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Wind speed max" && o.unit.ToString() == "m/s").Select(o => o.values.max[iWS]).ToList()[0]).Replace(",", ".");
                            }
                            catch (Exception ex)
                            {
                                try
                                {
                                    ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Wind speed max" && o.unit.ToString() == "km/h").Select(o => o.values.max[iWS] / 3.6).ToList()[0]).Replace(",", ".");
                                }
                                catch (Exception ex2)
                                {
                                    ln += "\",\"" + "0.0";
                                    Log.agregarEvento("Estacion " + lIdEstacion[i] + "-Wind%: " + ex2.ToString(), "x", "txCrearArchivoPorRangoFecha");
                                }
                            }
                            ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Solar radiation").Select(o => o.values.avg[iWS]).ToList()[0]).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "Precipitation").Select(o => o.values.sum[iWS]).ToList()[0]).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Relative humidity").Select(o => o.values.avg[iWS]).ToList()[0]).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Air temperature").Select(o => o.values.min[iWS]).ToList()[0]).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Air temperature").Select(o => o.values.avg[iWS]).ToList()[0]).Replace(",", ".");
                            ln += "\",\"" + String.Format("{0:0.0}", r.data.Where(o => o.name_original == "HC Air temperature").Select(o => o.values.max[iWS]).ToList()[0]).Replace(",", ".");

                            ln += "\",\"" + "*";
                            ln += "\"";
                            if (!contentFile.Contains(ln))
                            {
                                sb.Append(ln + "\r\n");
                                sw.Write(sb.ToString());
                            }
                        }
                    }
                }
            }
            return lfilesGenerados;
        }
        public static async Task<List<Stations.Class1>> traerEstaciones(string publicKey, string privateKey)
        {
            string responseJson = string.Empty;
            responseJson = await consumirServicio(publicKey, privateKey, "/user/stations");
            List<Stations.Class1> r = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Stations.Class1>>(responseJson);
            return r;
        }
        public class MetosHttpHandler : DelegatingHandler
        {
            private static readonly CultureInfo _enUsCulture = new CultureInfo("en-us");
            private static readonly Uri _apiBaseAddress = new Uri("https://api.fieldclimate.com/v2");

            /// <summary>
            /// FieldClimate account: public HMAC key to access METOS station data and services 
            /// </summary>
            public string PublicKey { get; set; }

            /// <summary>
            /// FieldClimate account: private HMAC key to access METOS station data and services 
            /// </summary>
            public string PrivateKey { get; set; }

            /// <summary>
            /// Defaults to https://api.fieldclimate.com/v2
            /// </summary>
            public Uri ApiUri { get; set; }

            /// <summary>
            /// Default initialization
            /// </summary>
            /// <param name="handler"></param>
            public MetosHttpHandler(HttpMessageHandler handler)
            {
                base.InnerHandler = handler;
                ApiUri = _apiBaseAddress;
            }

            /// <summary>
            /// Provides custom HTTP header modification
            /// </summary>
            /// <param name="request"></param>
            /// <param name="cancellationToken"></param>
            /// <returns></returns>
            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                HttpResponseMessage response = null;

                // recover missing version part (e.g. /v1)
                var requestRoute = request.RequestUri.AbsolutePath;
                string combinedPath = ApiUri.AbsolutePath + requestRoute;
                request.RequestUri = new Uri(ApiUri, combinedPath);
                // adjust HTTP authorization header
                var requestHttpMethod = request.Method.Method;
                var date = DateTimeOffset.UtcNow;
                request.Headers.Date = date;
                var requestTimeStamp = date.ToString("ddd, dd MMM yyyy HH:mm:ss 'GMT'", _enUsCulture);
                var signatureRawData = $"{requestHttpMethod}{requestRoute}{requestTimeStamp}{PublicKey}";
                var privateKeyByteArray = Encoding.UTF8.GetBytes(PrivateKey);
                var signature = Encoding.UTF8.GetBytes(signatureRawData);
                using (var hmac = new HMACSHA256(privateKeyByteArray))
                {
                    var signatureBytes = hmac.ComputeHash(signature);
                    var requestSignatureString = ByteArrayToString(signatureBytes);
                    request.Headers.Authorization = new AuthenticationHeaderValue("hmac",
                        $"{PublicKey}:{requestSignatureString}");
                }

                response = await base.SendAsync(request, cancellationToken);
                return response;
            }

            /// <summary>
            /// Helper function to produce a hex string
            /// </summary>
            /// <param name="ba"></param>
            /// <returns></returns>
            private static string ByteArrayToString(IReadOnlyCollection<byte> ba)
            {
                var hex = new StringBuilder(ba.Count * 2);
                foreach (var b in ba)
                    hex.AppendFormat("{0:x2}", b);
                return hex.ToString();
            }
        }

        public class Last
        {
            public class Rootobject
            {
                public string[] dates { get; set; }
                public Datum[] data { get; set; }
            }

            public class Datum
            {
                public string name { get; set; }
                public string name_original { get; set; }
                public string type { get; set; }
                public int decimals { get; set; }
                public object unit { get; set; }
                public int ch { get; set; }
                public int code { get; set; }
                public int group { get; set; }
                public string serial { get; set; }
                public string mac { get; set; }
                public string registered { get; set; }
                public Vals vals { get; set; }
                public string[] aggr { get; set; }
                public Values values { get; set; }
                public string model { get; set; }
            }

            public class Vals
            {
            }

            public class Values
            {
                public object[] avg { get; set; }
                public float[] sum { get; set; }
                public float?[] max { get; set; }
                public float[] last { get; set; }
                public float[] time { get; set; }
                public float?[] min { get; set; }
                public object[] result { get; set; }
            }
        }

        public class Stations
        {
            public class Class1
            {
                public Name name { get; set; }
                public string rights { get; set; }
                public Info info { get; set; }
                public Dates dates { get; set; }
                public Config config { get; set; }
                public Position position { get; set; }
                public Metadata metadata { get; set; }
                public Meta meta { get; set; }
                public string metaUnits { get; set; }
                public Networking networking { get; set; }
                public Warnings warnings { get; set; }
                public Flags flags { get; set; }
                public object licenses { get; set; }
            }

            public class Name
            {
                public string original { get; set; }
                public string custom { get; set; }
            }

            public class Info
            {
                public int device_id { get; set; }
                public string device_name { get; set; }
                public string uid { get; set; }
                public string firmware { get; set; }
                public string hardware { get; set; }
                public string programmed { get; set; }
                public string description { get; set; }
                public int apn_table { get; set; }
                public string device_product_key { get; set; }
            }

            public class Dates
            {
                public string min_date { get; set; }
                public string max_date { get; set; }
                public string created_at { get; set; }
                public string last_communication { get; set; }
            }

            public class Config
            {
                public int timezone_offset { get; set; }
                public bool dst { get; set; }
                public float precision_reduction { get; set; }
                public int scheduler { get; set; }
                public string schedulerOld { get; set; }
                public int fixed_transfer_interval { get; set; }
                public int rain_monitor { get; set; }
                public int water_level_monitor { get; set; }
                public int data_interval { get; set; }
                public int activity_mode { get; set; }
                public string emergency_sms_number { get; set; }
                public int measuring_interval { get; set; }
                public int logging_interval { get; set; }
                public object x_min_transfer_interval { get; set; }
                public Frost_Monitoring frost_monitoring { get; set; }
                public Sensor_Settings sensor_settings { get; set; }
            }

            public class Frost_Monitoring
            {
                public bool enabled { get; set; }
                public int threshold { get; set; }
                public int interval { get; set; }
                public int sensor_code { get; set; }
                public int sensor_channel { get; set; }
            }

            public class Sensor_Settings
            {
                public string _4 { get; set; }
                public string _5 { get; set; }
            }

            public class Position
            {
                public Geo geo { get; set; }
                public float altitude { get; set; }
                public string timezoneCode { get; set; }
                public float hdop { get; set; }
                public int measure_time { get; set; }
            }

            public class Geo
            {
                public float[] coordinates { get; set; }
                public string type { get; set; }
            }

            public class Metadata
            {
                public string last_battery { get; set; }
            }

            public class Meta
            {
                public int time { get; set; }
                public float solarRadiation { get; set; }
                public int battery { get; set; }
                public int lw { get; set; }
                public float airTemp { get; set; }
                public float rh { get; set; }
                public float volumetricAverage { get; set; }
                public float tensiometricAverage { get; set; }
                public Rain7d rain7d { get; set; }
                public Rain48h rain48h { get; set; }
                public Rain24h rain24h { get; set; }
                public int solarPanel { get; set; }
                public float soilTemp { get; set; }
            }

            public class Rain7d
            {
                public float[] vals { get; set; }
                public float sum { get; set; }
            }

            public class Rain48h
            {
                public float[] vals { get; set; }
                public float sum { get; set; }
            }

            public class Rain24h
            {
                public float[] vals { get; set; }
                public float sum { get; set; }
            }

            public class Networking
            {
                public string type { get; set; }
                public string mnc { get; set; }
                public string mcc { get; set; }
                public string mcc_sim { get; set; }
                public string mnc_sim { get; set; }
                public string apn { get; set; }
                public string username { get; set; }
                public string password { get; set; }
                public bool roaming { get; set; }
                public string provider { get; set; }
                public string provider_sim { get; set; }
                public string country { get; set; }
                public string usernme { get; set; }
                public string simid { get; set; }
                public string rssi_pct { get; set; }
                public string imei { get; set; }
                public Modem modem { get; set; }
            }

            public class Modem
            {
                public string brand { get; set; }
                public string type { get; set; }
                public string fwversion { get; set; }
                public string sn { get; set; }
            }

            public class Warnings
            {
                public string[] sensors { get; set; }
                public Sms_Numbers[] sms_numbers { get; set; }
            }

            public class Sms_Numbers
            {
                public string num { get; set; }
                public string name { get; set; }
                public bool active { get; set; }
            }

            public class Flags
            {
                public bool imeteopro { get; set; }
            }


        }
    }
}

