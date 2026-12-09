using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo VeterinarioServicio.</summary>
    [TestClass]
    public class VeterinarioServicioTests
    {
        /// <summary>Comprueba NombreVacio.</summary>
        [TestMethod]
        public void NombreVacio()
        {
            Assert.IsFalse(VeterinarioServicio.ValidarNombre(""));
        }

        /// <summary>Comprueba TelefonoInvalido.</summary>
        [TestMethod]
        public void TelefonoInvalido()
        {
            Assert.IsFalse(VeterinarioServicio.ValidarTelefono("ABC123"));
        }

        /// <summary>Comprueba CorreoInvalido.</summary>
        [TestMethod]
        public void CorreoInvalido()
        {
            Assert.IsFalse(VeterinarioServicio.ValidarEmail("correo123"));
        }

        /// <summary>Comprueba VeterinarioValido.</summary>
        [TestMethod]
        public void VeterinarioValido()
        {
            Assert.IsTrue(VeterinarioServicio.ValidarVeterinario(new Veterinario { IdVeterinario = 1, Nombre = "Ana", Telefono = "4491234567", Email = "ana@example.com" }));
        }

    }
}