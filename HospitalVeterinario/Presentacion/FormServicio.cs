
using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Presentacion
{
    /// <summary>Formulario para administrar servicios.</summary>
    public partial class FormServicio : Form
    {
        private List<Servicio> datos = new();
        private bool ingles;
        private int? seleccionado;
        /// <summary>Inicializa el formulario y sus eventos.</summary>
        public FormServicio()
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
            dgvDatos.CellClick += (_, e) => { if (e.RowIndex >= 0 && dgvDatos.Rows[e.RowIndex].DataBoundItem is Servicio dato) Mostrar(dato); };
            txtIdServicio.KeyPress += SoloNumeros;
            txtPrecio.KeyPress += (_, e) => { if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar.ToString() != System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator) e.Handled = true; };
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
            Text = lblSubtitulo.Text = T("Servicios", "Services");
            lblIdServicio.Text = T("ID", "ID");
            lblNombre.Text = T("Nombre", "Name");
            lblDescripcion.Text = T("Descripción", "Description");
            lblPrecio.Text = T("Precio", "Price");
            lblIdioma.Text = T("Idioma", "Language");
            lblBuscar.Text = T("Buscar", "Search");
            btnAgregar.Text = T("Agregar", "Add");
            btnModificar.Text = T("Modificar", "Edit");
            btnEliminar.Text = T("Eliminar", "Delete");
            btnBuscar.Text = T("Buscar", "Search");
            btnLimpiar.Text = T("Limpiar", "Clear");
            if (dgvDatos.Columns["IdServicio"] is DataGridViewColumn c1)
                c1.HeaderText = T("ID", "ID");

            if (dgvDatos.Columns["Nombre"] is DataGridViewColumn c2)
                c2.HeaderText = T("Nombre", "Name");

            if (dgvDatos.Columns["Descripcion"] is DataGridViewColumn c3)
                c3.HeaderText = T("Descripción", "Description");

            if (dgvDatos.Columns["Precio"] is DataGridViewColumn c4)
                c4.HeaderText = T("Precio", "Price");
        }
        private void Cargar() { datos = ServicioRepositorio.ObtenerServicios(); Filtrar(); }
        private void Filtrar()
        {
            string q = txtBuscar.Text.Trim();
            dgvDatos.DataSource = datos.Where(d => q.Length == 0 || (int.TryParse(q, out int id) ? d.IdServicio == id : d.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase))).ToList();
            AplicarIdioma();
        }
        private void Guardar(bool modificar)
        {
            if (modificar && seleccionado == null) { MessageBox.Show(T("Selecciona un registro.", "Select a record.")); return; }
            if (!int.TryParse(txtIdServicio.Text, out int id)) { MessageBox.Show(T("ID inválido.", "Invalid ID.")); return; }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio)) { MessageBox.Show(T("Precio inválido.", "Invalid price.")); return; }
            var dato = new Servicio
            {
                IdServicio = id,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Precio = precio
            };
            if (!ServicioServicio.ValidarServicio(dato)) { MessageBox.Show(T("Revisa los datos ingresados.", "Check entered data.")); return; }
            if (!modificar && ServicioRepositorio.ExisteServicio(id)) { MessageBox.Show(T("El ID ya existe.", "ID already exists.")); return; }
            bool ok = modificar ? ServicioRepositorio.ActualizarServicio(dato) : ServicioRepositorio.AgregarServicio(dato);
            MessageBox.Show(ok ? T("Registro guardado.", "Record saved.") : T("No se guardó el registro.", "Record not saved."));
            if (ok) { Limpiar(); Cargar(); }
        }
        private void Eliminar()
        {
            if (seleccionado == null) { MessageBox.Show(T("Selecciona un registro.", "Select a record.")); return; }
            if (MessageBox.Show(T("¿Eliminar registro?", "Delete record?"), Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (ServicioRepositorio.EliminarServicio(seleccionado.Value)) { Limpiar(); Cargar(); }
            else MessageBox.Show(T("No se pudo eliminar.", "Could not delete."));
        }
        private void Buscar()
        {
            if (!int.TryParse(string.IsNullOrWhiteSpace(txtBuscar.Text) ? txtIdServicio.Text : txtBuscar.Text, out int id)) { MessageBox.Show(T("Escribe un ID.", "Enter an ID.")); return; }
            var dato = ServicioRepositorio.ObtenerServicioPorClave(id);
            if (dato == null) MessageBox.Show(T("Registro no encontrado.", "Record not found.")); else Mostrar(dato);
        }
        private void Mostrar(Servicio dato)
        {
            txtIdServicio.Text = dato.IdServicio.ToString();
            txtNombre.Text = dato.Nombre.ToString();
            txtDescripcion.Text = dato.Descripcion.ToString();
            txtPrecio.Text = dato.Precio.ToString();
            seleccionado = dato.IdServicio;
            txtIdServicio.ReadOnly = true;
            btnAgregar.Enabled = false;
        }
        private void Limpiar()
        {
            txtIdServicio.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            seleccionado = null;
            txtIdServicio.ReadOnly = false;
            btnAgregar.Enabled = true;
            txtBuscar.Clear();
            dgvDatos.ClearSelection();
        }
    }
}
