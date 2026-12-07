namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Clase base para calcular las tarifas.
    /// </summary>
    public abstract class Tarifa
    {
        /// <summary>Calcula el importe según el tipo de servicio.</summary>
        public abstract decimal Calcular(decimal subtotal);
    }

    /// <summary>
    /// Tarifa normal sin cargos adicionales.
    /// </summary>
    public class TarifaEstandar : Tarifa
    {
        public override decimal Calcular(decimal subtotal)
        {
            return subtotal;
        }
    }

    /// <summary>
    /// Tarifa para servicios de urgencia.
    /// </summary>
    public class TarifaUrgente : Tarifa
    {
        public override decimal Calcular(decimal subtotal)
        {
            // Se agrega un 20% por urgencia.
            return subtotal * 1.20m;
        }
    }

    /// <summary>
    /// Tarifa para servicios con garantía.
    /// </summary>
    public class TarifaGarantia : Tarifa
    {
        public override decimal Calcular(decimal subtotal)
        {
            // Se aplica un descuento del 50%.
            return subtotal * 0.50m;
        }
    }
}