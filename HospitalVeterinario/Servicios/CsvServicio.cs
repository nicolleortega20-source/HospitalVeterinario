using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using Microsoft.VisualBasic.FileIO;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Permite importar y exportar archivos CSV.
    /// </summary>
    public static class CsvServicio
    {
        /// <summary>
        /// Lee y valida los registros antes de importarlos.
        /// </summary>
        public static ResultadoImportacion RevisarArchivo(string ruta)
        {
            var resultado = new ResultadoImportacion();

            // Obtenemos los identificadores existentes.
            var ids = new HashSet<int>(
                ServicioRepositorio.ObtenerServicios()
                    .Select(s => s.IdServicio));

            using var lector = new TextFieldParser(ruta);

            lector.TextFieldType = FieldType.Delimited;
            lector.SetDelimiters(",");
            lector.HasFieldsEnclosedInQuotes = true;
            lector.TrimWhiteSpace = true;

            // Revisamos los encabezados.
            string[]? encabezados = lector.ReadFields();

            string[] esperados =
            {
                "Id_Servicio",
                "Nombre",
                "Descripcion",
                "Precio"
            };

            if (encabezados == null ||
                !encabezados.SequenceEqual(
                    esperados, StringComparer.OrdinalIgnoreCase))
            {
                throw new FormatException(
                    "Los encabezados del archivo no son correctos.");
            }

            while (!lector.EndOfData)
            {
                long linea = lector.LineNumber;
                resultado.TotalRegistros++;

                try
                {
                    string[]? datos = lector.ReadFields();

                    if (datos == null || datos.Length != 4)
                    {
                        resultado.Invalidos++;
                        resultado.Errores.Add(
                            $"Línea {linea}: columnas incorrectas.");
                        continue;
                    }

                    if (!int.TryParse(datos[0], out int id) ||
                        !decimal.TryParse(
                            datos[3],
                            NumberStyles.AllowDecimalPoint |
                            NumberStyles.AllowLeadingSign,
                            CultureInfo.InvariantCulture,
                            out decimal precio))
                    {
                        resultado.Invalidos++;
                        resultado.Errores.Add(
                            $"Línea {linea}: ID o precio incorrecto.");
                        continue;
                    }

                    var servicio = new Servicio
                    {
                        IdServicio = id,
                        Nombre = datos[1],
                        Descripcion = datos[2],
                        Precio = precio
                    };

                    // Utilizamos las validaciones existentes.
                    if (!ServicioServicio.ValidarServicio(servicio))
                    {
                        resultado.Invalidos++;
                        resultado.Errores.Add(
                            $"Línea {linea}: datos inválidos.");
                        continue;
                    }

                    // Revisamos duplicados en SQL y en el CSV.
                    if (!ids.Add(id))
                    {
                        resultado.Duplicados++;
                        resultado.Errores.Add(
                            $"Línea {linea}: ID {id} duplicado.");
                        continue;
                    }

                    resultado.ServiciosValidos.Add(servicio);
                }
                catch (MalformedLineException)
                {
                    resultado.Invalidos++;
                    resultado.Errores.Add(
                        $"Línea {linea}: formato CSV incorrecto.");
                }
            }

            return resultado;
        }

        /// <summary>
        /// Guarda los servicios previamente revisados.
        /// </summary>
        public static void ImportarServicios(
            ResultadoImportacion resultado)
        {
            // Recorremos una copia para retirar registros procesados.
            foreach (var servicio in
                resultado.ServiciosValidos.ToList())
            {
                try
                {
                    if (ServicioRepositorio.ExisteServicio(
                        servicio.IdServicio))
                    {
                        resultado.Duplicados++;
                        resultado.Errores.Add(
                            $"ID {servicio.IdServicio}: duplicado.");
                    }
                    else if (ServicioRepositorio.AgregarServicio(
                        servicio))
                    {
                        resultado.Importados++;
                    }
                    else
                    {
                        resultado.Invalidos++;
                        resultado.Errores.Add(
                            $"ID {servicio.IdServicio}: no guardado.");
                    }
                }
                catch (Exception ex)
                {
                    resultado.Invalidos++;
                    resultado.Errores.Add(
                        $"ID {servicio.IdServicio}: {ex.Message}");
                }

                resultado.ServiciosValidos.Remove(servicio);
            }
        }

        /// <summary>
        /// Exporta las órdenes finalizadas a un archivo CSV.
        /// </summary>
        public static int ExportarOrdenes(string ruta)
        {
            var ordenes = OrdenRepositorio.ObtenerOrdenes()
                .Where(o => o.Estatus == "Finalizada")
                .ToList();

            using var escritor = new StreamWriter(
                ruta, false, new UTF8Encoding(true));

            escritor.WriteLine(
                "Id_Orden,Id_Mascota,Id_Veterinario,Fecha," +
                "Diagnostico,Tipo_Servicio,Estatus," +
                "Subtotal,Impuesto,Total");

            foreach (var orden in ordenes)
            {
                escritor.WriteLine(string.Join(",",
                    orden.IdOrden,
                    orden.IdMascota,
                    orden.IdVeterinario,
                    orden.Fecha.ToString("yyyy-MM-dd"),
                    EscaparCampo(orden.Diagnostico),
                    EscaparCampo(orden.TipoServicio),
                    EscaparCampo(orden.Estatus),
                    orden.Subtotal.ToString(
                        CultureInfo.InvariantCulture),
                    orden.Impuesto.ToString(
                        CultureInfo.InvariantCulture),
                    orden.Total.ToString(
                        CultureInfo.InvariantCulture)
                ));
            }

            return ordenes.Count;
        }

        /// <summary>
        /// Protege los textos que contienen caracteres especiales.
        /// </summary>
        private static string EscaparCampo(string texto)
        {
            // Evitamos que Excel interprete textos como fórmulas.
            if (texto.Length > 0 &&
                "=+-@\t\r\n".Contains(texto[0]))
            {
                texto = "'" + texto;
            }

            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }
    }
}