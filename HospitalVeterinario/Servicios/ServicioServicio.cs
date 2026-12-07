using HospitalVeterinario.Modelos;

namespace HospitalVeterinario.Servicios
{
    /// <summary>
    /// Valida los datos de los servicios del hospital.
    /// </summary>
    public static class ServicioServicio
    {
        /// <summary>Valida el identificador.</summary>
        public static bool ValidarId(string id)
        {
            return int.TryParse(id, out int numero) && numero > 0;
        }

        /// <summary>Valida el nombre del servicio.</summary>
        public static bool ValidarNombre(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre)
                && nombre.Length <= 80;
        }

        /// <summary>Valida la descripción.</summary>
        public static bool ValidarDescripcion(string descripcion)
        {
            return descripcion.Length <= 150;
        }

        /// <summary>Comprueba que el precio sea válido.</summary>
        public static bool ValidarPrecio(decimal precio)
        {
            return precio >= 0
                && precio <= 99999999.99m
                && decimal.Round(precio, 2) == precio;
        }

        /// <summary>Comprueba todos los datos del servicio.</summary>
        public static bool ValidarServicio(Servicio servicio)
        {
            return servicio.IdServicio > 0
                && ValidarNombre(servicio.Nombre)
                && ValidarDescripcion(servicio.Descripcion)
                && ValidarPrecio(servicio.Precio);
        }
    }
}