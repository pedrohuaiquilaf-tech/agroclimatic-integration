using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class FarmSensor
    {
        public string idAPI { get; set; }
        public int farm { get; set; }
        public string idVelViento { get; set; }
        public string idRadSolar { get; set; }
        public string idPrecipitacion { get; set; }
        public string idHumedadRelativa { get; set; }
        public string idTemperatura { get; set; }
        public string idTemperaturaBaja { get; set; }
        public string idTemperaturaAlta { get; set; }

        public void txGuardar()
        {
            if (farm == 0) throw new Exception("Farm no informada. Se cancela la operación.");
            List<FarmSensor> lSensor = txTraer(string.Empty, 0);
            var toUpdate = lSensor.SingleOrDefault(x => x.idAPI == idAPI && x.farm == farm);
            if (toUpdate != null)
            {
                toUpdate.idVelViento = idVelViento;
                toUpdate.idRadSolar = idRadSolar;
                toUpdate.idPrecipitacion = idPrecipitacion;
                toUpdate.idHumedadRelativa = idHumedadRelativa;
                toUpdate.idTemperatura = idTemperatura;
                toUpdate.idTemperaturaBaja = idTemperaturaBaja;
                toUpdate.idTemperaturaAlta = idTemperaturaAlta;
            }
            else
            {
                lSensor.Add(this);
            }

            string data = Newtonsoft.Json.JsonConvert.SerializeObject(lSensor);
            Data.escribirData(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.FARM_SENSOR"), data);
        }
        public static List<FarmSensor> txTraer(string idAPI, int farm)
        {
            List<FarmSensor> data = new List<FarmSensor>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.FARM_SENSOR")))
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FarmSensor>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.FARM_SENSOR")));
                if (idAPI.Length > 0 && farm > 0)
                {
                    data = data.Where(o => o.idAPI == idAPI && o.farm == farm).ToList();
                }

            }
            return data;
        }

    }
}
