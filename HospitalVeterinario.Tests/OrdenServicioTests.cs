using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo OrdenServicio.</summary>
    [TestClass]
    public class OrdenServicioTests
    {
        /// <summary>Comprueba HorarioInvertido.</summary>
        [TestMethod]
        public void HorarioInvertido()
        {
            Assert.IsFalse(OrdenServicioServicio.ValidarHorario(TimeSpan.FromHours(11), TimeSpan.FromHours(10)));
        }

        /// <summary>Comprueba CruceHorario.</summary>
        [TestMethod]
        public void CruceHorario()
        {
            Assert.IsTrue(OrdenServicioServicio.HorariosSeCruzan(TimeSpan.FromHours(10), TimeSpan.FromHours(12), TimeSpan.FromHours(11), TimeSpan.FromHours(13)));
        }

        /// <summary>Comprueba CitasConsecutivas.</summary>
        [TestMethod]
        public void CitasConsecutivas()
        {
            Assert.IsFalse(OrdenServicioServicio.HorariosSeCruzan(TimeSpan.FromHours(10), TimeSpan.FromHours(11), TimeSpan.FromHours(11), TimeSpan.FromHours(12)));
        }

        /// <summary>Comprueba OrdenSinServicios.</summary>
        [TestMethod]
        public void OrdenSinServicios()
        {
            Assert.IsFalse(OrdenServicioServicio.ValidarDetalles(new OrdenServicio()));
        }

        /// <summary>Comprueba DetalleDuplicado.</summary>
        [TestMethod]
        public void DetalleDuplicado()
        {
            var orden = new OrdenServicio();
            orden.Detalles.Add(new DetalleOrden { IdServicio = 1, Cantidad = 1, PrecioUnitario = 100m });
            orden.Detalles.Add(new DetalleOrden { IdServicio = 1, Cantidad = 1, PrecioUnitario = 100m });
            Assert.IsFalse(OrdenServicioServicio.ValidarDetalles(orden));
        }

    }
}