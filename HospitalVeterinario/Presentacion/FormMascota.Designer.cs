#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace HospitalVeterinario.Presentacion
{
    partial class FormMascota
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pEncabezado = null!;
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Label lblId = null!;
        private Label lblNombre = null!;
        private Label lblEspecie = null!;
        private Label lblRaza = null!;
        private Label lblFecha = null!;
        private Label lblSexo = null!;
        private Label lblCliente = null!;
        private Label lblIdioma = null!;
        private Label lblRegistros = null!;
        private Label lblBuscar = null!;
        private TextBox txtId = null!;
        private TextBox txtNombre = null!;
        private TextBox txtRaza = null!;
        private TextBox txtBuscar = null!;
        private ComboBox cmbEspecie = null!;
        private ComboBox cmbSexo = null!;
        private ComboBox cmbCliente = null!;
        private ComboBox cmbIdioma = null!;
        private DateTimePicker dtpFecha = null!;
        private Button btnAgregar = null!;
        private Button btnModificar = null!;
        private Button btnEliminar = null!;
        private Button btnBuscar = null!;
        private Button btnLimpiar = null!;
        private DataGridView dgvMascotas = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblId = new Label();
            lblNombre = new Label();
            lblEspecie = new Label();
            lblRaza = new Label();
            lblFecha = new Label();
            lblSexo = new Label();
            lblCliente = new Label();
            lblIdioma = new Label();
            lblRegistros = new Label();
            lblBuscar = new Label();
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtRaza = new TextBox();
            txtBuscar = new TextBox();
            cmbEspecie = new ComboBox();
            cmbSexo = new ComboBox();
            cmbCliente = new ComboBox();
            cmbIdioma = new ComboBox();
            dtpFecha = new DateTimePicker();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            dgvMascotas = new DataGridView();
            pEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).BeginInit();
            SuspendLayout();

            // pEncabezado
            pEncabezado.Name = "pEncabezado";
            pEncabezado.Dock = DockStyle.Top;
            pEncabezado.Height = 100;
            pEncabezado.BackColor = Color.FromArgb(188, 226, 206);

            // lblTitulo
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Size = new Size(900, 60);
            lblTitulo.Text = "Mascotitas Hospital Veterinario";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.DarkGreen;

            // lblSubtitulo
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Location = new Point(0, 60);
            lblSubtitulo.Size = new Size(900, 40);
            lblSubtitulo.Text = "Gestión de mascotas";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblSubtitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSubtitulo.ForeColor = Color.DarkGreen;

            // lblId
            lblId.Name = "lblId";
            lblId.AutoSize = true;
            lblId.Location = new Point(25, 120);
            lblId.Text = "ID Mascota";
            lblId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblNombre
            lblNombre.Name = "lblNombre";
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(165, 120);
            lblNombre.Text = "Nombre";
            lblNombre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblEspecie
            lblEspecie.Name = "lblEspecie";
            lblEspecie.AutoSize = true;
            lblEspecie.Location = new Point(520, 120);
            lblEspecie.Text = "Especie";
            lblEspecie.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblRaza
            lblRaza.Name = "lblRaza";
            lblRaza.AutoSize = true;
            lblRaza.Location = new Point(25, 195);
            lblRaza.Text = "Raza";
            lblRaza.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblFecha
            lblFecha.Name = "lblFecha";
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(300, 195);
            lblFecha.Text = "Fecha de nacimiento";
            lblFecha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblSexo
            lblSexo.Name = "lblSexo";
            lblSexo.AutoSize = true;
            lblSexo.Location = new Point(595, 195);
            lblSexo.Text = "Sexo";
            lblSexo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblCliente
            lblCliente.Name = "lblCliente";
            lblCliente.AutoSize = true;
            lblCliente.Location = new Point(25, 270);
            lblCliente.Text = "Dueño";
            lblCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblIdioma
            lblIdioma.Name = "lblIdioma";
            lblIdioma.AutoSize = true;
            lblIdioma.Location = new Point(625, 270);
            lblIdioma.Text = "Idioma";
            lblIdioma.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblRegistros
            lblRegistros.Name = "lblRegistros";
            lblRegistros.AutoSize = true;
            lblRegistros.Location = new Point(25, 425);
            lblRegistros.Text = "Mascotas registradas";
            lblRegistros.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // lblBuscar
            lblBuscar.Name = "lblBuscar";
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(490, 425);
            lblBuscar.Text = "Buscar:";
            lblBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // txtId
            txtId.Name = "txtId";
            txtId.Location = new Point(25, 145);
            txtId.Size = new Size(120, 28);
            txtId.MaxLength = 9;

            // txtNombre
            txtNombre.Name = "txtNombre";
            txtNombre.Location = new Point(165, 145);
            txtNombre.Size = new Size(330, 28);
            txtNombre.MaxLength = 50;

            // txtRaza
            txtRaza.Name = "txtRaza";
            txtRaza.Location = new Point(25, 220);
            txtRaza.Size = new Size(250, 28);
            txtRaza.MaxLength = 50;

            // txtBuscar
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Location = new Point(570, 420);
            txtBuscar.Size = new Size(305, 28);
            txtBuscar.MaxLength = 80;

            // cmbEspecie
            cmbEspecie.Name = "cmbEspecie";
            cmbEspecie.Location = new Point(520, 145);
            cmbEspecie.Size = new Size(355, 28);
            cmbEspecie.DropDownStyle = ComboBoxStyle.DropDown;
            cmbEspecie.MaxLength = 30;

            // cmbSexo
            cmbSexo.Name = "cmbSexo";
            cmbSexo.Location = new Point(595, 220);
            cmbSexo.Size = new Size(280, 28);
            cmbSexo.DropDownStyle = ComboBoxStyle.DropDownList;

            // cmbCliente
            cmbCliente.Name = "cmbCliente";
            cmbCliente.Location = new Point(25, 295);
            cmbCliente.Size = new Size(570, 28);
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDownList;

            // cmbIdioma
            cmbIdioma.Name = "cmbIdioma";
            cmbIdioma.Location = new Point(625, 295);
            cmbIdioma.Size = new Size(250, 28);
            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;

            // dtpFecha
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Location = new Point(300, 220);
            dtpFecha.Size = new Size(270, 28);
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.ShowCheckBox = true;

            // btnAgregar
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Location = new Point(25, 350);
            btnAgregar.Size = new Size(155, 45);
            btnAgregar.Text = "＋ Agregar";
            btnAgregar.BackColor = Color.FromArgb(188, 226, 206);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.UseVisualStyleBackColor = false;

            // btnModificar
            btnModificar.Name = "btnModificar";
            btnModificar.Location = new Point(199, 350);
            btnModificar.Size = new Size(155, 45);
            btnModificar.Text = "✎ Modificar";
            btnModificar.BackColor = Color.FromArgb(203, 223, 241);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.UseVisualStyleBackColor = false;

            // btnEliminar
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Location = new Point(373, 350);
            btnEliminar.Size = new Size(155, 45);
            btnEliminar.Text = "✕ Eliminar";
            btnEliminar.BackColor = Color.FromArgb(243, 205, 210);
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.UseVisualStyleBackColor = false;

            // btnBuscar
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Location = new Point(547, 350);
            btnBuscar.Size = new Size(155, 45);
            btnBuscar.Text = "⌕ Buscar";
            btnBuscar.BackColor = Color.FromArgb(222, 213, 239);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.UseVisualStyleBackColor = false;

            // btnLimpiar
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Location = new Point(720, 350);
            btnLimpiar.Size = new Size(155, 45);
            btnLimpiar.Text = "↻ Limpiar";
            btnLimpiar.BackColor = Color.FromArgb(227, 233, 230);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.UseVisualStyleBackColor = false;

            // dgvMascotas
            dgvMascotas.Name = "dgvMascotas";
            dgvMascotas.Location = new Point(25, 465);
            dgvMascotas.Size = new Size(850, 230);
            dgvMascotas.BackgroundColor = Color.White;
            dgvMascotas.BorderStyle = BorderStyle.None;
            dgvMascotas.ReadOnly = true;
            dgvMascotas.AllowUserToAddRows = false;
            dgvMascotas.AllowUserToDeleteRows = false;
            dgvMascotas.MultiSelect = false;
            dgvMascotas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMascotas.RowHeadersVisible = false;
            dgvMascotas.EnableHeadersVisualStyles = false;
            dgvMascotas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(188, 226, 206);
            dgvMascotas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 250, 245);

            // FormMascota
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 720);
            BackColor = Color.FromArgb(255, 225, 230);
            Font = new Font("Segoe UI", 10F);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMascota";
            Text = "Hospital Veterinario - Mascotas";
            pEncabezado.Controls.Add(lblTitulo);
            pEncabezado.Controls.Add(lblSubtitulo);
            Controls.Add(pEncabezado);
            Controls.Add(lblId);
            Controls.Add(lblNombre);
            Controls.Add(lblEspecie);
            Controls.Add(lblRaza);
            Controls.Add(lblFecha);
            Controls.Add(lblSexo);
            Controls.Add(lblCliente);
            Controls.Add(lblIdioma);
            Controls.Add(lblRegistros);
            Controls.Add(lblBuscar);
            Controls.Add(txtId);
            Controls.Add(txtNombre);
            Controls.Add(txtRaza);
            Controls.Add(txtBuscar);
            Controls.Add(cmbEspecie);
            Controls.Add(cmbSexo);
            Controls.Add(cmbCliente);
            Controls.Add(cmbIdioma);
            Controls.Add(dtpFecha);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(dgvMascotas);
            pEncabezado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMascotas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
