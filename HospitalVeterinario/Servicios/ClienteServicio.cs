using System;
using System.Net.Mail;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Clase encargada de validar los datos de los clientes.
    /// </summary>
    public static class ClienteServicio
    {
        /// <summary>
        /// Verifica que el ID sea un número positivo.
        /// </summary>
        public static bool ValidarId(string texto)
        {
            return int.TryParse(texto, out int id) && id > 0;
        }

        /// <summary>
        /// Verifica que el nombre no esté vacío.
        /// </summary>
        public static bool ValidarNombre(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre)
                && nombre.Length <= 80;
        }

        /// <summary>
        /// Verifica que el teléfono contenga solo números.
        /// </summary>
        public static bool ValidarTelefono(string telefono)
        {
            if (telefono.Length > 15)
                return false;

            foreach (char caracter in telefono)
            {
                if (caracter < '0' || caracter > '9')
                    return false;
            }

            return true;
        }

        /// <summary>
        /// Verifica el formato del correo electrónico.
        /// </summary>
        public static bool ValidarEmail(string email)
        {
            // El correo es un dato opcional
            if (string.IsNullOrWhiteSpace(email))
                return true;

            if (email.Length > 80)
                return false;

            try
            {
                MailAddress correo = new MailAddress(email);

                return correo.Address == email;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        /// <summary>
        /// Verifica la longitud de la dirección.
        /// </summary>
        public static bool ValidarDireccion(string direccion)
        {
            return direccion.Length <= 100;
        }

        /// <summary>
        /// Verifica todos los datos del cliente.
        /// </summary>
        public static bool ValidarCliente(Cliente cliente)
        {
            return ValidarId(cliente.IdCliente.ToString())
                && ValidarNombre(cliente.Nombre)
                && ValidarTelefono(cliente.Telefono)
                && ValidarEmail(cliente.Email)
                && ValidarDireccion(cliente.Direccion);
        }
    }
}