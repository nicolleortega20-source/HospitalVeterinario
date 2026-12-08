using System;
using System.Windows.Forms;
using HospitalVeterinario.Presentacion;

namespace HospitalVeterinario
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}