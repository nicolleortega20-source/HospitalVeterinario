using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo ServicioServicio.</summary>
    [TestClass]
    public class ServicioServicioTests
    {
        /// <summary>Comprueba PrecioNegativo.</summary>
        [TestMethod]
        public void PrecioNegativo()
        {
            Assert.IsFalse(ServicioServicio.ValidarPrecio(-1m));
        }

        /// <summary>Comprueba PrecioTresDecimales.</summary>
        [TestMethod]
        public void PrecioTresDecimales()
        {
            Assert.IsFalse(ServicioServicio.ValidarPrecio(10.123m));
        }

        /// <summary>Comprueba PrecioValido.</summary>
        [TestMethod]
        public void PrecioValido()
        {
            Assert.IsTrue(ServicioServicio.ValidarPrecio(250.50m));
        }

        /// <summary>Comprueba ServicioValido.</summary>
        [TestMethod]
        public void ServicioValido()
        {
            Assert.IsTrue(ServicioServicio.ValidarServicio(new Servicio { IdServicio = 1, Nombre = "Consulta", Precio = 250m }));
        }

    }
}