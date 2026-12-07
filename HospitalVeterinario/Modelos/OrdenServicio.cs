using System;
using System.Collections.Generic;

namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Almacena los datos de una orden de servicio.
    /// </summary>
    public class OrdenServicio
    {
        public int IdOrden { get; set; }
        public int IdMascota { get; set; }
        public int IdVeterinario { get; set; }

        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }

        public string Diagnostico { get; set; } = "";
        public string TipoServicio { get; set; } = "Estandar";
        public string Estatus { get; set; } = "Pendiente";

        public decimal Subtotal { get; set; }
        public decimal Impuesto { get; set; }
        public decimal Total { get; set; }

        public List<DetalleOrden> Detalles { get; set; } = new();
    }
}