using System;
using System.Windows.Forms;

namespace Tyuiu.MatyushenkoSV.Sprint6.Task0.V29
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain());
        }
    }
}