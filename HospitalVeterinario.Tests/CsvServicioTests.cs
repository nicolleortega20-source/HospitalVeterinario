using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo CsvServicio.</summary>
    [TestClass]
    public class CsvServicioTests
    {
        /// <summary>Comprueba RevisarValidosDuplicadosInvalidos.</summary>
        [TestMethod]
        public void RevisarValidosDuplicadosInvalidos()
        {
            int id = 1000000000;
            while (ServicioRepositorio.ExisteServicio(id)) id++;
            string ruta = Path.GetTempFileName();
            try
            {
                File.WriteAllText(ruta, $"Id_Servicio,Nombre,Descripcion,Precio\n{id},Consulta,Prueba,100.00\n{id},Consulta,Duplicado,100.00\n{id},Consulta,Invalido,-1.00\n");
                var resultado = CsvServicio.RevisarArchivo(ruta);
                Assert.AreEqual(3, resultado.TotalRegistros);
                Assert.AreEqual(1, resultado.ServiciosValidos.Count);
                Assert.AreEqual(1, resultado.Duplicados);
                Assert.AreEqual(1, resultado.Invalidos);
            }
            finally { File.Delete(ruta); }
        }

    }
}