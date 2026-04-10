using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class ParGeneral
    {
        public string rutaCarpeta15minutos { get; set; }
        public string rutaCarpeta30minutos { get; set; }
        public string rutaCarpetaHorarios { get; set; }
        public string rutaCarpetaLogs { get; set; }
        public DateTime horaLecturaDiaAnterior { get; set; }

        public void txGuardar()
        {
            string data = Newtonsoft.Json.JsonConvert.SerializeObject(this);
            Data.escribirData(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParGeneral"), data);
            TareaProgramada.programar(24, horaLecturaDiaAnterior);
        }
        public static ParGeneral txTraer()
        {
            ParGeneral data = new ParGeneral();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParGeneral")))
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<ParGeneral>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.ParGeneral")));
            }
            return data;
        }
        public static string txTraerPathPorPeriodicidad(int periodiocidad)
        {
            string pathFile = string.Empty;

            ParGeneral pG = ParGeneral.txTraer();
            if (periodiocidad == 15)
            {
                pathFile = pG.rutaCarpeta15minutos;
            }
            else if (periodiocidad == 30)
            {
                pathFile = pG.rutaCarpeta30minutos;
            }
            else if (periodiocidad == 60)
            {
                pathFile = pG.rutaCarpetaHorarios;
            }
            if (!pathFile.EndsWith("\\"))
            {
                pathFile = pathFile + "\\";
            }
            return pathFile;
        }
    }
}
