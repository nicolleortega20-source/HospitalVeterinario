using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>
    /// Pruebas de integración del módulo de clientes
    /// con la base de datos SQL Server.
    /// </summary>
    [TestClass]
    public class ClienteRepositorioTests
    {
        /// <summary>
        /// Comprueba las operaciones CRUD de un cliente.
        /// </summary>
        [TestMethod]
        [TestCategory("Integracion")]
        public void ProbarCrudCliente()
        {
            // Generamos un ID para el cliente de prueba
            int id = Random.Shared.Next(100000, 999999);

            // Verificamos que el ID no esté registrado
            Assert.IsFalse(ClienteRepositorio.ExisteCliente(id));

            Cliente cliente = new Cliente(
                id,
                "Cliente Prueba",
                "4491234567",
                "prueba@correo.com",
                "Aguascalientes"
            );

            bool agregado = false;

            try
            {
                // 1. Agregar cliente
                agregado = ClienteRepositorio.AgregarCliente(cliente);

                Assert.IsTrue(agregado,
                    "No se pudo agregar el cliente.");

                // 2. Buscar cliente
                Cliente? encontrado =
                    ClienteRepositorio.ObtenerClientePorClave(id);

                Assert.IsNotNull(encontrado,
                    "No se encontró el cliente.");

                Assert.AreEqual("Cliente Prueba",
                    encontrado!.Nombre);

                // 3. Modificar cliente
                cliente.Nombre = "Cliente Modificado";

                Assert.IsTrue(
                    ClienteRepositorio.ActualizarCliente(cliente),
                    "No se pudo modificar el cliente.");

                // Comprobamos que se guardó el cambio
                Cliente? modificado =
                    ClienteRepositorio.ObtenerClientePorClave(id);

                Assert.IsNotNull(modificado);

                Assert.AreEqual("Cliente Modificado",
                    modificado!.Nombre);

                // 4. Eliminar cliente
                Assert.IsTrue(
                    ClienteRepositorio.EliminarCliente(id),
                    "No se pudo eliminar el cliente.");

                // Comprobamos que ya no exista
                Assert.IsNull(
                    ClienteRepositorio.ObtenerClientePorClave(id));

                Assert.IsFalse(
                    ClienteRepositorio.ExisteCliente(id));

                agregado = false;
            }
            finally
            {
                // Intentamos limpiar el registro si falla la prueba
                if (agregado)
                {
                    ClienteRepositorio.EliminarCliente(id);
                }
            }
        }
    }
}