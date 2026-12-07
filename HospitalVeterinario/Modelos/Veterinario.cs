namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Clase para almacenar los datos de los veterinarios.
    /// </summary>
    public class Veterinario
    {
        /// <summary>Identificador del veterinario.</summary>
        public int IdVeterinario { get; set; }

        /// <summary>Nombre completo.</summary>
        public string Nombre { get; set; } = "";

        /// <summary>Especialidad del veterinario.</summary>
        public string Especialidad { get; set; } = "";

        /// <summary>Número de teléfono.</summary>
        public string Telefono { get; set; } = "";

        /// <summary>Correo electrónico.</summary>
        public string Email { get; set; } = "";
    }
}