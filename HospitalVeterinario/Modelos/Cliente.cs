namespace HospitalVeterinario.Modelos
{
    /// <summary>
    /// Clase para almacenar los datos de los clientes
    /// del hospital veterinario.
    /// </summary>
    public class Cliente
    {
        /// <summary>
        /// Identificador del cliente.
        /// </summary>
        public int IdCliente { get; set; }

        /// <summary>
        /// Nombre completo del cliente.
        /// </summary>
        public string Nombre { get; set; }

        /// <summary>
        /// Número de teléfono del cliente.
        /// </summary>
        public string Telefono { get; set; }

        /// <summary>
        /// Correo electrónico del cliente.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Dirección del cliente.
        /// </summary>
        public string Direccion { get; set; }

        /// <summary>
        /// Constructor para inicializar los datos del cliente.
        /// </summary>
        /// <param name="idCliente">ID del cliente.</param>
        /// <param name="nombre">Nombre del cliente.</param>
        /// <param name="telefono">Teléfono del cliente.</param>
        /// <param name="email">Correo electrónico.</param>
        /// <param name="direccion">Dirección del cliente.</param>
        public Cliente(int idCliente, string nombre,
                       string telefono, string email,
                       string direccion)
        {
            IdCliente = idCliente;
            Nombre = nombre;
            Telefono = telefono;
            Email = email;
            Direccion = direccion;
        }
    }
}