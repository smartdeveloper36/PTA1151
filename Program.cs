using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OTA
{
    static class Globals
    {
        public const string APP_NAME = "OTA";
        public const string APP_OUTPUT_FILENAME = "Output.xml";
    }
    static class Program
    {
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new WndMain());
        }
    }
}
