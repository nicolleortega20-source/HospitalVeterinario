using HospitalVeterinario.Modelos;
using System.Net.Mail;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Valida los datos de los veterinarios.
    /// </summary>
    public static class VeterinarioServicio
    {
        /// <summary>Valida el identificador.</summary>
        public static bool ValidarId(string id)
        {
            return int.TryParse(id, out int numero) && numero > 0;
        }

        /// <summary>Valida el nombre.</summary>
        public static bool ValidarNombre(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre)
                && nombre.Length <= 80;
        }

        /// <summary>Valida la especialidad.</summary>
        public static bool ValidarEspecialidad(string especialidad)
        {
            return especialidad.Length <= 50;
        }

        /// <summary>Valida el teléfono.</summary>
        public static bool ValidarTelefono(string telefono)
        {
            return telefono.Length <= 15
                && telefono.All(char.IsDigit);
        }

        /// <summary>Valida el correo electrónico.</summary>
        public static bool ValidarEmail(string email)
        {
            return string.IsNullOrWhiteSpace(email)
                || (email.Length <= 80
                && MailAddress.TryCreate(email, out _));
        }

        /// <summary>Comprueba todos los datos del veterinario.</summary>
        public static bool ValidarVeterinario(Veterinario veterinario)
        {
            return veterinario.IdVeterinario > 0
                && ValidarNombre(veterinario.Nombre)
                && ValidarEspecialidad(veterinario.Especialidad)
                && ValidarTelefono(veterinario.Telefono)
                && ValidarEmail(veterinario.Email);
        }
    }
}