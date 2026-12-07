using System;

namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Clase para almacenar los datos de las mascotas.
    /// </summary>
    public class Mascota
    {
        /// <summary>Identificador de la mascota.</summary>
        public int IdMascota { get; set; }

        /// <summary>Nombre de la mascota.</summary>
        public string Nombre { get; set; } = "";

        /// <summary>Especie de la mascota.</summary>
        public string Especie { get; set; } = "";

        /// <summary>Raza de la mascota.</summary>
        public string Raza { get; set; } = "";

        /// <summary>Fecha de nacimiento.</summary>
        public DateTime? FechaNacimiento { get; set; }

        /// <summary>Sexo de la mascota.</summary>
        public string Sexo { get; set; } = "";

        /// <summary>Identificador del dueño.</summary>
        public int IdCliente { get; set; }
    }
}