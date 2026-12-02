using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LogSync
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // a little larger than the 9pt WinForms default since the app is mostly read at a glance
            Application.SetDefaultFont(new System.Drawing.Font("Segoe UI", 10F));
            Application.Run(new MainForm());
        }
    }
}
