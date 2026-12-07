using System;
using System.Collections.Generic;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Presentacion
{
    /// <summary>
    /// Formulario para administrar los clientes.
    /// </summary>
    public partial class FormCliente : Form
    {
        private List<Cliente> _clientes = new List<Cliente>();
        private bool _ingles = false;

        /// <summary>
        /// Inicializa el formulario y sus eventos.
        /// </summary>
        public FormCliente()
        {
            InitializeComponent();

            Load += FormCliente_Load;

            btnAgregar.Click += btnAgregar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvClientes.CellClick += dgvClientes_CellClick;

            txtBuscar.TextChanged += txtBuscar_TextChanged;

            txtId.KeyPress += SoloNumeros_KeyPress;
            txtTelefono.KeyPress += SoloNumeros_KeyPress;

            cmbIdioma.SelectedIndexChanged += cmbIdioma_SelectedIndexChanged;
        }

        /// <summary>
        /// Carga los clientes y los idiomas disponibles.
        /// </summary>
        private void FormCliente_Load(object? sender, EventArgs e)
        {
            cmbIdioma.Items.Clear();
            cmbIdioma.Items.Add("Español");
            cmbIdioma.Items.Add("English");

            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdioma.SelectedIndex = 0;

            CargarClientes();
        }

        /// <summary>
        /// Devuelve el texto según el idioma seleccionado.
        /// </summary>
        private string Traducir(string espanol, string ingles)
        {
            return _ingles ? ingles : espanol;
        }

        /// <summary>
        /// Cambia el idioma del formulario.
        /// </summary>
        private void cmbIdioma_SelectedIndexChanged(
            object? sender, EventArgs e)
        {
            _ingles = cmbIdioma.SelectedIndex == 1;

            AplicarIdioma();
        }

        /// <summary>
        /// Actualiza los textos de los controles.
        /// </summary>
        private void AplicarIdioma()
        {
            Text = Traducir(
                "Hospital Veterinario - Clientes",
                "Veterinary Hospital - Customers");

            lblSubtitulo.Text = Traducir(
                "Gestión de clientes", "Customer management");

            lblId.Text = Traducir("ID Cliente", "Customer ID");
            lblNombre.Text = Traducir("Nombre", "Name");
            lblTelefono.Text = Traducir("Teléfono", "Phone");
            lblEmail.Text = Traducir("Correo electrónico", "Email");
            lblDireccion.Text = Traducir("Dirección", "Address");

            lblRegistros.Text = Traducir(
                "Clientes registrados", "Registered customers");

            lblBuscar.Text = Traducir("Buscar cliente:", "Search customer:");
            lblIdioma.Text = Traducir("Idioma:", "Language:");

            btnAgregar.Text = Traducir("＋ Agregar", "＋ Add");
            btnModificar.Text = Traducir("✎ Modificar", "✎ Edit");
            btnEliminar.Text = Traducir("✕ Eliminar", "✕ Delete");
            btnBuscar.Text = Traducir("⌕ Buscar", "⌕ Search");
            btnLimpiar.Text = Traducir("↻ Limpiar", "↻ Clear");

            txtBuscar.PlaceholderText = Traducir(
                "Nombre, ID o correo",
                "Name, ID or email");

            TraducirColumnas();
        }

        /// <summary>
        /// Cambia el idioma de los encabezados de la tabla.
        /// </summary>
        private void TraducirColumnas()
        {
            foreach (DataGridViewColumn columna in dgvClientes.Columns)
            {
                switch (columna.DataPropertyName)
                {
                    case "IdCliente":
                        columna.HeaderText =
                            Traducir("ID Cliente", "Customer ID");
                        break;

                    case "Nombre":
                        columna.HeaderText =
                            Traducir("Nombre", "Name");
                        break;

                    case "Telefono":
                        columna.HeaderText =
                            Traducir("Teléfono", "Phone");
                        break;

                    case "Email":
                        columna.HeaderText =
                            Traducir("Correo", "Email");
                        break;

                    case "Direccion":
                        columna.HeaderText =
                            Traducir("Dirección", "Address");
                        break;
                }
            }
        }

        /// <summary>
        /// Permite ingresar únicamente números.
        /// </summary>
        private void SoloNumeros_KeyPress(
            object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Consulta los clientes registrados en SQL Server.
        /// </summary>
        private void CargarClientes()
        {
            _clientes = ClienteRepositorio.ObtenerClientes();

            FiltrarClientes();
        }

        /// <summary>
        /// Filtra por ID exacto o por nombre y correo.
        /// </summary>
        private void FiltrarClientes()
        {
            string buscar = txtBuscar.Text.Trim();
            List<Cliente> resultado;

            if (string.IsNullOrWhiteSpace(buscar))
            {
                resultado = _clientes;
            }
            else if (int.TryParse(buscar, out int id))
            {
                // Si se escribe un número, buscamos el ID exacto
                resultado = _clientes.FindAll(cliente =>
                    cliente.IdCliente == id);
            }
            else
            {
                // Si se escribe texto, buscamos por nombre o correo
                resultado = _clientes.FindAll(cliente =>
                    (cliente.Nombre ?? "").Contains(buscar,
                        StringComparison.OrdinalIgnoreCase) ||
                    (cliente.Email ?? "").Contains(buscar,
                        StringComparison.OrdinalIgnoreCase));
            }

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = resultado;

            TraducirColumnas();

            dgvClientes.ClearSelection();
        }

        /// <summary>
        /// Realiza la búsqueda mientras el usuario escribe.
        /// </summary>
        private void txtBuscar_TextChanged(
            object? sender, EventArgs e)
        {
            FiltrarClientes();
        }

        /// <summary>
        /// Limpia las cajas de texto del formulario.
        /// </summary>
        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtBuscar.Clear();

            dgvClientes.ClearSelection();
            txtId.Focus();
        }

        /// <summary>
        /// Verifica que el ID sea un número positivo.
        /// </summary>
        private bool ValidarId()
        {
            if (!ClienteServicio.ValidarId(txtId.Text))
            {
                MessageBox.Show(Traducir(
                    "Ingresa un ID válido.",
                    "Enter a valid ID."));

                txtId.Focus();

                return false;
            }

            return true;
        }

        /// <summary>
        /// Verifica los datos ingresados por el usuario.
        /// </summary>
        private bool ValidarDatos()
        {
            if (!ValidarId())
                return false;

            if (!ClienteServicio.ValidarNombre(txtNombre.Text.Trim()))
            {
                MessageBox.Show(Traducir("Ingresa un nombre válido.",
                    "Enter a valid name."));
                txtNombre.Focus();
                return false;
            }

            if (!ClienteServicio.ValidarTelefono(txtTelefono.Text.Trim()))
            {
                MessageBox.Show(Traducir("Ingresa un teléfono válido.",
                    "Enter a valid phone number."));
                txtTelefono.Focus();
                return false;
            }

            if (!ClienteServicio.ValidarEmail(txtEmail.Text.Trim()))
            {
                MessageBox.Show(Traducir("Ingresa un correo válido.",
                    "Enter a valid email address."));
                txtEmail.Focus();
                return false;
            }

            if (!ClienteServicio.ValidarDireccion(txtDireccion.Text.Trim()))
            {
                MessageBox.Show(Traducir("La dirección es demasiado larga.",
                    "The address is too long."));
                txtDireccion.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Crea un cliente con los datos del formulario.
        /// </summary>
        private Cliente ObtenerDatos()
        {
            return new Cliente(
                int.Parse(txtId.Text),
                txtNombre.Text.Trim(),
                txtTelefono.Text.Trim(),
                txtEmail.Text.Trim(),
                txtDireccion.Text.Trim()
            );
        }

        /// <summary>
        /// Registra un cliente en la base de datos.
        /// </summary>
        private void btnAgregar_Click(object? sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Cliente cliente = ObtenerDatos();

            if (ClienteRepositorio.ExisteCliente(cliente.IdCliente))
            {
                MessageBox.Show(Traducir(
                    "El ID del cliente ya existe.",
                    "The customer ID already exists."));

                return;
            }

            if (ClienteRepositorio.AgregarCliente(cliente))
            {
                MessageBox.Show(Traducir(
                    "Cliente agregado correctamente.",
                    "Customer added successfully."));

                Limpiar();
                CargarClientes();
            }
            else
            {
                MessageBox.Show(Traducir(
                    "No se pudo agregar el cliente.",
                    "The customer could not be added."));
            }
        }

        /// <summary>
        /// Actualiza los datos de un cliente.
        /// </summary>
        private void btnModificar_Click(object? sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Cliente cliente = ObtenerDatos();

            if (!ClienteRepositorio.ExisteCliente(cliente.IdCliente))
            {
                MessageBox.Show(Traducir(
                    "El cliente no existe.",
                    "The customer does not exist."));

                return;
            }

            if (ClienteRepositorio.ActualizarCliente(cliente))
            {
                MessageBox.Show(Traducir(
                    "Cliente modificado correctamente.",
                    "Customer updated successfully."));

                Limpiar();
                CargarClientes();
            }
            else
            {
                MessageBox.Show(Traducir(
                    "No se pudo modificar el cliente.",
                    "The customer could not be updated."));
            }
        }

        /// <summary>
        /// Elimina un cliente después de solicitar confirmación.
        /// </summary>
        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (!ValidarId())
                return;

            int id = int.Parse(txtId.Text);

            if (!ClienteRepositorio.ExisteCliente(id))
            {
                MessageBox.Show(Traducir(
                    "El cliente no existe.",
                    "The customer does not exist."));

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                Traducir(
                    "¿Deseas eliminar este cliente?",
                    "Do you want to delete this customer?"),
                Traducir(
                    "Confirmar eliminación",
                    "Confirm deletion"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta != DialogResult.Yes)
                return;

            if (ClienteRepositorio.EliminarCliente(id))
            {
                MessageBox.Show(Traducir(
                    "Cliente eliminado correctamente.",
                    "Customer deleted successfully."));

                Limpiar();
                CargarClientes();
            }
            else
            {
                MessageBox.Show(Traducir(
                    "No se pudo eliminar el cliente. Verifica si tiene mascotas registradas.",
                    "The customer could not be deleted. Check if they have registered pets."));
            }
        }

        /// <summary>
        /// Busca un cliente por su ID.
        /// </summary>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            // Usamos la barra de búsqueda o el campo ID
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
                texto = txtId.Text.Trim();

            if (!ClienteServicio.ValidarId(texto))
            {
                MessageBox.Show(Traducir(
                    "Ingresa un ID válido.",
                    "Enter a valid ID."));
                return;
            }

            int id = int.Parse(texto);

            Cliente? cliente =
                ClienteRepositorio.ObtenerClientePorClave(id);

            if (cliente != null)
            {
                MostrarDatos(cliente);
            }
            else
            {
                MessageBox.Show(Traducir(
                    "Cliente no encontrado.",
                    "Customer not found."));
            }
        }

        /// <summary>
        /// Muestra los datos del cliente seleccionado.
        /// </summary>
        private void MostrarDatos(Cliente cliente)
        {
            txtId.Text = cliente.IdCliente.ToString();
            txtNombre.Text = cliente.Nombre;
            txtTelefono.Text = cliente.Telefono;
            txtEmail.Text = cliente.Email;
            txtDireccion.Text = cliente.Direccion;
        }

        /// <summary>
        /// Limpia los campos al presionar el botón.
        /// </summary>
        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            Limpiar();
        }

        /// <summary>
        /// Muestra los datos de la fila seleccionada.
        /// </summary>
        private void dgvClientes_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Cliente? cliente =
                    dgvClientes.Rows[e.RowIndex].DataBoundItem
                    as Cliente;

                if (cliente != null)
                {
                    MostrarDatos(cliente);
                }
            }
        }
    }
}