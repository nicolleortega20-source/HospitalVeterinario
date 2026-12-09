using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Tests
{
    /// <summary>Pruebas del modulo AuditoriaRepositorio.</summary>
    [TestClass]
    public class AuditoriaRepositorioTests
    {
        /// <summary>Comprueba GuardarYConsultar.</summary>
        [TestMethod]
        public void GuardarYConsultar()
        {
            string marca = Guid.NewGuid().ToString();
            try
            {
                AuditoriaRepositorio.Agregar(new Auditoria { Modulo = "Pruebas", Accion = "Integracion", Descripcion = marca, Resultado = "Exitoso" });
                Assert.IsTrue(AuditoriaRepositorio.ObtenerAuditorias().Any(a => a.Descripcion == marca && a.Resultado == "Exitoso"));
            }
            finally
            {
                using var conexion = new Conexion().ObtenerConexion();
                using var comando = new Microsoft.Data.SqlClient.SqlCommand("DELETE FROM AUDITORIA WHERE Modulo = @modulo AND Descripcion = @marca", conexion);
                comando.Parameters.AddWithValue("@modulo", "Pruebas");
                comando.Parameters.AddWithValue("@marca", marca);
                conexion.Open();
                comando.ExecuteNonQuery();
            }
        }

    }
}
