using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class Data
    {
        public static void escribirData(string nombreArchivo, string data)
        {
            File.WriteAllText(nombreArchivo, data);
        }
    }
}
