using System.Drawing;
using System.Windows.Forms;


namespace HospitalVeterinario.Presentacion
{
    partial class FormCliente
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;

        private Label lblId;
        private Label lblNombre;
        private Label lblTelefono;
        private Label lblEmail;
        private Label lblDireccion;
        private Label lblRegistros;

        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtEmail;
        private TextBox txtDireccion;

        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Button btnLimpiar;

        private DataGridView dgvClientes;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblIdioma;
        private ComboBox cmbIdioma;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCliente));
            pEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblId = new Label();
            lblNombre = new Label();
            lblTelefono = new Label();
            lblEmail = new Label();
            lblDireccion = new Label();
            lblRegistros = new Label();
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtTelefono = new TextBox();
            txtEmail = new TextBox();
            txtDireccion = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            dgvClientes = new DataGridView();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblIdioma = new Label();
            cmbIdioma = new ComboBox();
            pEncabezado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            // 
            // pEncabezado
            // 
            pEncabezado.BackColor = Color.FromArgb(200, 231, 219);
            pEncabezado.Controls.Add(lblTitulo);
            pEncabezado.Controls.Add(lblSubtitulo);
            pEncabezado.Dock = DockStyle.Top;
            pEncabezado.Location = new Point(0, 0);
            pEncabezado.Name = "pEncabezado";
            pEncabezado.Size = new Size(900, 110);
            pEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.FromArgb(255, 192, 128);
            lblTitulo.Font = new Font("Segoe UI Black", 23.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(48, 92, 80);
            lblTitulo.Location = new Point(222, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(505, 42);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Mascotitas Hospital Veterinario";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.FromArgb(255, 192, 128);
            lblSubtitulo.Font = new Font("Segoe UI", 13F);
            lblSubtitulo.Location = new Point(389, 85);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(160, 25);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Gestión de clientes";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.BackColor = Color.FromArgb(255, 192, 128);
            lblId.Location = new Point(25, 130);
            lblId.Name = "lblId";
            lblId.Size = new Size(69, 19);
            lblId.TabIndex = 1;
            lblId.Text = "ID Cliente";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.FromArgb(255, 192, 128);
            lblNombre.Location = new Point(180, 130);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(59, 19);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.FromArgb(255, 192, 128);
            lblTelefono.Location = new Point(605, 130);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(60, 19);
            lblTelefono.TabIndex = 3;
            lblTelefono.Text = "Teléfono";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(25, 205);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(121, 19);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Correo electrónico";
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(450, 205);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(65, 19);
            lblDireccion.TabIndex = 5;
            lblDireccion.Text = "Dirección";
            // 
            // lblRegistros
            // 
            lblRegistros.AutoSize = true;
            lblRegistros.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRegistros.Location = new Point(25, 355);
            lblRegistros.Name = "lblRegistros";
            lblRegistros.Size = new Size(160, 21);
            lblRegistros.TabIndex = 16;
            lblRegistros.Text = "Clientes registrados";
            // 
            // txtId
            // 
            txtId.Location = new Point(25, 155);
            txtId.MaxLength = 9;
            txtId.Name = "txtId";
            txtId.Size = new Size(130, 25);
            txtId.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(180, 155);
            txtNombre.MaxLength = 80;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(400, 25);
            txtNombre.TabIndex = 7;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(605, 155);
            txtTelefono.MaxLength = 15;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(270, 25);
            txtTelefono.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(25, 230);
            txtEmail.MaxLength = 80;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(400, 25);
            txtEmail.TabIndex = 9;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(450, 230);
            txtDireccion.MaxLength = 100;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(425, 25);
            txtDireccion.TabIndex = 10;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.FromArgb(188, 226, 206);
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Location = new Point(25, 290);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(155, 45);
            btnAgregar.TabIndex = 11;
            btnAgregar.Text = "＋ Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(203, 223, 241);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderSize = 0;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Location = new Point(199, 290);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(155, 45);
            btnModificar.TabIndex = 12;
            btnModificar.Text = "✎ Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(243, 205, 210);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Location = new Point(373, 290);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(155, 45);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "✕ Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(222, 213, 239);
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Location = new Point(547, 290);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(155, 45);
            btnBuscar.TabIndex = 14;
            btnBuscar.Text = "⌕ Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(227, 233, 230);
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Location = new Point(720, 290);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(155, 45);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "↻ Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 248, 244);
            dgvClientes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(200, 231, 219);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(48, 92, 80);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvClientes.ColumnHeadersHeight = 35;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(200, 231, 219);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvClientes.DefaultCellStyle = dataGridViewCellStyle3;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.Location = new Point(25, 390);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dgvClientes.RowTemplate.Height = 30;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(850, 210);
            dgvClientes.TabIndex = 17;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(240, 355);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(95, 19);
            lblBuscar.TabIndex = 18;
            lblBuscar.Text = "Buscar cliente:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(350, 352);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(230, 25);
            txtBuscar.TabIndex = 18;
            // 
            // lblIdioma
            // 
            lblIdioma.AutoSize = true;
            lblIdioma.Location = new Point(610, 355);
            lblIdioma.Name = "lblIdioma";
            lblIdioma.Size = new Size(54, 19);
            lblIdioma.TabIndex = 19;
            lblIdioma.Text = "Idioma:";
            // 
            // cmbIdioma
            // 
            cmbIdioma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIdioma.Items.AddRange(new object[] { "Español", "English" });
            cmbIdioma.Location = new Point(690, 352);
            cmbIdioma.Name = "cmbIdioma";
            cmbIdioma.Size = new Size(185, 25);
            cmbIdioma.TabIndex = 19;
            // 
            // FormCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(900, 625);
            Controls.Add(pEncabezado);
            Controls.Add(lblId);
            Controls.Add(lblNombre);
            Controls.Add(lblTelefono);
            Controls.Add(lblEmail);
            Controls.Add(lblDireccion);
            Controls.Add(txtId);
            Controls.Add(txtNombre);
            Controls.Add(txtTelefono);
            Controls.Add(txtEmail);
            Controls.Add(txtDireccion);
            Controls.Add(btnAgregar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnLimpiar);
            Controls.Add(lblRegistros);
            Controls.Add(dgvClientes);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblIdioma);
            Controls.Add(cmbIdioma);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hospital Veterinario - Clientes";
            pEncabezado.ResumeLayout(false);
            pEncabezado.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}