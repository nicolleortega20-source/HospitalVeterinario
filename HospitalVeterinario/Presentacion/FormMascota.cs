using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Presentacion
{
    /// <summary>
    /// Formulario para administrar las mascotas del hospital.
    /// </summary>
    public partial class FormMascota : Form
    {
        private List<Mascota> _mascotas = new List<Mascota>();
        private bool _ingles = false;
        private int? _idSeleccionado;

        /// <summary>
        /// Inicializa el formulario y sus eventos.
        /// </summary>
        public FormMascota()
        {
            InitializeComponent();

            Load += FormMascota_Load;

            btnAgregar.Click += btnAgregar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnBuscar.Click += btnBuscar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            dgvMascotas.CellClick += dgvMascotas_CellClick;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            txtId.KeyPress += txtId_KeyPress;

            cmbIdioma.SelectedIndexChanged +=
                cmbIdioma_SelectedIndexChanged;
        }

        /// <summary>
        /// Carga los datos al abrir el formulario.
        /// </summary>
        private void FormMascota_Load(object? sender, EventArgs e)
        {
            cmbEspecie.Items.AddRange(new object[]
            {
                "Perro", "Gato", "Ave",
                "Conejo", "Hamster", "Otro"
            });

            cmbSexo.Items.AddRange(new object[]
            {
                "Macho", "Hembra"
            });

            cmbIdioma.Items.AddRange(new object[]
            {
                "Español", "English"
            });

            dtpFecha.MaxDate = DateTime.Today;

            CargarClientes();
            CargarMascotas();

            try
            {
                Configuracion config =
                    ConfiguracionServicio.Cargar();

                lblTitulo.Text = config.NombreNegocio;

                cmbIdioma.SelectedIndex =
                    config.Idioma == "en" ? 1 : 0;
            }
            catch (Exception)
            {
                cmbIdioma.SelectedIndex = 0;
            }

            LimpiarCampos();
        }

        /// <summary>
        /// Carga los dueños registrados en la base de datos.
        /// </summary>
        private void CargarClientes()
        {
            cmbCliente.DataSource =
                ClienteRepositorio.ObtenerClientes();

            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";
            cmbCliente.SelectedIndex = -1;
        }

        /// <summary>
        /// Carga las mascotas en la tabla.
        /// </summary>
        private void CargarMascotas()
        {
            _mascotas = MascotaRepositorio.ObtenerMascotas();

            FiltrarMascotas();
        }

        /// <summary>
        /// Traduce un texto según el idioma seleccionado.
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
        /// Actualiza los textos del formulario.
        /// </summary>
        private void AplicarIdioma()
        {
            lblSubtitulo.Text =
                Traducir("Gestión de mascotas", "Pet management");

            lblId.Text = Traducir("ID Mascota", "Pet ID");
            lblNombre.Text = Traducir("Nombre", "Name");
            lblEspecie.Text = Traducir("Especie", "Species");
            lblRaza.Text = Traducir("Raza", "Breed");

            lblFecha.Text =
                Traducir("Fecha de nacimiento", "Birth date");

            lblSexo.Text = Traducir("Sexo", "Sex");
            lblCliente.Text = Traducir("Dueño", "Owner");
            lblIdioma.Text = Traducir("Idioma", "Language");
            lblBuscar.Text = Traducir("Buscar:", "Search:");

            lblRegistros.Text =
                Traducir("Mascotas registradas", "Registered pets");

            btnAgregar.Text = Traducir("＋ Agregar", "＋ Add");
            btnModificar.Text = Traducir("✎ Modificar", "✎ Edit");
            btnEliminar.Text = Traducir("✕ Eliminar", "✕ Delete");
            btnBuscar.Text = Traducir("⌕ Buscar", "⌕ Search");
            btnLimpiar.Text = Traducir("↻ Limpiar", "↻ Clear");

            txtBuscar.PlaceholderText =
                Traducir("Buscar mascota", "Search pet");

            Text = Traducir(
                "Hospital Veterinario - Mascotas",
                "Veterinary Hospital - Pets");

            TraducirColumnas();
        }

        /// <summary>
        /// Traduce los encabezados de la tabla.
        /// </summary>
        private void TraducirColumnas()
        {
            foreach (DataGridViewColumn columna
                in dgvMascotas.Columns)
            {
                switch (columna.DataPropertyName)
                {
                    case "IdMascota":
                        columna.HeaderText =
                            Traducir("ID Mascota", "Pet ID");
                        break;

                    case "Nombre":
                        columna.HeaderText =
                            Traducir("Nombre", "Name");
                        break;

                    case "Especie":
                        columna.HeaderText =
                            Traducir("Especie", "Species");
                        break;

                    case "Raza":
                        columna.HeaderText =
                            Traducir("Raza", "Breed");
                        break;

                    case "FechaNacimiento":
                        columna.HeaderText =
                            Traducir("Nacimiento", "Birth date");

                        columna.DefaultCellStyle.Format =
                            "dd/MM/yyyy";
                        break;

                    case "Sexo":
                        columna.HeaderText =
                            Traducir("Sexo", "Sex");
                        break;

                    case "IdCliente":
                        columna.HeaderText =
                            Traducir("ID Dueño", "Owner ID");
                        break;
                }
            }
        }

        /// <summary>
        /// Permite escribir únicamente números en el ID.
        /// </summary>
        private void txtId_KeyPress(
            object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar)
                && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        /// <summary>
        /// Obtiene los datos escritos en el formulario.
        /// </summary>
        private Mascota ObtenerDatos()
        {
            int.TryParse(txtId.Text, out int id);

            return new Mascota
            {
                IdMascota = id,
                Nombre = txtNombre.Text.Trim(),
                Especie = cmbEspecie.Text.Trim(),
                Raza = txtRaza.Text.Trim(),

                FechaNacimiento = dtpFecha.Checked
                    ? dtpFecha.Value.Date : null,

                Sexo = cmbSexo.Text,

                IdCliente = cmbCliente.SelectedValue is int cliente
                    ? cliente : 0
            };
        }

        /// <summary>
        /// Comprueba los datos antes de guardar.
        /// </summary>
        private bool ValidarDatos()
        {
            Mascota mascota = ObtenerDatos();

            if (!MascotaServicio.ValidarMascota(mascota))
            {
                MessageBox.Show(Traducir(
                    "Revisa los datos y selecciona un dueño.",
                    "Check the information and select an owner."));

                return false;
            }

            return true;
        }

        /// <summary>
        /// Agrega una mascota.
        /// </summary>
        private void btnAgregar_Click(
            object? sender, EventArgs e)
        {
            if (!ValidarDatos())
                return;

            Mascota mascota = ObtenerDatos();

            if (MascotaRepositorio.ExisteMascota(
                mascota.IdMascota))
            {
                MessageBox.Show(Traducir(
                    "El ID ya está registrado.",
                    "The ID already exists."));

                return;
            }

            if (MascotaRepositorio.AgregarMascota(mascota))
            {
                MessageBox.Show(Traducir(
                    "Mascota agregada correctamente.",
                    "Pet added successfully."));

                LimpiarCampos();
                CargarMascotas();
            }
            else
            {
                MessageBox.Show(Traducir(
                    "No se pudo agregar la mascota.",
                    "The pet could not be added."));
            }
        }

        /// <summary>
        /// Modifica una mascota registrada.
        /// </summary>
        private void btnModificar_Click(
            object? sender, EventArgs e)
        {
            if (!_idSeleccionado.HasValue)
            {
                MessageBox.Show(Traducir(
                    "Primero selecciona una mascota.",
                    "Select a pet first."));

                return;
            }

            if (!ValidarDatos())
                return;

            Mascota mascota = ObtenerDatos();

            mascota.IdMascota = _idSeleccionado.Value;

            if (MascotaRepositorio.ActualizarMascota(mascota))
            {
                MessageBox.Show(Traducir(
                    "Mascota modificada correctamente.",
                    "Pet updated successfully."));

                LimpiarCampos();
                CargarMascotas();
            }
            else
            {
                MessageBox.Show(Traducir(
                    "No se pudo modificar la mascota.",
                    "The pet could not be updated."));
            }
        }

        /// <summary>
        /// Elimina una mascota seleccionada.
        /// </summary>
        private void btnEliminar_Click(
            object? sender, EventArgs e)
        {
            if (!_idSeleccionado.HasValue)
            {
                MessageBox.Show(Traducir(
                    "Selecciona una mascota.",
                    "Select a pet."));

                return;
            }

            DialogResult respuesta = MessageBox.Show(
                Traducir(
                    "¿Deseas eliminar esta mascota?",
                    "Do you want to delete this pet?"),
                Traducir("Confirmar", "Confirm"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            if (MascotaRepositorio.EliminarMascota(
                _idSeleccionado.Value))
            {
                MessageBox.Show(Traducir(
                    "Mascota eliminada correctamente.",
                    "Pet deleted successfully."));

                LimpiarCampos();
                CargarMascotas();
            }
            else
            {
                MessageBox.Show(Traducir(
                    "No se pudo eliminar. Revisa si tiene órdenes.",
                    "Could not delete. Check related orders."));
            }
        }

        /// <summary>
        /// Busca una mascota mediante su ID.
        /// </summary>
        private void btnBuscar_Click(
            object? sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
                texto = txtId.Text.Trim();

            if (!int.TryParse(texto, out int id) || id <= 0)
            {
                MessageBox.Show(Traducir(
                    "Ingresa un ID válido.",
                    "Enter a valid ID."));

                return;
            }

            Mascota? mascota =
                MascotaRepositorio.ObtenerMascotaPorClave(id);

            if (mascota != null)
            {
                MostrarDatos(mascota);
            }
            else
            {
                MessageBox.Show(Traducir(
                    "Mascota no encontrada.",
                    "Pet not found."));
            }
        }

        /// <summary>
        /// Realiza la búsqueda en tiempo real.
        /// </summary>
        private void txtBuscar_TextChanged(
            object? sender, EventArgs e)
        {
            FiltrarMascotas();
        }

        /// <summary>
        /// Filtra por ID exacto, nombre, especie o raza.
        /// </summary>
        private void FiltrarMascotas()
        {
            string texto = txtBuscar.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
            {
                dgvMascotas.DataSource = _mascotas;
            }
            else if (int.TryParse(texto, out int id))
            {
                dgvMascotas.DataSource = _mascotas
                    .Where(m => m.IdMascota == id)
                    .ToList();
            }
            else
            {
                dgvMascotas.DataSource = _mascotas
                    .Where(m =>
                        m.Nombre.Contains(texto,
                            StringComparison.OrdinalIgnoreCase)
                        || m.Especie.Contains(texto,
                            StringComparison.OrdinalIgnoreCase)
                        || m.Raza.Contains(texto,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            TraducirColumnas();
        }

        /// <summary>
        /// Obtiene los datos de la fila seleccionada.
        /// </summary>
        private void dgvMascotas_CellClick(
            object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvMascotas.Rows[e.RowIndex].DataBoundItem
                is Mascota mascota)
            {
                MostrarDatos(mascota);
            }
        }

        /// <summary>
        /// Muestra los datos de una mascota.
        /// </summary>
        private void MostrarDatos(Mascota mascota)
        {
            _idSeleccionado = mascota.IdMascota;

            txtId.Text = mascota.IdMascota.ToString();
            txtId.ReadOnly = true;

            txtNombre.Text = mascota.Nombre;
            cmbEspecie.Text = mascota.Especie;
            txtRaza.Text = mascota.Raza;
            cmbSexo.SelectedItem = mascota.Sexo;
            cmbCliente.SelectedValue = mascota.IdCliente;

            dtpFecha.Value =
                mascota.FechaNacimiento ?? DateTime.Today;

            dtpFecha.Checked =
                mascota.FechaNacimiento.HasValue;
        }

        /// <summary>
        /// Evento del botón limpiar.
        /// </summary>
        private void btnLimpiar_Click(
            object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        /// <summary>
        /// Limpia los campos del formulario.
        /// </summary>
        private void LimpiarCampos()
        {
            _idSeleccionado = null;

            txtId.ReadOnly = false;
            txtId.Clear();
            txtNombre.Clear();
            txtRaza.Clear();
            txtBuscar.Clear();

            cmbEspecie.SelectedIndex = -1;
            cmbEspecie.Text = "";
            cmbSexo.SelectedIndex = -1;
            cmbCliente.SelectedIndex = -1;

            dtpFecha.Value = DateTime.Today;
            dtpFecha.Checked = false;

            dgvMascotas.ClearSelection();

            txtId.Focus();
        }
    }
}