using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Repositorios
{
    /// <summary>
    /// Clase para administrar las mascotas en SQL Server.
    /// </summary>
    public static class MascotaRepositorio
    {
        /// <summary>
        /// Agrega una mascota.
        /// </summary>
        public static bool AgregarMascota(Mascota mascota)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Mascota", "Agregar", $"ID: {mascota.IdMascota}", () => AgregarMascotaInterno(mascota));
        }

        private static bool AgregarMascotaInterno(Mascota mascota)
        {
            string sql = @"INSERT INTO MASCOTA
                (Id_Mascota, Nombre, Especie, Raza,
                 Fecha_Nacimiento, Sexo, Id_Cliente)
                VALUES
                (@Id, @Nombre, @Especie, @Raza,
                 @Fecha, @Sexo, @Cliente)";

            return Ejecutar(sql, mascota);
        }

        /// <summary>
        /// Modifica los datos de una mascota.
        /// </summary>
        public static bool ActualizarMascota(Mascota mascota)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Mascota", "Actualizar", $"ID: {mascota.IdMascota}", () => ActualizarMascotaInterno(mascota));
        }

        private static bool ActualizarMascotaInterno(Mascota mascota)
        {
            string sql = @"UPDATE MASCOTA SET
                Nombre = @Nombre,
                Especie = @Especie,
                Raza = @Raza,
                Fecha_Nacimiento = @Fecha,
                Sexo = @Sexo,
                Id_Cliente = @Cliente
                WHERE Id_Mascota = @Id";

            return Ejecutar(sql, mascota);
        }

        /// <summary>
        /// Ejecuta las consultas de agregar y modificar.
        /// </summary>
        private static bool Ejecutar(string sql, Mascota mascota)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                using (SqlCommand comando = new SqlCommand(sql, cn))
                {
                    // Asignamos los datos de la mascota
                    comando.Parameters.Add("@Id", SqlDbType.Int)
                        .Value = mascota.IdMascota;

                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 50)
                        .Value = mascota.Nombre;

                    comando.Parameters.Add("@Especie", SqlDbType.VarChar, 30)
                        .Value = mascota.Especie;

                    comando.Parameters.Add("@Raza", SqlDbType.VarChar, 50)
                        .Value = mascota.Raza;

                    comando.Parameters.Add("@Fecha", SqlDbType.Date)
                        .Value = (object?)mascota.FechaNacimiento
                            ?? DBNull.Value;

                    comando.Parameters.Add("@Sexo", SqlDbType.VarChar, 10)
                        .Value = mascota.Sexo;

                    comando.Parameters.Add("@Cliente", SqlDbType.Int)
                        .Value = mascota.IdCliente;

                    cn.Open();

                    return comando.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Elimina una mascota mediante su ID.
        /// </summary>
        public static bool EliminarMascota(int id)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Mascota", "Eliminar", $"ID: {id}", () => EliminarMascotaInterno(id));
        }

        private static bool EliminarMascotaInterno(int id)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    string sql = @"DELETE FROM MASCOTA
                                   WHERE Id_Mascota = @Id";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        comando.Parameters.AddWithValue("@Id", id);

                        cn.Open();

                        return comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Obtiene todas las mascotas registradas.
        /// </summary>
        public static List<Mascota> ObtenerMascotas()
        {
            List<Mascota> mascotas = new List<Mascota>();

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    string sql = @"SELECT Id_Mascota, Nombre,
                        Especie, Raza, Fecha_Nacimiento,
                        Sexo, Id_Cliente
                        FROM MASCOTA
                        ORDER BY Id_Mascota";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        cn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                mascotas.Add(LeerMascota(reader));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return mascotas;
        }

        /// <summary>
        /// Busca una mascota mediante su ID.
        /// </summary>
        public static Mascota? ObtenerMascotaPorClave(int id)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    string sql = @"SELECT Id_Mascota, Nombre,
                        Especie, Raza, Fecha_Nacimiento,
                        Sexo, Id_Cliente
                        FROM MASCOTA
                        WHERE Id_Mascota = @Id";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        comando.Parameters.AddWithValue("@Id", id);

                        cn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                                return LeerMascota(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Comprueba si una mascota existe.
        /// </summary>
        public static bool ExisteMascota(int id)
        {
            return ObtenerMascotaPorClave(id) != null;
        }

        /// <summary>
        /// Convierte los registros en objetos Mascota.
        /// </summary>
        private static Mascota LeerMascota(SqlDataReader reader)
        {
            return new Mascota
            {
                IdMascota = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Especie = reader.IsDBNull(2)
                    ? "" : reader.GetString(2),
                Raza = reader.IsDBNull(3)
                    ? "" : reader.GetString(3),
                FechaNacimiento = reader.IsDBNull(4)
                    ? null : reader.GetDateTime(4),
                Sexo = reader.IsDBNull(5)
                    ? "" : reader.GetString(5),
                IdCliente = reader.GetInt32(6)
            };
        }
    }
}