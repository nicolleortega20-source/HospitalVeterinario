using System;
using System.Linq;
using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Realiza las validaciones y cálculos de las órdenes.
    /// </summary>
    public static class OrdenServicioServicio
    {
        /// <summary>Valida el identificador de la orden.</summary>
        public static bool ValidarId(string id)
        {
            return int.TryParse(id, out int numero)
                && numero > 0;
        }

        /// <summary>Valida el horario de la cita.</summary>
        public static bool ValidarHorario(
            TimeSpan inicio, TimeSpan fin)
        {
            return inicio >= TimeSpan.Zero
                && fin < TimeSpan.FromDays(1)
                && fin > inicio;
        }

        /// <summary>Valida el horario del hospital.</summary>
        public static bool ValidarHorarioHospital(
            TimeSpan inicio, TimeSpan fin)
        {
            var configuracion = ConfiguracionServicio.Cargar();

            TimeSpan apertura = TimeSpan.Parse(
                configuracion.HorarioApertura);

            TimeSpan cierre = TimeSpan.Parse(
                configuracion.HorarioCierre);

            return ValidarHorario(inicio, fin)
                && inicio >= apertura
                && fin <= cierre;
        }

        /// <summary>Valida el diagnóstico.</summary>
        public static bool ValidarDiagnostico(string diagnostico)
        {
            return diagnostico.Length <= 250;
        }

        /// <summary>Valida el tipo de servicio.</summary>
        public static bool ValidarTipo(string tipo)
        {
            return tipo == "Estandar"
                || tipo == "Urgente"
                || tipo == "Garantia";
        }

        /// <summary>Valida el estatus de la orden.</summary>
        public static bool ValidarEstatus(string estatus)
        {
            return estatus == "Pendiente"
                || estatus == "En Proceso"
                || estatus == "Finalizada"
                || estatus == "Cancelada";
        }

        /// <summary>Valida los servicios seleccionados.</summary>
        public static bool ValidarDetalles(OrdenServicio orden)
        {
            return orden.Detalles.Count > 0
                && orden.Detalles.All(d =>
                    d.IdServicio > 0
                    && d.Cantidad > 0
                    && d.PrecioUnitario >= 0)
                && orden.Detalles
                    .Select(d => d.IdServicio)
                    .Distinct().Count() == orden.Detalles.Count;
        }

        /// <summary>Calcula el subtotal, impuesto y total.</summary>
        public static void CalcularTotales(OrdenServicio orden)
        {
            var configuracion = ConfiguracionServicio.Cargar();

            decimal subtotal = orden.Detalles.Sum(
                d => d.Importe);

            // Seleccionamos la tarifa correspondiente.
            Tarifa tarifa = orden.TipoServicio switch
            {
                "Estandar" => new TarifaEstandar(),
                "Urgente" => new TarifaUrgente(),
                "Garantia" => new TarifaGarantia(),
                _ => throw new ArgumentException(
                    "Tipo de servicio no válido.")
            };

            // Aplicamos el polimorfismo.
            orden.Subtotal = Math.Round(
                tarifa.Calcular(subtotal), 2);

            // Obtenemos el impuesto desde el JSON.
            orden.Impuesto = Math.Round(
                orden.Subtotal * configuracion.Impuesto, 2);

            orden.Total = orden.Subtotal + orden.Impuesto;
        }

        /// <summary>Comprueba si dos horarios se cruzan.</summary>
        public static bool HorariosSeCruzan(
            TimeSpan inicio1, TimeSpan fin1,
            TimeSpan inicio2, TimeSpan fin2)
        {
            return inicio1 < fin2 && fin1 > inicio2;
        }

        /// <summary>Valida los datos generales de la orden.</summary>
        public static bool ValidarOrden(OrdenServicio orden)
        {
            return orden.IdOrden > 0
                && orden.IdMascota > 0
                && orden.IdVeterinario > 0
                && ValidarHorarioHospital(
                    orden.HoraInicio, orden.HoraFin)
                && ValidarDiagnostico(orden.Diagnostico)
                && ValidarTipo(orden.TipoServicio)
                && ValidarEstatus(orden.Estatus)
                && ValidarDetalles(orden);
        }
    }
}