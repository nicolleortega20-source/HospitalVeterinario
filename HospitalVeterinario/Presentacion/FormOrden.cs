using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Presentacion
{
    /// <summary>Permite registrar y consultar órdenes de servicio.</summary>
    public partial class FormOrden : Form
    {
        private List<DetalleOrden> detalles = new();
        private int? seleccionado;
        private bool ingles;
        private bool cargando;
        /// <summary>Inicializa los controles y eventos.</summary>
        public FormOrden()
        {
            InitializeComponent();
            Load += (_, _) => Ejecutar(Iniciar);
            btnAgregarDetalle.Click += (_, _) => Ejecutar(AgregarDetalle);
            btnQuitarDetalle.Click += (_, _) => Ejecutar(QuitarDetalle);
            btnGuardar.Click += (_, _) => Ejecutar(() => Guardar(false));
            btnModificar.Click += (_, _) => Ejecutar(() => Guardar(true));
            btnCancelar.Click += (_, _) => Ejecutar(Cancelar);
            btnLimpiar.Click += (_, _) => Ejecutar(Limpiar);
            btnBuscar.Click += (_, _) => Ejecutar(Buscar);
            dgvOrdenes.CellClick += (_, e) => { if (e.RowIndex >= 0 && dgvOrdenes.Rows[e.RowIndex].DataBoundItem is OrdenServicio o) Ejecutar(() => Mostrar(o)); };
            cmbTipo.SelectedIndexChanged += (_, _) => { if (!cargando) Ejecutar(ActualizarDetalles); };
            cmbIdioma.SelectedIndexChanged += (_, _) => { if (!cargando) Ejecutar(Idioma); };
            txtId.KeyPress += (_, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
            txtDiagnostico.MaxLength = 250;
        }
        private string T(string es, string en) => ingles ? en : es;
        private void Ejecutar(Action accion)
        {
            try { accion(); }
            catch (Exception ex) { MessageBox.Show(T("Error: ", "Error: ") + ex.Message); }
        }
        private void Iniciar()
        {
            cargando = true;
            try
            {
                cmbMascota.DisplayMember = "Nombre"; cmbMascota.ValueMember = "IdMascota"; cmbMascota.DataSource = MascotaRepositorio.ObtenerMascotas();
                cmbVeterinario.DisplayMember = "Nombre"; cmbVeterinario.ValueMember = "IdVeterinario"; cmbVeterinario.DataSource = VeterinarioRepositorio.ObtenerVeterinarios();
                cmbServicio.DisplayMember = "Nombre"; cmbServicio.ValueMember = "IdServicio"; cmbServicio.DataSource = ServicioRepositorio.ObtenerServicios();
                cmbTipo.Items.AddRange(new object[] { "Estandar", "Urgente", "Garantia" });
                cmbEstatus.Items.AddRange(new object[] { "Pendiente", "En Proceso", "Finalizada", "Cancelada" });
                cmbIdioma.Items.AddRange(new object[] { "Español", "English" });
                var config = ConfiguracionServicio.Cargar();
                lblTitulo.Text = config.NombreNegocio;
                cmbIdioma.SelectedIndex = config.Idioma == "en" ? 1 : 0;
                Limpiar(); CargarOrdenes();
            }
            finally { cargando = false; }
            Idioma();
        }
        private void Idioma()
        {
            ingles = cmbIdioma.SelectedIndex == 1;
            Text = T("Órdenes de servicio", "Service orders");
            lblMascota.Text = T("Mascota", "Pet"); lblVeterinario.Text = T("Veterinario", "Veterinarian");
            lblFecha.Text = T("Fecha", "Date"); lblInicio.Text = T("Inicio", "Start"); lblFin.Text = T("Fin", "End");
            lblTipo.Text = T("Tipo", "Type"); lblEstatus.Text = T("Estatus", "Status"); lblIdioma.Text = T("Idioma", "Language");
            lblDiagnostico.Text = T("Diagnóstico", "Diagnosis"); lblServicio.Text = T("Servicio", "Service"); lblCantidad.Text = T("Cantidad", "Quantity");
            btnAgregarDetalle.Text = T("Añadir servicio", "Add service"); btnQuitarDetalle.Text = T("Quitar servicio", "Remove service");
            btnGuardar.Text = T("Guardar", "Save"); btnModificar.Text = T("Modificar", "Update"); btnCancelar.Text = T("Cancelar orden", "Cancel order"); btnLimpiar.Text = T("Limpiar", "Clear"); btnBuscar.Text = T("Buscar ID", "Find ID");
            ActualizarDetalles(); Encabezados();
        }
        private void Encabezados()
        {
            foreach (DataGridViewColumn c in dgvOrdenes.Columns)
            {
                c.HeaderText = c.DataPropertyName switch
                {
                    "IdOrden" => "ID",
                    "IdMascota" => T("Mascota", "Pet"),
                    "IdVeterinario" => T("Veterinario", "Vet"),
                    "Fecha" => T("Fecha", "Date"),
                    "HoraInicio" => T("Inicio", "Start"),
                    "HoraFin" => T("Fin", "End"),
                    "Diagnostico" => T("Diagnóstico", "Diagnosis"),
                    "TipoServicio" => T("Tipo", "Type"),
                    "Estatus" => T("Estatus", "Status"),
                    "Subtotal" => "Subtotal",
                    "Impuesto" => T("IVA", "Tax"),
                    "Total" => "Total",
                    _ => c.HeaderText
                };
                if (c.DataPropertyName == "Detalles") c.Visible = false;
            }
        }
        private void CargarOrdenes() { dgvOrdenes.DataSource = OrdenRepositorio.ObtenerOrdenes(); Encabezados(); }
        private void AgregarDetalle()
        {
            if (cmbServicio.SelectedItem is not Servicio s) return;
            var d = detalles.FirstOrDefault(x => x.IdServicio == s.IdServicio);
            if (d == null) detalles.Add(new DetalleOrden { IdServicio = s.IdServicio, Cantidad = (int)numCantidad.Value, PrecioUnitario = s.Precio });
            else d.Cantidad += (int)numCantidad.Value;
            ActualizarDetalles();
        }
        private void QuitarDetalle()
        {
            if (dgvDetalles.CurrentRow?.DataBoundItem is DetalleOrden d) detalles.Remove(d);
            ActualizarDetalles();
        }
        private void ActualizarDetalles()
        {
            dgvDetalles.DataSource = null; dgvDetalles.DataSource = detalles.ToList();
            foreach (DataGridViewColumn c in dgvDetalles.Columns)
            {
                if (c.DataPropertyName == "IdOrden") c.Visible = false;
                c.HeaderText = c.DataPropertyName switch { "IdServicio" => T("ID Servicio", "Service ID"), "Cantidad" => T("Cantidad", "Quantity"), "PrecioUnitario" => T("Precio", "Price"), "Importe" => T("Importe", "Amount"), _ => c.HeaderText };
            }
            var o = new OrdenServicio { TipoServicio = cmbTipo.SelectedItem?.ToString() ?? "Estandar", Detalles = detalles };
            OrdenServicioServicio.CalcularTotales(o);
            lblTotales.Text = $"Subtotal: {o.Subtotal:N2} | {T("IVA", "Tax")}: {o.Impuesto:N2} | Total: {o.Total:N2} {ConfiguracionServicio.Cargar().Moneda}";
        }
        private void Guardar(bool modificar)
        {
            if (!OrdenServicioServicio.ValidarId(txtId.Text) || (modificar && seleccionado == null)) { MessageBox.Show(T("Selecciona una orden o escribe un ID válido.", "Select an order or enter a valid ID.")); return; }
            var o = new OrdenServicio { IdOrden = int.Parse(txtId.Text), IdMascota = cmbMascota.SelectedValue is int m ? m : 0, IdVeterinario = cmbVeterinario.SelectedValue is int v ? v : 0, Fecha = dtpFecha.Value.Date, HoraInicio = dtpInicio.Value.TimeOfDay, HoraFin = dtpFin.Value.TimeOfDay, Diagnostico = txtDiagnostico.Text.Trim(), TipoServicio = cmbTipo.SelectedItem?.ToString() ?? "", Estatus = cmbEstatus.SelectedItem?.ToString() ?? "", Detalles = detalles };
            if (!OrdenServicioServicio.ValidarOrden(o)) { MessageBox.Show(T("Revisa los datos, servicios y horarios del hospital.", "Check data, services and business hours.")); return; }
            if (!modificar && OrdenRepositorio.ExisteOrden(o.IdOrden)) { MessageBox.Show(T("El ID ya existe.", "ID already exists.")); return; }
            if (o.Estatus != "Cancelada" && OrdenRepositorio.ExisteCruceHorario(o.IdVeterinario, o.Fecha, o.HoraInicio, o.HoraFin, modificar ? o.IdOrden : 0)) { MessageBox.Show(T("El veterinario tiene otra cita.", "The veterinarian has another appointment.")); return; }
            OrdenServicioServicio.CalcularTotales(o);
            bool ok = modificar ? OrdenRepositorio.ActualizarOrden(o) : OrdenRepositorio.AgregarOrden(o);
            MessageBox.Show(ok ? T("Orden guardada.", "Order saved.") : T("No se pudo guardar.", "Could not save."));
            if (ok) { CargarOrdenes(); Limpiar(); }
        }
        private void Cancelar()
        {
            if (seleccionado is not int id) return;
            if (MessageBox.Show(T("¿Cancelar esta orden?", "Cancel this order?"), Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            bool ok = OrdenRepositorio.CancelarOrden(id);
            MessageBox.Show(ok ? T("Orden cancelada.", "Order cancelled.") : T("No se pudo cancelar.", "Could not cancel."));
            CargarOrdenes(); Limpiar();
        }
        private void Buscar()
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            var o = OrdenRepositorio.ObtenerOrdenPorClave(id);
            if (o == null) MessageBox.Show(T("Orden no encontrada.", "Order not found.")); else Mostrar(o);
        }
        private void Mostrar(OrdenServicio o)
        {
            seleccionado = o.IdOrden; txtId.Text = o.IdOrden.ToString(); txtId.ReadOnly = true;
            cmbMascota.SelectedValue = o.IdMascota; cmbVeterinario.SelectedValue = o.IdVeterinario;
            dtpFecha.Value = o.Fecha; dtpInicio.Value = DateTime.Today.Add(o.HoraInicio); dtpFin.Value = DateTime.Today.Add(o.HoraFin);
            txtDiagnostico.Text = o.Diagnostico; detalles = o.Detalles.ToList(); cmbTipo.SelectedItem = o.TipoServicio; cmbEstatus.SelectedItem = o.Estatus;
            btnGuardar.Enabled = false; btnModificar.Enabled = btnCancelar.Enabled = o.Estatus != "Finalizada" && o.Estatus != "Cancelada";
            ActualizarDetalles();
            lblTotales.Text = $"Subtotal: {o.Subtotal:N2} | {T("IVA", "Tax")}: {o.Impuesto:N2} | Total: {o.Total:N2} {ConfiguracionServicio.Cargar().Moneda}";
        }
        private void Limpiar()
        {
            seleccionado = null; txtId.Clear(); txtId.ReadOnly = false; txtDiagnostico.Clear(); detalles = new();
            cmbMascota.SelectedIndex = -1; cmbVeterinario.SelectedIndex = -1; cmbServicio.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today; dtpInicio.Value = DateTime.Today.AddHours(9); dtpFin.Value = DateTime.Today.AddHours(10);
            cmbTipo.SelectedIndex = 0; cmbEstatus.SelectedIndex = 0; numCantidad.Value = 1;
            btnGuardar.Enabled = true; btnModificar.Enabled = btnCancelar.Enabled = false; ActualizarDetalles();
        }
    }
}
