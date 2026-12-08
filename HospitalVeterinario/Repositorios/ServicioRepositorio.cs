using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Repositorios
{
    /// <summary>Operaciones de base de datos de servicios.</summary>
    public static class ServicioRepositorio
    {
        /// <summary>Agrega un registro nuevo.</summary>
        public static bool AgregarServicio(Servicio dato)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Servicio", "Agregar", $"ID: {dato.IdServicio}", () => AgregarServicioInterno(dato));
        }

        private static bool AgregarServicioInterno(Servicio dato)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("INSERT INTO SERVICIO (Id_Servicio, Nombre, Descripcion, Precio) VALUES (@Id, @Nombre, @Descripcion, @Precio)", conexion))
            {
                AgregarParametros(comando, dato);
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Modifica un registro existente.</summary>
        public static bool ActualizarServicio(Servicio dato)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Servicio", "Actualizar", $"ID: {dato.IdServicio}", () => ActualizarServicioInterno(dato));
        }

        private static bool ActualizarServicioInterno(Servicio dato)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("UPDATE SERVICIO SET Nombre = @Nombre, Descripcion = @Descripcion, Precio = @Precio WHERE Id_Servicio = @Id", conexion))
            {
                AgregarParametros(comando, dato);
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Elimina un registro por su identificador.</summary>
        public static bool EliminarServicio(int id)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Servicio", "Eliminar", $"ID: {id}", () => EliminarServicioInterno(id));
        }

        private static bool EliminarServicioInterno(int id)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("DELETE FROM SERVICIO WHERE Id_Servicio = @Id", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Consulta todos los registros.</summary>
        public static List<Servicio> ObtenerServicios()
        {
            var lista = new List<Servicio>();
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("SELECT Id_Servicio, Nombre, Descripcion, Precio FROM SERVICIO ORDER BY Id_Servicio", conexion))
            {
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    while (lector.Read()) lista.Add(Leer(lector));
                }
            }
            return lista;
        }

        /// <summary>Busca un registro por su clave.</summary>
        public static Servicio? ObtenerServicioPorClave(int id)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("SELECT Id_Servicio, Nombre, Descripcion, Precio FROM SERVICIO WHERE Id_Servicio = @Id", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conexion.Open();
                using (var lector = comando.ExecuteReader())
                {
                    return lector.Read() ? Leer(lector) : null;
                }
            }
        }

        /// <summary>Comprueba si la clave existe.</summary>
        public static bool ExisteServicio(int id) => ObtenerServicioPorClave(id) != null;

        // Agregamos los parámetros para evitar concatenar datos en SQL.
        private static void AgregarParametros(SqlCommand comando, Servicio dato)
        {
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = dato.IdServicio;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 80).Value = dato.Nombre;
            comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 150).Value = dato.Descripcion;
            var precio = comando.Parameters.Add("@Precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = dato.Precio;
        }

        // Convertimos el registro de SQL en un objeto.
        private static Servicio Leer(SqlDataReader lector)
        {
            return new Servicio
            {
                IdServicio = lector.GetInt32(0),
                Nombre = lector.IsDBNull(1) ? "" : lector.GetString(1),
                Descripcion = lector.IsDBNull(2) ? "" : lector.GetString(2),
                Precio = lector.GetDecimal(3),
            };
        }
    }
}
