using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Tests
{
    /// <summary>
    /// Pruebas unitarias para las validaciones de clientes.
    /// </summary>
    [TestClass]
    public class ClienteServicioTests
    {
        // Prueba de un ID correcto
        [TestMethod]
        public void IdValido()
        {
            Assert.IsTrue(ClienteServicio.ValidarId("99"));
        }

        // Prueba de un ID incorrecto
        [TestMethod]
        public void IdInvalido()
        {
            Assert.IsFalse(ClienteServicio.ValidarId("-5"));
        }

        // Prueba de un nombre correcto
        [TestMethod]
        public void NombreValido()
        {
            Assert.IsTrue(
                ClienteServicio.ValidarNombre("Fernanda"));
        }

        // Prueba de un nombre vacío
        [TestMethod]
        public void NombreVacio()
        {
            Assert.IsFalse(
                ClienteServicio.ValidarNombre(""));
        }

        // Prueba de un teléfono correcto
        [TestMethod]
        public void TelefonoValido()
        {
            Assert.IsTrue(
                ClienteServicio.ValidarTelefono("4491234567"));
        }

        // Prueba de un teléfono con letras
        [TestMethod]
        public void TelefonoInvalido()
        {
            Assert.IsFalse(
                ClienteServicio.ValidarTelefono("ABC123"));
        }

        // Prueba de un correo correcto
        [TestMethod]
        public void EmailValido()
        {
            Assert.IsTrue(
                ClienteServicio.ValidarEmail("prueba@gmail.com"));
        }

        // Prueba de un correo incorrecto
        [TestMethod]
        public void EmailInvalido()
        {
            Assert.IsFalse(
                ClienteServicio.ValidarEmail("correo123"));
        }

        // Prueba de una dirección correcta
        [TestMethod]
        public void DireccionValida()
        {
            Assert.IsTrue(
                ClienteServicio.ValidarDireccion("Aguascalientes"));
        }

        // Prueba de una dirección demasiado larga
        [TestMethod]
        public void DireccionInvalida()
        {
            Assert.IsFalse(
                ClienteServicio.ValidarDireccion(
                    new string('A', 101)));
        }
    }
}