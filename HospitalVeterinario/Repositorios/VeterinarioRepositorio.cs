using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Repositorios
{
    /// <summary>Operaciones de base de datos de veterinarios.</summary>
    public static class VeterinarioRepositorio
    {
        /// <summary>Agrega un registro nuevo.</summary>
        public static bool AgregarVeterinario(Veterinario dato)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Veterinario", "Agregar", $"ID: {dato.IdVeterinario}", () => AgregarVeterinarioInterno(dato));
        }

        private static bool AgregarVeterinarioInterno(Veterinario dato)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("INSERT INTO VETERINARIO (Id_Veterinario, Nombre, Especialidad, Telefono, Email) VALUES (@Id, @Nombre, @Especialidad, @Telefono, @Email)", conexion))
            {
                AgregarParametros(comando, dato);
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Modifica un registro existente.</summary>
        public static bool ActualizarVeterinario(Veterinario dato)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Veterinario", "Actualizar", $"ID: {dato.IdVeterinario}", () => ActualizarVeterinarioInterno(dato));
        }

        private static bool ActualizarVeterinarioInterno(Veterinario dato)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("UPDATE VETERINARIO SET Nombre = @Nombre, Especialidad = @Especialidad, Telefono = @Telefono, Email = @Email WHERE Id_Veterinario = @Id", conexion))
            {
                AgregarParametros(comando, dato);
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Elimina un registro por su identificador.</summary>
        public static bool EliminarVeterinario(int id)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Veterinario", "Eliminar", $"ID: {id}", () => EliminarVeterinarioInterno(id));
        }

        private static bool EliminarVeterinarioInterno(int id)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("DELETE FROM VETERINARIO WHERE Id_Veterinario = @Id", conexion))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conexion.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        /// <summary>Consulta todos los registros.</summary>
        public static List<Veterinario> ObtenerVeterinarios()
        {
            var lista = new List<Veterinario>();
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("SELECT Id_Veterinario, Nombre, Especialidad, Telefono, Email FROM VETERINARIO ORDER BY Id_Veterinario", conexion))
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
        public static Veterinario? ObtenerVeterinarioPorClave(int id)
        {
            using (var conexion = new Conexion().ObtenerConexion())
            using (var comando = new SqlCommand("SELECT Id_Veterinario, Nombre, Especialidad, Telefono, Email FROM VETERINARIO WHERE Id_Veterinario = @Id", conexion))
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
        public static bool ExisteVeterinario(int id) => ObtenerVeterinarioPorClave(id) != null;

        // Agregamos los parámetros para evitar concatenar datos en SQL.
        private static void AgregarParametros(SqlCommand comando, Veterinario dato)
        {
            comando.Parameters.Add("@Id", SqlDbType.Int).Value = dato.IdVeterinario;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 80).Value = dato.Nombre;
            comando.Parameters.Add("@Especialidad", SqlDbType.VarChar, 50).Value = dato.Especialidad;
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = dato.Telefono;
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 80).Value = dato.Email;
        }

        // Convertimos el registro de SQL en un objeto.
        private static Veterinario Leer(SqlDataReader lector)
        {
            return new Veterinario
            {
                IdVeterinario = lector.GetInt32(0),
                Nombre = lector.IsDBNull(1) ? "" : lector.GetString(1),
                Especialidad = lector.IsDBNull(2) ? "" : lector.GetString(2),
                Telefono = lector.IsDBNull(3) ? "" : lector.GetString(3),
                Email = lector.IsDBNull(4) ? "" : lector.GetString(4),
            };
        }
    }
}