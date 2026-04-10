using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Inguz.Win.AgroclimaticoIntegracion
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Inguz.Win.AgroclimaticoIntegracion.mdiPrincipal m = new mdiPrincipal();
            m.WindowState = FormWindowState.Maximized;
            Application.Run(m);
        }
    }
}
