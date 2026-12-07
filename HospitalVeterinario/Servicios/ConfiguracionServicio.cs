using System;
using System.IO;
using System.Text.Json;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Clase para leer y guardar la configuración JSON.
    /// </summary>
    public static class ConfiguracionServicio
    {
        private static readonly string ruta =
            Path.Combine(AppContext.BaseDirectory,
                         "appsettings.json");

        /// <summary>
        /// Lee los datos del archivo JSON.
        /// </summary>
        public static Configuracion Cargar()
        {
            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException(
                    "No se encontró appsettings.json.", ruta);
            }

            // Leemos el contenido del archivo
            using (StreamReader lector = new StreamReader(ruta))
            {
                string json = lector.ReadToEnd();

                Configuracion? configuracion =
                    JsonSerializer.Deserialize<Configuracion>(json);

                return configuracion ??
                    throw new InvalidOperationException(
                        "La configuración no es válida.");
            }
        }

        /// <summary>
        /// Guarda los cambios de configuración.
        /// </summary>
        public static void Guardar(Configuracion configuracion)
        {
            // Organizamos el contenido del JSON
            JsonSerializerOptions opciones =
                new JsonSerializerOptions
                {
                    WriteIndented = true
                };

            string json = JsonSerializer.Serialize(
                configuracion, opciones);

            using (StreamWriter escritor = new StreamWriter(ruta))
            {
                escritor.Write(json);
            }
        }
    }
}