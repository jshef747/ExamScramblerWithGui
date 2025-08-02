using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUIForExamScrambler
{
    public class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            // Create the application instance
            var app = new System.Windows.Application();
            // Create and show the main window
            var mainWindow = new MainWindow();
            app.Run(mainWindow);
        }
    }
}
