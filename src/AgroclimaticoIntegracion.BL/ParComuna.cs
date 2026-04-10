using System;using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ParComuna
    {
        public int codRegion { get; set; }
        public int codComuna { get; set; }
        public string glsComuna { get; set; }

        public static List<ParComuna> txTraer(int codRegion)
        {
            List<ParComuna> data = new List<ParComuna>();
            List<ParComuna> SortedList = new List<ParComuna>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParRegion")))
            {
                //Newtonsoft.Json.JsonSerializerSettings jset = new Newtonsoft.Json.JsonSerializerSettings();
                //jset.en
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ParComuna>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParComuna"), System.Text.Encoding.Default));
                if (codRegion > 0)
                {
                    SortedList = data.Where(o => o.codRegion == codRegion).OrderBy(o => o.glsComuna).ToList();
                }
                else
                {
                    SortedList = data;
                }
            }
            return SortedList;
        }
    }
}
