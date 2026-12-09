using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo Tarifas.</summary>
    [TestClass]
    public class TarifasTests
    {
        /// <summary>Comprueba Estandar.</summary>
        [TestMethod]
        public void Estandar()
        {
            Assert.AreEqual(100m, new TarifaEstandar().Calcular(100m));
        }

        /// <summary>Comprueba Urgente.</summary>
        [TestMethod]
        public void Urgente()
        {
            Assert.AreEqual(120m, new TarifaUrgente().Calcular(100m));
        }

        /// <summary>Comprueba Garantia.</summary>
        [TestMethod]
        public void Garantia()
        {
            Assert.AreEqual(50m, new TarifaGarantia().Calcular(100m));
        }

        /// <summary>Comprueba ImpuestoYTotal.</summary>
        [TestMethod]
        public void ImpuestoYTotal()
        {
            var orden = new OrdenServicio { TipoServicio = "Estandar" };
            orden.Detalles.Add(new DetalleOrden { IdServicio = 1, Cantidad = 2, PrecioUnitario = 100m });
            OrdenServicioServicio.CalcularTotales(orden);
            Assert.AreEqual(200m, orden.Subtotal);
            Assert.AreEqual(Math.Round(200m * ConfiguracionServicio.Cargar().Impuesto, 2), orden.Impuesto);
            Assert.AreEqual(orden.Subtotal + orden.Impuesto, orden.Total);
        }

    }
}