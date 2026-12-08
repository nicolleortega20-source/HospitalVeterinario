#nullable enable
using System.Drawing;
using System.Windows.Forms;
namespace HospitalVeterinario.Presentacion
{
    partial class FormCSV
    {
        private System.ComponentModel.IContainer? components = null;
        private Label lblTitulo = null!;
        private Label lblIdioma = null!;
        private ComboBox cmbIdioma = null!;
        private TextBox txtRuta = null!;
        private Button btnRevisar = null!;
        private Button btnImportar = null!;
        private Button btnExportar = null!;
        private Button btnLimpiar = null!;
        private Label lblResumen = null!;
        private DataGridView dgvDatos = null!;
        private Label lblErrores = null!;
        private TextBox txtErrores = null!;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblIdioma = new Label();
            cmbIdioma = new ComboBox();
            txtRuta = new TextBox();
            btnRevisar = new Button();
            btnImportar = new Button();
            btnExportar = new Button();
            btnLimpiar = new Button();
            lblResumen = new Label();
            dgvDatos = new DataGridView();
            lblErrores = new Label();
            txtErrores = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Size = new Size(850, 45);
            lblTitulo.Text = "Importación y exportación CSV";
            lblIdioma.Name = "lblIdioma";
            lblIdioma.Location = new Point(20, 75);
            lblIdioma.Size = new Size(80, 25);
            lblIdioma.Text = "Idioma";
            cmbIdioma.Name = "cmbIdioma";
            cmbIdioma.Location = new Point(105, 72);
            cmbIdioma.Size = new Size(150, 30);
            txtRuta.Name = "txtRuta";
            txtRuta.Location = new Point(20, 115);
            txtRuta.Size = new Size(850, 30);
            btnRevisar.Name = "btnRevisar";
            btnRevisar.Location = new Point(20, 160);
            btnRevisar.Size = new Size(205, 42);
            btnRevisar.Text = "Seleccionar y revisar";
            btnRevisar.BackColor = Color.FromArgb(188, 226, 206);
            btnRevisar.FlatStyle = FlatStyle.Flat;
            btnImportar.Name = "btnImportar";
            btnImportar.Location = new Point(235, 160);
            btnImportar.Size = new Size(205, 42);
            btnImportar.Text = "Importar válidos";
            btnImportar.BackColor = Color.FromArgb(188, 226, 206);
            btnImportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Name = "btnExportar";
            btnExportar.Location = new Point(450, 160);
            btnExportar.Size = new Size(205, 42);
            btnExportar.Text = "Exportar órdenes";
            btnExportar.BackColor = Color.FromArgb(188, 226, 206);
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Location = new Point(665, 160);
            btnLimpiar.Size = new Size(205, 42);
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.BackColor = Color.FromArgb(188, 226, 206);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            lblResumen.Name = "lblResumen";
            lblResumen.Location = new Point(20, 215);
            lblResumen.Size = new Size(850, 35);
            lblResumen.Text = "Sin archivo revisado";
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Location = new Point(20, 255);
            dgvDatos.Size = new Size(850, 225);
            lblErrores.Name = "lblErrores";
            lblErrores.Location = new Point(20, 490);
            lblErrores.Size = new Size(850, 25);
            lblErrores.Text = "Incidencias";
            txtErrores.Name = "txtErrores";
            txtErrores.Location = new Point(20, 520);
            txtErrores.Size = new Size(850, 110);
            lblTitulo.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitulo.BackColor = Color.FromArgb(188, 226, 206);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
            txtRuta.ReadOnly = true;
            txtErrores.Multiline = true;
            txtErrores.ReadOnly = true;
            txtErrores.ScrollBars = ScrollBars.Vertical;
            btnImportar.Enabled = false;
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;
            dgvDatos.AllowUserToDeleteRows = false;
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.BackgroundColor = Color.White;
            dgvDatos.RowHeadersVisible = false;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 650);
            BackColor = Color.FromArgb(255, 225, 230);
            Font = new Font("Segoe UI", 10F);
            Name = "FormCSV";
            Text = "Archivos CSV";
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(lblTitulo);
            Controls.Add(lblIdioma);
            Controls.Add(cmbIdioma);
            Controls.Add(txtRuta);
            Controls.Add(btnRevisar);
            Controls.Add(btnImportar);
            Controls.Add(btnExportar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblResumen);
            Controls.Add(dgvDatos);
            Controls.Add(lblErrores);
            Controls.Add(txtErrores);
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
