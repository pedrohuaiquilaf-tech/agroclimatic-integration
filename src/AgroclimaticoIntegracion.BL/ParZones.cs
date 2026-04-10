using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ParZones
    {
        public static List<Zone> txTraer(string idEstacion, string idZone, string apiKey, string idAPI)
        {
            List<Zone> lZone = new List<Zone>();
            string auxApiKey = string.Empty;
            if (idAPI == "WISECONN")
            {
                List<ParAPI> listR = ParAPI.txTraer(idAPI);
                if (listR.Count == 0) throw new Exception("Configuración inexistente para API");
                List<EMA> lEMA = EMA.txTraer(idEstacion, String.Empty, idAPI);
                if (lEMA.Count == 0)//Creación de EMA
                {
                    if (apiKey.Trim().Length == 0)
                    {
                        throw new Exception("API Key no informada");
                    }
                    else
                    {
                        auxApiKey = apiKey;
                    }
                }
                else
                {
                    auxApiKey = lEMA[0].apiKey;
                }
                if (auxApiKey.Trim().Length > 0)
                {
                    var url = listR[0].IPoURL + "/farms/" + idEstacion + "/zones";
                    var request = (HttpWebRequest)WebRequest.Create(url);
                    request.Method = "GET";
                    request.ContentType = "application/json";
                    request.Accept = "application/json";
                    request.PreAuthenticate = true;
                    request.Headers.Add("api_key", auxApiKey);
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
                                    lZone = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Zone>>(responseBody);
                                    if (idZone.Trim().Length > 0)
                                    {
                                        lZone = lZone.Where(o => o.id == int.Parse(idZone)).ToList();
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                        throw;
                    }
                }
            }
            return lZone;

        }
    }
}
