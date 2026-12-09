using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo MascotaServicio.</summary>
    [TestClass]
    public class MascotaServicioTests
    {
        /// <summary>Comprueba NombreVacio.</summary>
        [TestMethod]
        public void NombreVacio()
        {
            Assert.IsFalse(MascotaServicio.ValidarNombre(""));
        }

        /// <summary>Comprueba FechaFutura.</summary>
        [TestMethod]
        public void FechaFutura()
        {
            Assert.IsFalse(MascotaServicio.ValidarFecha(DateTime.Today.AddDays(1)));
        }

        /// <summary>Comprueba SinDueno.</summary>
        [TestMethod]
        public void SinDueno()
        {
            Assert.IsFalse(MascotaServicio.ValidarCliente(0));
        }

        /// <summary>Comprueba MascotaValida.</summary>
        [TestMethod]
        public void MascotaValida()
        {
            Assert.IsTrue(MascotaServicio.ValidarMascota(new Mascota { IdMascota = 1, Nombre = "Luna", Especie = "Perro", Sexo = "Hembra", IdCliente = 1 }));
        }

    }
}