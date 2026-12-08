using System;
namespace HospitalVeterinario.Modelos
{
    /// <summary>Representa una operación del sistema.</summary>
    public class Auditoria
    {
        public int IdAuditoria { get; set; }
        public DateTime Fecha { get; set; }
        public string Modulo { get; set; } = "";
        public string Accion { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Resultado { get; set; } = "";
    }
}
