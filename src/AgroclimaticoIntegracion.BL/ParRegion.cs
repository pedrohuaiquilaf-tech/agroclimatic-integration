using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ParRegion
    {
        public int codRegion { get; set; }
        public string glsRegion { get; set; }

        public static List<ParRegion> txTraer()
        {
            List<ParRegion> data = new List<ParRegion>();
            List<ParRegion> SortedList = new List<ParRegion>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParRegion")))
            {
                //Newtonsoft.Json.JsonSerializerSettings jset = new Newtonsoft.Json.JsonSerializerSettings();
                //jset.en
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ParRegion>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParRegion"),System.Text.Encoding.Default));
                SortedList = data.OrderBy(o => o.glsRegion).ToList();
            }
            return SortedList;
        }
    }
}
