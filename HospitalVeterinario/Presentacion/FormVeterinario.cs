using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Presentacion
{
    /// <summary>Formulario para administrar veterinarios.</summary>
    public partial class FormVeterinario : Form
    {
        private List<Veterinario> datos = new();
        private bool ingles;
        private int? seleccionado;
        /// <summary>Inicializa el formulario y sus eventos.</summary>
        public FormVeterinario()
        {
            InitializeComponent();
            Load += (_, _) => Ejecutar(() => {
                var config = ConfiguracionServicio.Cargar();
                lblTitulo.Text = config.NombreNegocio;
                cmbIdioma.Items.AddRange(new object[] { "Español", "English" });
                cmbIdioma.SelectedIndex = config.Idioma == "en" ? 1 : 0;
                Cargar();
            });
            cmbIdioma.SelectedIndexChanged += (_, _) => { ingles = cmbIdioma.SelectedIndex == 1; AplicarIdioma(); };
            btnAgregar.Click += (_, _) => Ejecutar(() => Guardar(false));
            btnModificar.Click += (_, _) => Ejecutar(() => Guardar(true));
            btnEliminar.Click += (_, _) => Ejecutar(Eliminar);
            btnLimpiar.Click += (_, _) => Limpiar();
            btnBuscar.Click += (_, _) => Ejecutar(Buscar);
            txtBuscar.TextChanged += (_, _) => Filtrar();
            dgvDatos.CellClick += (_, e) => { if (e.RowIndex >= 0 && dgvDatos.Rows[e.RowIndex].DataBoundItem is Veterinario dato) Mostrar(dato); };
            txtIdVeterinario.KeyPress += SoloNumeros;
            txtTelefono.KeyPress += SoloNumeros;
        }
        private void SoloNumeros(object? sender, KeyPressEventArgs e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        private string T(string es, string en) => ingles ? en : es;
        private void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception) { MessageBox.Show(T("No se pudo realizar la operación. Revisa los datos y la conexión.", "Operation failed. Check data and connection.")); }
        }
        private void AplicarIdioma()
        {
            Text = lblSubtitulo.Text = T("Veterinarios", "Veterinarians");
            lblIdVeterinario.Text = T("ID", "ID");
            lblNombre.Text = T("Nombre", "Name");
            lblEspecialidad.Text = T("Especialidad", "Specialty");
            lblTelefono.Text = T("Teléfono", "Phone");
            lblEmail.Text = T("Correo", "Email");
            lblIdioma.Text = T("Idioma", "Language");
            lblBuscar.Text = T("Buscar", "Search");
            btnAgregar.Text = T("Agregar", "Add");
            btnModificar.Text = T("Modificar", "Edit");
            btnEliminar.Text = T("Eliminar", "Delete");
            btnBuscar.Text = T("Buscar", "Search");
            btnLimpiar.Text = T("Limpiar", "Clear");
            if (dgvDatos.Columns["IdVeterinario"] is DataGridViewColumn c1)
                c1.HeaderText = T("ID", "ID");

            if (dgvDatos.Columns["Nombre"] is DataGridViewColumn c2)
                c2.HeaderText = T("Nombre", "Name");

            if (dgvDatos.Columns["Especialidad"] is DataGridViewColumn c3)
                c3.HeaderText = T("Especialidad", "Specialty");

            if (dgvDatos.Columns["Telefono"] is DataGridViewColumn c4)
                c4.HeaderText = T("Teléfono", "Phone");

            if (dgvDatos.Columns["Email"] is DataGridViewColumn c5)
                c5.HeaderText = T("Correo", "Email");
        }
        private void Cargar() { datos = VeterinarioRepositorio.ObtenerVeterinarios(); Filtrar(); }
        private void Filtrar()
        {
            string q = txtBuscar.Text.Trim();
            dgvDatos.DataSource = datos.Where(d => q.Length == 0 || (int.TryParse(q, out int id) ? d.IdVeterinario == id : d.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase))).ToList();
            AplicarIdioma();
        }
        private void Guardar(bool modificar)
        {
            if (modificar && seleccionado == null) { MessageBox.Show(T("Selecciona un registro.", "Select a record.")); return; }
            if (!int.TryParse(txtIdVeterinario.Text, out int id)) { MessageBox.Show(T("ID inválido.", "Invalid ID.")); return; }

            var dato = new Veterinario
            {
                IdVeterinario = id,
                Nombre = txtNombre.Text.Trim(),
                Especialidad = txtEspecialidad.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };
            if (!VeterinarioServicio.ValidarVeterinario(dato)) { MessageBox.Show(T("Revisa los datos ingresados.", "Check entered data.")); return; }
            if (!modificar && VeterinarioRepositorio.ExisteVeterinario(id)) { MessageBox.Show(T("El ID ya existe.", "ID already exists.")); return; }
            bool ok = modificar ? VeterinarioRepositorio.ActualizarVeterinario(dato) : VeterinarioRepositorio.AgregarVeterinario(dato);
            MessageBox.Show(ok ? T("Registro guardado.", "Record saved.") : T("No se guardó el registro.", "Record not saved."));
            if (ok) { Limpiar(); Cargar(); }
        }
        private void Eliminar()
        {
            if (seleccionado == null) { MessageBox.Show(T("Selecciona un registro.", "Select a record.")); return; }
            if (MessageBox.Show(T("¿Eliminar registro?", "Delete record?"), Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (VeterinarioRepositorio.EliminarVeterinario(seleccionado.Value)) { Limpiar(); Cargar(); }
            else MessageBox.Show(T("No se pudo eliminar.", "Could not delete."));
        }
        private void Buscar()
        {
            if (!int.TryParse(string.IsNullOrWhiteSpace(txtBuscar.Text) ? txtIdVeterinario.Text : txtBuscar.Text, out int id)) { MessageBox.Show(T("Escribe un ID.", "Enter an ID.")); return; }
            var dato = VeterinarioRepositorio.ObtenerVeterinarioPorClave(id);
            if (dato == null) MessageBox.Show(T("Registro no encontrado.", "Record not found.")); else Mostrar(dato);
        }
        private void Mostrar(Veterinario dato)
        {
            txtIdVeterinario.Text = dato.IdVeterinario.ToString();
            txtNombre.Text = dato.Nombre.ToString();
            txtEspecialidad.Text = dato.Especialidad.ToString();
            txtTelefono.Text = dato.Telefono.ToString();
            txtEmail.Text = dato.Email.ToString();
            seleccionado = dato.IdVeterinario;
            txtIdVeterinario.ReadOnly = true;
            btnAgregar.Enabled = false;
        }
        private void Limpiar()
        {
            txtIdVeterinario.Clear();
            txtNombre.Clear();
            txtEspecialidad.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            seleccionado = null;
            txtIdVeterinario.ReadOnly = false;
            btnAgregar.Enabled = true;
            txtBuscar.Clear();
            dgvDatos.ClearSelection();
        }
    }
}

