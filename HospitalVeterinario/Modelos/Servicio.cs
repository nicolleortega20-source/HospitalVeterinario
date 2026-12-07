namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Clase para almacenar los servicios del hospital.
    /// </summary>
    public class Servicio
    {
        /// <summary>Identificador del servicio.</summary>
        public int IdServicio { get; set; }

        /// <summary>Nombre del servicio.</summary>
        public string Nombre { get; set; } = "";

        /// <summary>Descripción del servicio.</summary>
        public string Descripcion { get; set; } = "";

        /// <summary>Precio del servicio.</summary>
        public decimal Precio { get; set; }
    }
}