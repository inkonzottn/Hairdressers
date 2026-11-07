using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hairdressers
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new ClientMainForm(1, "Абрам"));
            //Application.Run(new MasterMainForm(1, "Олеся"));
            //Application.Run(new AdminMainForm());
            Application.Run(new LoginForm());
        }
    }
}
