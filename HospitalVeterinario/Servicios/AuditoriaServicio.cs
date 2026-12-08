using System;
using System.Collections.Generic;
using System.Linq;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
namespace HospitalVeterinario.Servicios
{
    /// <summary>Administra el registro y los filtros de auditoría.</summary>
    public static class AuditoriaServicio
    {
        /// <summary>Registra el resultado de una operación.</summary>
        public static void Registrar(string modulo, string accion, string descripcion, bool exitoso)
        {
            if (string.IsNullOrWhiteSpace(modulo) || string.IsNullOrWhiteSpace(accion) || string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("Los datos de auditoría son obligatorios.");
            AuditoriaRepositorio.Agregar(new Auditoria { Modulo = Limitar(modulo, 50), Accion = Limitar(accion, 50), Descripcion = Limitar(descripcion, 500), Resultado = exitoso ? "Exitoso" : "Fallido" });
        }
        /// <summary>Registra una operación sin cambiar su resultado original.</summary>
        public static bool Ejecutar(string modulo, string accion, string descripcion, Func<bool> operacion)
        {
            bool resultado;
            try { resultado = operacion(); }
            catch (Exception ex)
            {
                RegistrarSeguro(modulo, accion, descripcion + ": " + ex.Message, false);
                throw;
            }
            RegistrarSeguro(modulo, accion, descripcion, resultado);
            return resultado;
        }
        /// <summary>Intenta guardar el historial y avisa si no se pudo registrar.</summary>
        public static void RegistrarSeguro(string modulo, string accion, string descripcion, bool exitoso)
        {
            try { Registrar(modulo, accion, descripcion, exitoso); }
            catch (Exception ex) { System.Windows.Forms.MessageBox.Show("No se pudo guardar la auditoría: " + ex.Message); }
        }
        /// <summary>Filtra el historial por texto y resultado.</summary>
        public static List<Auditoria> Filtrar(IEnumerable<Auditoria> lista, string texto, string resultado)
        {
            return lista.Where(a => (resultado == "" || a.Resultado == resultado) && (a.Modulo.Contains(texto, StringComparison.OrdinalIgnoreCase) || a.Accion.Contains(texto, StringComparison.OrdinalIgnoreCase) || a.Descripcion.Contains(texto, StringComparison.OrdinalIgnoreCase))).ToList();
        }
        private static string Limitar(string texto, int maximo) => texto.Length > maximo ? texto.Substring(0, maximo) : texto;
    }
}
