using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class Log
    {
        public static void agregarEvento(string mensaje, string usuario, string funcionalidad)
        {

            string pathLogApp;
            DateTime fecActual;
            bool createdNew;
            string nombreMutex;
            try
            {
                fecActual = DateTime.Now;
                pathLogApp = (System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Net.Log.Path") + ("LOG_" + String.Format("{0:yyyyMMdd}", fecActual) + ".txt"));
                nombreMutex = System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Net.Log.Mutex.Nombre");
                if (nombreMutex != null)
                {
                    using (System.Threading.Mutex mtx = new System.Threading.Mutex(false, nombreMutex, out createdNew))
                    {
                        try
                        {
                            mtx.WaitOne();
                            using (StreamWriter sw = new StreamWriter(pathLogApp, true))
                            {
                                sw.WriteLine((fecActual.ToString() + '\t'
                                                + usuario + '\t'
                                                + funcionalidad + '\t' + mensaje));
                            }
                        }
                        finally
                        {
                            mtx.ReleaseMutex();
                        }
                    }
                }
                else
                {
                    using (StreamWriter sw = new StreamWriter(pathLogApp, true))
                    {
                        sw.WriteLine((fecActual.ToString() + '\t'
                                        + usuario + '\t'
                                        + funcionalidad + '\t' + mensaje));
                    }
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
