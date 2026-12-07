using System;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Repositorios
{
    /// <summary>
    /// Clase encargada de la conexión con SQL Server.
    /// </summary>
    public class Conexion
    {
        private readonly string _cadenaConexion;

        /// <summary>
        /// Obtiene la cadena de conexión desde el JSON.
        /// </summary>
        public Conexion()
        {
            _cadenaConexion =
                ConfiguracionServicio.Cargar().CadenaConexion;

            if (string.IsNullOrWhiteSpace(_cadenaConexion))
            {
                throw new InvalidOperationException(
                    "La cadena de conexión está vacía.");
            }
        }

        /// <summary>
        /// Crea una conexión con la base de datos.
        /// </summary>
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}