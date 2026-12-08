using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Repositorios;
using HospitalVeterinario.Servicios;
namespace HospitalVeterinario.Presentacion
{
    /// <summary>Formulario de consulta del historial.</summary>
    public partial class FormAuditoria : Form
    {
        private List<Auditoria> historial = new();
        private bool ingles;
        public FormAuditoria()
        {
            InitializeComponent();
            Load += (_, _) => { ingles = ConfiguracionServicio.Cargar().Idioma == "en"; AplicarIdioma(); Cargar(); };
            btnActualizar.Click += (_, _) => Cargar();
            txtBuscar.TextChanged += (_, _) => Mostrar();
            cmbResultado.SelectedIndexChanged += (_, _) => Mostrar();
            btnIdioma.Click += (_, _) => { ingles = !ingles; AplicarIdioma(); Mostrar(); };
            dgvAuditoria.CellFormatting += Colorear;
        }
        private string T(string es, string en) => ingles ? en : es;
        /// <summary>Actualiza el historial desde la base de datos.</summary>
        private void Cargar()
        {
            try { historial = AuditoriaRepositorio.ObtenerAuditorias(); Mostrar(); }
            catch (Exception ex) { MessageBox.Show(T("No se pudo cargar el historial: ", "Could not load history: ") + ex.Message); }
        }
        private void AplicarIdioma()
        {
            Text = lblTitulo.Text = T("Historial de auditoría", "Audit history");
            lblBuscar.Text = T("Buscar:", "Search:");
            btnActualizar.Text = T("Actualizar", "Refresh");
            btnIdioma.Text = T("English", "Español");
            int indice = Math.Max(0, cmbResultado.SelectedIndex);
            cmbResultado.Items.Clear();
            cmbResultado.Items.AddRange(new object[] { T("Todos", "All"), T("Exitoso", "Success"), T("Fallido", "Failed") });
            cmbResultado.SelectedIndex = indice;
        }
        /// <summary>Muestra los registros y los indicadores del filtro actual.</summary>
        private void Mostrar()
        {
            string resultado = cmbResultado.SelectedIndex == 1 ? "Exitoso" : cmbResultado.SelectedIndex == 2 ? "Fallido" : "";
            var lista = AuditoriaServicio.Filtrar(historial, txtBuscar.Text.Trim(), resultado);
            dgvAuditoria.DataSource = lista;
            string[] nombres = { "IdAuditoria", "Fecha", "Modulo", "Accion", "Descripcion", "Resultado" };
            string[] titulos = { "ID", T("Fecha", "Date"), T("Módulo", "Module"), T("Acción", "Action"), T("Descripción", "Description"), T("Resultado", "Result") };
            for (int i = 0; i < nombres.Length; i++) if (dgvAuditoria.Columns[nombres[i]] is DataGridViewColumn c) c.HeaderText = titulos[i];
            lblTotal.Text = T("Total: ", "Total: ") + lista.Count;
            lblExitosos.Text = T("Exitosos: ", "Successful: ") + lista.Count(a => a.Resultado == "Exitoso");
            lblFallidos.Text = T("Fallidos: ", "Failed: ") + lista.Count(a => a.Resultado == "Fallido");
        }
        private void Colorear(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvAuditoria.Columns[e.ColumnIndex].Name != "Resultado") return;
            bool exito = Convert.ToString(e.Value) == "Exitoso";
            if (e.CellStyle is DataGridViewCellStyle estilo) estilo.BackColor = exito ? Color.Honeydew : Color.MistyRose;
            e.Value = exito ? T("Exitoso", "Success") : T("Fallido", "Failed");
            e.FormattingApplied = true;
        }
    }
}   