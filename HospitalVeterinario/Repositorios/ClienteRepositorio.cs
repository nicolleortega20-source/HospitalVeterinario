using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Repositorios
{
    /// <summary>
    /// Clase encargada del manejo de los datos de los clientes
    /// en la base de datos SQL Server.
    /// </summary>
    public class ClienteRepositorio
    {
        /// <summary>
        /// Agrega un nuevo cliente a la base de datos.
        /// </summary>
        /// <param name="cliente">Datos del cliente.</param>
        /// <returns>True si se agregó correctamente.</returns>
        public static bool AgregarCliente(Cliente cliente)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Cliente", "Agregar", $"ID: {cliente.IdCliente}", () => AgregarClienteInterno(cliente));
        }

        private static bool AgregarClienteInterno(Cliente cliente)
        {
            bool resultado = false;

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    // Consulta para insertar los datos
                    string sql = "INSERT INTO CLIENTE " +
                        "(Id_Cliente, Nombre, Telefono, Email, Direccion) " +
                        "VALUES (@Id, @Nombre, @Telefono, @Email, @Direccion)";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        // Asignamos los valores del cliente
                        comando.Parameters.AddWithValue("@Id", cliente.IdCliente);
                        comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                        comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                        comando.Parameters.AddWithValue("@Email", cliente.Email);
                        comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);

                        // Abrimos la conexión y ejecutamos la consulta
                        cn.Open();

                        resultado = comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Elimina un cliente mediante su identificador.
        /// </summary>
        /// <param name="idCliente">ID del cliente.</param>
        /// <returns>True si se eliminó correctamente.</returns>
        public static bool EliminarCliente(int idCliente)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Cliente", "Eliminar", $"ID: {idCliente}", () => EliminarClienteInterno(idCliente));
        }

        private static bool EliminarClienteInterno(int idCliente)
        {
            bool resultado = false;

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    // Eliminamos al cliente por su ID
                    string sql = "DELETE FROM CLIENTE " +
                        "WHERE Id_Cliente = @Id";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        comando.Parameters.AddWithValue("@Id", idCliente);

                        cn.Open();

                        resultado = comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Actualiza los datos de un cliente registrado.
        /// </summary>
        /// <param name="cliente">Datos actualizados del cliente.</param>
        /// <returns>True si se modificó correctamente.</returns>
        public static bool ActualizarCliente(Cliente cliente)
        {
            return HospitalVeterinario.Servicios.AuditoriaServicio.Ejecutar("Cliente", "Actualizar", $"ID: {cliente.IdCliente}", () => ActualizarClienteInterno(cliente));
        }

        private static bool ActualizarClienteInterno(Cliente cliente)
        {
            bool resultado = false;

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    // Consulta para actualizar los datos
                    string sql = "UPDATE CLIENTE SET " +
                        "Nombre = @Nombre, Telefono = @Telefono, " +
                        "Email = @Email, Direccion = @Direccion " +
                        "WHERE Id_Cliente = @Id";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        // Colocamos los nuevos datos
                        comando.Parameters.AddWithValue("@Id", cliente.IdCliente);
                        comando.Parameters.AddWithValue("@Nombre", cliente.Nombre);
                        comando.Parameters.AddWithValue("@Telefono", cliente.Telefono);
                        comando.Parameters.AddWithValue("@Email", cliente.Email);
                        comando.Parameters.AddWithValue("@Direccion", cliente.Direccion);

                        cn.Open();

                        resultado = comando.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return resultado;
        }

        /// <summary>
        /// Consulta todos los clientes registrados.
        /// </summary>
        /// <returns>Lista de clientes de la base de datos.</returns>
        public static List<Cliente> ObtenerClientes()
        {
            // Lista donde guardaremos los clientes
            List<Cliente> clientes = new List<Cliente>();

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    string sql = "SELECT Id_Cliente, Nombre, Telefono, " +
                        "Email, Direccion FROM CLIENTE ORDER BY Id_Cliente";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        cn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            // Recorremos los registros obtenidos
                            while (reader.Read())
                            {
                                Cliente cliente = LeerCliente(reader);

                                clientes.Add(cliente);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return clientes;
        }

        /// <summary>
        /// Busca un cliente mediante su identificador.
        /// </summary>
        /// <param name="idCliente">ID del cliente que se busca.</param>
        /// <returns>Cliente encontrado o null.</returns>
        public static Cliente? ObtenerClientePorClave(int idCliente)
        {
            Cliente? cliente = null;

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    string sql = "SELECT Id_Cliente, Nombre, Telefono, " +
                        "Email, Direccion FROM CLIENTE WHERE Id_Cliente = @Id";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        comando.Parameters.AddWithValue("@Id", idCliente);

                        cn.Open();

                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            // Verificamos si se encontró el cliente
                            if (reader.Read())
                            {
                                cliente = LeerCliente(reader);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return cliente;
        }

        /// <summary>
        /// Comprueba si un cliente ya está registrado.
        /// </summary>
        /// <param name="idCliente">ID que se desea comprobar.</param>
        /// <returns>True si el cliente existe.</returns>
        public static bool ExisteCliente(int idCliente)
        {
            bool existe = false;

            try
            {
                Conexion conexion = new Conexion();

                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    string sql = "SELECT COUNT(*) FROM CLIENTE " +
                        "WHERE Id_Cliente = @Id";

                    using (SqlCommand comando = new SqlCommand(sql, cn))
                    {
                        comando.Parameters.AddWithValue("@Id", idCliente);

                        cn.Open();

                        // Si hay un registro, el cliente existe
                        int cantidad = Convert.ToInt32(comando.ExecuteScalar());

                        existe = cantidad > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return existe;
        }

        /// <summary>
        /// Convierte un registro de SQL Server en un objeto Cliente.
        /// </summary>
        /// <param name="reader">Lector de los datos obtenidos.</param>
        /// <returns>Objeto con los datos del cliente.</returns>
        private static Cliente LeerCliente(SqlDataReader reader)
        {
            int idCliente = reader.GetInt32(0);

            string nombre = reader.GetString(1);

            // Verificamos si los campos tienen valores nulos
            string telefono = reader.IsDBNull(2)
                ? "" : reader.GetString(2);

            string email = reader.IsDBNull(3)
                ? "" : reader.GetString(3);

            string direccion = reader.IsDBNull(4)
                ? "" : reader.GetString(4);

            return new Cliente(
                idCliente,
                nombre,
                telefono,
                email,
                direccion
            );
        }
    }
}