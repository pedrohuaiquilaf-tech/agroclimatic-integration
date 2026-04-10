using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Net;
using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class EMA
    {
        private string _glsZone;

        public string idAPI { get; set; }
        //public string codigo { get; set; }
        public string apiKey { get; set; }
        public int farm { get; set; }
        public string farmName { get; set; }
        public int account { get; set; }
        public string accountName{ get; set; }
        public int codRegion { get; set; }
        public int codComuna { get; set; }
        public string idEstacion { get; set; }
        public string idEstacionGeneracionArchivoSalida { get; set; }
        public string periodicidadNvoRegistroDatos { get; set; }//Para CleverFarm este valor establecer el valor del timer
        public int estado { get ; set; }
        public string idZone { get; set; }
        public string privateApiKey { get; set; }//nace por FieldClimate
        
        public string glsEstado
        {
            get {
                return traerGlsEstado(estado);
            }
        }
        public string glsZone
        {
            set {
                if (value == null)
                {
                    _glsZone = Zone.traerGlsZone(idEstacion, idZone.ToString(), apiKey, idAPI);
                }
                else
                {
                    _glsZone = value;
                }
            }
            get
            {
                if (_glsZone == null || _glsZone == string.Empty)
                {
                    try
                    {
                        _glsZone = Zone.traerGlsZone(idEstacion, idZone.ToString(), apiKey, idAPI);
                    }
                    catch {
                        //no importa capturar un error
                    }
                }
                return _glsZone;
            }
        }
        public void txGuardar()
        {
            List<EMA> lEMA = txTraer(string.Empty, string.Empty, string.Empty);
            var toUpdate = lEMA.SingleOrDefault(x => x.idEstacion == idEstacion);
            if (idEstacionGeneracionArchivoSalida.Trim().Length == 0) throw new Exception("ID Estación Generación Archivo Salida no informado, se cancela la operación.");
            //if (idZone== 0) throw new Exception("ID Zoneno informada, se cancela la operación.");
            if (toUpdate != null)
            {
                if (idEstacionGeneracionArchivoSalida.Length > 0)
                {
                    if (idEstacionGeneracionArchivoSalida != toUpdate.idEstacionGeneracionArchivoSalida)
                    {
                        if (existeIDEstacionGeneracionArchivoSalida(idEstacionGeneracionArchivoSalida)) throw new Exception("ID Estación Generación Archivo Salida ya existe, se cancela la operación.");
                    }
                }
                toUpdate.idAPI = idAPI;
                toUpdate.apiKey = apiKey;
                toUpdate.privateApiKey = privateApiKey;
                toUpdate.farm = farm;
                toUpdate.farmName = farmName;
                toUpdate.account = account;
                toUpdate.accountName = accountName;
                toUpdate.codRegion = codRegion;
                toUpdate.codComuna = codComuna;
                toUpdate.idEstacionGeneracionArchivoSalida = idEstacionGeneracionArchivoSalida;
                //toUpdate.idEstacion = idEstacion;
                toUpdate.periodicidadNvoRegistroDatos = periodicidadNvoRegistroDatos;
                toUpdate.estado = estado;
                toUpdate.idZone = idZone;
                toUpdate.glsZone = _glsZone;
            }
            else
            {
                if (existeIDEstacionGeneracionArchivoSalida(idEstacionGeneracionArchivoSalida)) throw new Exception("ID Estación Generación Archivo Salida ya existe, se cancela la operación.");
                lEMA.Add(this);
            }

            string data = Newtonsoft.Json.JsonConvert.SerializeObject(lEMA);
            Data.escribirData(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.EMA"), data);
        }
        public static List<EMA> txTraer(string idEstacion, string idEstacionGeneracionArchivoSalida, string idAPI)
        {
            List<EMA> data = new List<EMA>();
            if (File.Exists(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.EMA")))
            {
                data = Newtonsoft.Json.JsonConvert.DeserializeObject<List<EMA>>(File.ReadAllText(System.Configuration.ConfigurationManager.AppSettings.Get("Archivo.EMA")));
                if (idEstacion.Length > 0)
                {
                    data = data.Where(o => o.idEstacion == idEstacion).ToList();
                }
                if (idEstacionGeneracionArchivoSalida.Length > 0)
                {
                    data = data.Where(o => o.idEstacionGeneracionArchivoSalida == idEstacionGeneracionArchivoSalida).ToList();
                }
                if (idAPI.Length > 0)
                {
                    data = data.Where(o => o.idAPI == idAPI).ToList();
                }
            }
            return data;
        }
        public static object txTraerConJoin(string idEstacion)
        {
            List<EMA> lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, string.Empty, string.Empty);
            List<ParAPI> lpAPI = ParAPI.txTraer(string.Empty);
            //List<Farm> lpFarm = ParFarm.txTraer();
            List<ParRegion> lpRegion = ParRegion.txTraer();
            List<ParComuna> lpComuna = ParComuna.txTraer(0);
            var result = (from E in lEma
                          join A in lpAPI on E.idAPI equals A.idAPI
                          join R in lpRegion on E.codRegion equals R.codRegion
                          join C in lpComuna on E.codComuna equals C.codComuna
                          select new
                          {
                              A.idAPI,
                              A.nombreAPI,
                              E.apiKey,
                              E.privateApiKey,
                              E.farm,
                              E.farmName,
                              E.account,
                              E.accountName,
                              R.codRegion,
                              R.glsRegion,
                              C.codComuna,
                              C.glsComuna,
                              E.idEstacion,
                              E.idEstacionGeneracionArchivoSalida,
                              E.periodicidadNvoRegistroDatos,
                              E.estado,
                              E.glsEstado,
                              E.idZone,
                              E.glsZone
                          }).OrderBy(o=>o.nombreAPI).ToList();
            if (idEstacion.Length > 0)
            {
                result = result.Where(o => o.idEstacion == idEstacion).ToList();
            }
            return result;
        }
        public static bool existeIDEstacionGeneracionArchivoSalida(string idEstacionGeneracionArchivoSalida)
        {
            bool existe = false;
            List<EMA> lEma = BL.AgroclimaticoIntegracion.EMA.txTraer(string.Empty, idEstacionGeneracionArchivoSalida, string.Empty);
            if (lEma.Count > 0)
            {
                existe = true;
            }

            return existe;
        }
        public static string traerGlsEstado(int estado)
        {
            if (estado == 0)
            {
                return "No Vigente";
            }
            else if (estado == 1)
            {
                return "Vigente";
            }
            return "Indeterminado";
        }
        public static List<EstrucArchivoSalida> traerDatosMeteorologicosHorario(int idEstacionGeneracionArchivoSalida, DateTime fecProceso, int periodicidadPath, ref DateTime ultimaFechaHoraProcesada)
        {
            Log.agregarEvento($"idEstacionGeneracionArchivoSalida=>{idEstacionGeneracionArchivoSalida}; fecProceso=>{fecProceso}; periodicidadPath=>{periodicidadPath}", "x", "EMA.traerDatosMeteorologicosHorario");

            string pathFile = ParGeneral.txTraerPathPorPeriodicidad(periodicidadPath);
            //Log.agregarEvento("Entra 1==>" + fecProceso.ToString(), "x", "EMA.traerDatosMeteorologicosHorario");
            string fileName = "EMA<nnn>h" + string.Format("{0:yyyyMMdd}", fecProceso) + ".csv";
            //Log.agregarEvento("Entra 2", "x", "EMA.traerDatosMeteorologicosHorario");
            fileName = fileName.Replace("<nnn>", idEstacionGeneracionArchivoSalida.ToString().PadLeft(3, '0'));
            DateTime fecInicio = new DateTime();

            
            List<EstrucArchivoSalida> lFileEma = new List<EstrucArchivoSalida>();
            
            if (File.Exists(pathFile + fileName))
            {
                Log.agregarEvento($"Existe pathFile + fileName=>{pathFile + fileName}", "x", "EMA.traerDatosMeteorologicosHorario");
                lFileEma = extraerDatosArchivosNoHorario(pathFile, fileName);
                List<ControlArchivoHorario> lDataDiaria = ControlArchivoHorario.txTraer(idEstacionGeneracionArchivoSalida, fecProceso);
                if (lDataDiaria.Count > 0)
                {
                    Log.agregarEvento($"Entra en lDataDiaria.Count > 0; lDataDiaria[0].ultimaFechaHoraProcesada=>{lDataDiaria[0].ultimaFechaHoraProcesada}", "x", "EMA.traerDatosMeteorologicosHorario");
                    fecInicio = lDataDiaria[0].ultimaFechaHoraProcesada;
                    lFileEma = lFileEma.Where(o => (o.fechaTiempo > fecInicio) &&
                                                    o.fechaTiempo <= fecInicio.AddMinutes(60)).OrderBy(o => o.fechaTiempo).ToList();
                }
                else
                {
                    Log.agregarEvento($"Entra en Else de lDataDiaria.Count > 0", "x", "EMA.traerDatosMeteorologicosHorario");
                    if (int.Parse(DateTime.Now.ToString("HHmm")) >= 100)
                    {
                        fecInicio = fecProceso.Date;//lFileEma.OrderBy(o => o.fechaTiempo).FirstOrDefault().fechaTiempo;
                                                    //PHA20220718: obs de Miguel indica que el archivo va desde el minuto 15 al minuto 60 y no desde el minuto 0 al minuto 45
                        lFileEma = lFileEma.Where(o => (o.fechaTiempo > fecInicio) &&
                                                        o.fechaTiempo <= fecInicio.AddMinutes(60)).OrderBy(o => o.fechaTiempo).ToList();
                    }
                    else
                    {
                        lFileEma.Clear();
                    }
                }
                ultimaFechaHoraProcesada = fecInicio.AddMinutes(60);
            }
            return lFileEma;
        }
        public static List<EstrucArchivoSalida> extraerDatosArchivosNoHorario(string filePath, string fileName)
        {

            int nLine = 0;
            EstrucArchivoSalida fileEma = new EstrucArchivoSalida();
            List<EstrucArchivoSalida> lFileEma = new List<EstrucArchivoSalida>();
            DateTime fecTiempo;
            var ci = System.Globalization.CultureInfo.InvariantCulture.Clone() as System.Globalization.CultureInfo;
            ci.NumberFormat.NumberDecimalSeparator = ".";
            using (var reader = new StreamReader(filePath + fileName))
            {
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Replace("\"", string.Empty).Split(',');
                    if (nLine > 0)
                    {
                        fileEma = new EstrucArchivoSalida();
                        string[] arrDateTime = values[0].ToString().Split(' ');
                        string[] arrDate = arrDateTime[0].ToString().Replace("-", "/").Split('/');
                        string[] arrTime = arrDateTime[1].ToString().Split(':');

                        fecTiempo = new DateTime(int.Parse(arrDate[2]), int.Parse(arrDate[1]), int.Parse(arrDate[0]), int.Parse(arrTime[0]), int.Parse(arrTime[1]), int.Parse(arrTime[2]));
                        fileEma.fechaTiempo = fecTiempo;
                        fileEma.velViento = decimal.Parse(values[1], ci);
                        fileEma.radSolar = decimal.Parse(values[2], ci);
                        fileEma.precipitacion = decimal.Parse(values[3], ci);
                        fileEma.humedadRelativa = decimal.Parse(values[4], ci);
                        fileEma.tempMin = decimal.Parse(values[5], ci);
                        fileEma.tempMed = decimal.Parse(values[6], ci);
                        fileEma.tempMax = decimal.Parse(values[7], ci);
                        lFileEma.Add(fileEma);
                    }
                    nLine++;
                }
            }
            return lFileEma;
        }
    }
}
