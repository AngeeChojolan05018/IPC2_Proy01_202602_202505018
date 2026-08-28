using System;
using System.Windows.Forms;

namespace ChapinWarriorsGUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new Form1());
        }
    }

}
