using System;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Clase para validar los datos de las mascotas.
    /// </summary>
    public static class MascotaServicio
    {
        /// <summary>
        /// Verifica que el ID sea válido.
        /// </summary>
        public static bool ValidarId(string texto)
        {
            return int.TryParse(texto, out int id)
                && id > 0;
        }

        /// <summary>
        /// Verifica el nombre de la mascota.
        /// </summary>
        public static bool ValidarNombre(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre)
                && nombre.Length <= 50;
        }

        /// <summary>
        /// Verifica la especie.
        /// </summary>
        public static bool ValidarEspecie(string especie)
        {
            return !string.IsNullOrWhiteSpace(especie)
                && especie.Length <= 30;
        }

        /// <summary>
        /// Verifica la raza.
        /// </summary>
        public static bool ValidarRaza(string raza)
        {
            return raza.Length <= 50;
        }

        /// <summary>
        /// Verifica que la fecha no sea futura.
        /// </summary>
        public static bool ValidarFecha(DateTime? fecha)
        {
            return !fecha.HasValue
                || fecha.Value.Date <= DateTime.Today;
        }

        /// <summary>
        /// Verifica el sexo de la mascota.
        /// </summary>
        public static bool ValidarSexo(string sexo)
        {
            return sexo == "Macho" || sexo == "Hembra";
        }

        /// <summary>
        /// Verifica que se haya seleccionado un dueño.
        /// </summary>
        public static bool ValidarCliente(int idCliente)
        {
            return idCliente > 0;
        }

        /// <summary>
        /// Comprueba todos los datos de la mascota.
        /// </summary>
        public static bool ValidarMascota(Mascota mascota)
        {
            return ValidarId(mascota.IdMascota.ToString())
                && ValidarNombre(mascota.Nombre)
                && ValidarEspecie(mascota.Especie)
                && ValidarRaza(mascota.Raza)
                && ValidarFecha(mascota.FechaNacimiento)
                && ValidarSexo(mascota.Sexo)
                && ValidarCliente(mascota.IdCliente);
        }
    }
}