namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Clase para almacenar la configuración del hospital.
    /// </summary>
    public class Configuracion
    {
        /// <summary>
        /// Nombre del negocio.
        /// </summary>
        public string NombreNegocio { get; set; } = "";

        /// <summary>
        /// Porcentaje de impuesto aplicado.
        /// </summary>
        public decimal Impuesto { get; set; }

        /// <summary>
        /// Horario de apertura.
        /// </summary>
        public string HorarioApertura { get; set; } = "";

        /// <summary>
        /// Horario de cierre.
        /// </summary>
        public string HorarioCierre { get; set; } = "";

        /// <summary>
        /// Moneda utilizada en los cobros.
        /// </summary>
        public string Moneda { get; set; } = "";

        /// <summary>
        /// Idioma seleccionado.
        /// </summary>
        public string Idioma { get; set; } = "es";

        /// <summary>
        /// Cadena de conexión con SQL Server.
        /// </summary>
        public string CadenaConexion { get; set; } = "";
    }
}