using System;
using System.Windows.Forms;

namespace SistemaDeChamados.DesktopApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
