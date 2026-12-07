namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Almacena los servicios incluidos en una orden.
    /// </summary>
    public class DetalleOrden
    {
        public int IdOrden { get; set; }
        public int IdServicio { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }

        /// <summary>
        /// Calcula el importe del servicio.
        /// </summary>
        public decimal Importe
        {
            get
            {
                return Cantidad * PrecioUnitario;
            }
        }
    }
}