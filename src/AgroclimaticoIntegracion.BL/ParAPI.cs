using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ParAPI
    {
        public string idAPI { get; set; }
        public string nombreAPI { get; set; }
        public string IPoURL { get; set; }
        //public string periodoLectura { get; set; }
        //public bool habilitacionDeLectura { get; set; }

        public static void txGuardar(List<ParAPI> LPAPI)
        {
            string data = Newtonsoft.Json.JsonConvert.SerializeObject(LPAPI);
            Data.escribirData(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParAPI"), data);
        }
        public static List<ParAPI> txTraer(string idAPI)
        {
            List<ParAPI> data = new List<ParAPI>();
            List<ParAPI> listR = new List<ParAPI>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParAPI")))
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ParAPI>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParAPI")));
                if (idAPI.Length > 0)
                {
                    listR = data.Where(o => o.idAPI == idAPI).ToList();
                }
                else
                {
                    listR = data;
                }
            }
            return listR;
        }
    }
}
