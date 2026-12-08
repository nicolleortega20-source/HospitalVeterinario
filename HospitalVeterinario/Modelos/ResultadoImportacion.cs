using System.Collections.Generic;

namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Almacena los resultados de la importación CSV.
    /// </summary>
    public class ResultadoImportacion
    {
        /// <summary>Total de registros encontrados.</summary>
        public int TotalRegistros { get; set; }

        /// <summary>Registros guardados correctamente.</summary>
        public int Importados { get; set; }

        /// <summary>Registros repetidos.</summary>
        public int Duplicados { get; set; }

        /// <summary>Registros con datos incorrectos.</summary>
        public int Invalidos { get; set; }

        /// <summary>Servicios válidos para importar.</summary>
        public List<Servicio> ServiciosValidos { get; set; } = new();

        /// <summary>Mensajes encontrados durante la revisión.</summary>
        public List<string> Errores { get; set; } = new();
    }
}