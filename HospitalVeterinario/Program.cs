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

            Application.Run(new FormOrden());

            Application.Run(new FormServicio());

            Application.Run(new FormVeterinario());

            Application.Run(new FormMascota());

            Application.Run(new FormCliente());
        }
    }
}