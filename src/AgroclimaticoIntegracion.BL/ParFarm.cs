using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ParFarm
    {
        public static List<Farm> txTraer(string apiKey)
        {
            List<Farm> lFarm = new List<Farm>();
            if (apiKey.Length > 0)
            {
                List<ParAPI> listR = ParAPI.txTraer("WISECONN");
                if (listR.Count == 0) throw new Exception("Configuración inexistente para API");
                var url = listR[0].IPoURL + "/farms";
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
                                lFarm = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Farm>>(responseBody);
                            }
                        }
                    }
                }
                catch
                {
                    throw;
                }
            }
            return lFarm;
        }
    }
}
