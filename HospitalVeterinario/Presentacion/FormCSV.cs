using System;
using System.Windows.Forms;
using HospitalVeterinario.Modelos;
using HospitalVeterinario.Servicios;

namespace HospitalVeterinario.Presentacion
{
    /// <summary>Permite revisar, importar y exportar archivos CSV.</summary>
    public partial class FormCSV : Form
    {
        private ResultadoImportacion? resultado;
        private bool ingles;
        /// <summary>Inicializa el formulario.</summary>
        public FormCSV()
        {
            InitializeComponent();
            Load += (s, e) => { cmbIdioma.Items.AddRange(new object[] { "Español", "English" }); cmbIdioma.SelectedIndex = ConfiguracionServicio.Cargar().Idioma == "en" ? 1 : 0; };
            cmbIdioma.SelectedIndexChanged += (s, e) => { ingles = cmbIdioma.SelectedIndex == 1; AplicarIdioma(); };
            btnRevisar.Click += (s, e) => Revisar();
            btnImportar.Click += (s, e) => Importar();
            btnExportar.Click += (s, e) => Exportar();
            btnLimpiar.Click += (s, e) => Limpiar();
        }
        private string T(string es, string en) => ingles ? en : es;
        private void AplicarIdioma()
        {
            Text = T("Archivos CSV", "CSV files");
            lblTitulo.Text = T("Importación y exportación CSV", "CSV import and export");
            lblIdioma.Text = T("Idioma", "Language");
            btnRevisar.Text = T("Seleccionar y revisar", "Select and preview");
            btnImportar.Text = T("Importar válidos", "Import valid rows");
            btnExportar.Text = T("Exportar órdenes", "Export orders");
            btnLimpiar.Text = T("Limpiar", "Clear");
            lblErrores.Text = T("Incidencias", "Issues");
            Mostrar();
        }
        private void Mostrar()
        {
            dgvDatos.DataSource = null;
            if (resultado != null) dgvDatos.DataSource = resultado.ServiciosValidos.ToArray();
            string[] nombres = { "IdServicio", "Nombre", "Descripcion", "Precio" };
            string[] titulos = { "ID", T("Nombre", "Name"), T("Descripción", "Description"), T("Precio", "Price") };
            for (int i = 0; i < nombres.Length; i++)
                if (dgvDatos.Columns[nombres[i]] is DataGridViewColumn columna) columna.HeaderText = titulos[i];
            txtErrores.Text = resultado == null ? "" : string.Join(Environment.NewLine, resultado.Errores);
            lblResumen.Text = resultado == null ? T("Sin archivo revisado", "No file reviewed") :
                $"{T("Total", "Total")}: {resultado.TotalRegistros} | {T("Válidos pendientes", "Valid pending")}: {resultado.ServiciosValidos.Count} | {T("Importados", "Imported")}: {resultado.Importados} | {T("Duplicados", "Duplicates")}: {resultado.Duplicados} | {T("Inválidos", "Invalid")}: {resultado.Invalidos}";
            btnImportar.Enabled = resultado != null && resultado.ServiciosValidos.Count > 0;
        }
        private void Limpiar() { resultado = null; txtRuta.Clear(); Mostrar(); }
        private void Revisar()
        {
            using var dialogo = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" };
            if (dialogo.ShowDialog() != DialogResult.OK) return;
            Limpiar();
            try { resultado = CsvServicio.RevisarArchivo(dialogo.FileName); txtRuta.Text = dialogo.FileName; Mostrar(); }
            catch (Exception ex) { AuditoriaServicio.RegistrarSeguro("CSV", "Revisar", ex.Message, false); MessageBox.Show(T("Error al revisar: ", "Preview error: ") + ex.Message); }
        }
        private void Importar()
        {
            if (resultado == null || resultado.ServiciosValidos.Count == 0) return;
            if (MessageBox.Show(T("¿Guardar los registros válidos?", "Save valid rows?"), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { CsvServicio.ImportarServicios(resultado); AuditoriaServicio.RegistrarSeguro("CSV", "Importar", $"Importados: {resultado.Importados}; duplicados: {resultado.Duplicados}; inválidos: {resultado.Invalidos}", resultado.Importados > 0); if (resultado.Duplicados + resultado.Invalidos > 0) AuditoriaServicio.RegistrarSeguro("CSV", "Registros rechazados", $"Duplicados: {resultado.Duplicados}; inválidos: {resultado.Invalidos}", false); Mostrar(); MessageBox.Show(T("Importación terminada. Revisa el resumen.", "Import finished. Check the summary.")); }
            catch (Exception ex) { AuditoriaServicio.RegistrarSeguro("CSV", "Importar", ex.Message, false); Mostrar(); MessageBox.Show(ex.Message); }
        }
        private void Exportar()
        {
            using var dialogo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "OrdenesFinalizadas.csv", DefaultExt = "csv" };
            if (dialogo.ShowDialog() != DialogResult.OK) return;
            try { int total = CsvServicio.ExportarOrdenes(dialogo.FileName); AuditoriaServicio.RegistrarSeguro("CSV", "Exportar", $"Órdenes exportadas: {total}", true); MessageBox.Show(T("Órdenes exportadas: ", "Exported orders: ") + total); }
            catch (Exception ex) { AuditoriaServicio.RegistrarSeguro("CSV", "Exportar", ex.Message, false); MessageBox.Show(T("Error al exportar: ", "Export error: ") + ex.Message); }
        }
    }
}