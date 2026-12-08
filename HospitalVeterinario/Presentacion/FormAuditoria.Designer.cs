#nullable enable
using System.Drawing;
using System.Windows.Forms;
namespace HospitalVeterinario.Presentacion
{
    partial class FormAuditoria
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private Label lblTitulo = null!;
        private Label lblBuscar = null!;
        private TextBox txtBuscar = null!;
        private ComboBox cmbResultado = null!;
        private Button btnActualizar = null!;
        private Button btnIdioma = null!;
        private Label lblTotal = null!;
        private Label lblExitosos = null!;
        private Label lblFallidos = null!;
        private DataGridView dgvAuditoria = null!;
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            cmbResultado = new ComboBox();
            btnActualizar = new Button();
            btnIdioma = new Button();
            lblTotal = new Label();
            lblExitosos = new Label();
            lblFallidos = new Label();
            dgvAuditoria = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).BeginInit();
            SuspendLayout();
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Size = new Size(650, 40);
            lblTitulo.Text = "Historial de auditoría";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Location = new Point(20, 70);
            lblBuscar.Size = new Size(75, 25);
            lblBuscar.Text = "Buscar:";
            lblBuscar.TextAlign = ContentAlignment.MiddleLeft;
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Location = new Point(100, 70);
            txtBuscar.Size = new Size(250, 28);
            cmbResultado.Name = "cmbResultado";
            cmbResultado.Location = new Point(365, 70);
            cmbResultado.Size = new Size(140, 28);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Location = new Point(520, 65);
            btnActualizar.Size = new Size(120, 35);
            btnActualizar.Text = "Actualizar";
            btnActualizar.BackColor = Color.FromArgb(188, 226, 206);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.UseVisualStyleBackColor = false;
            btnIdioma.Name = "btnIdioma";
            btnIdioma.Location = new Point(655, 65);
            btnIdioma.Size = new Size(120, 35);
            btnIdioma.Text = "English";
            btnIdioma.BackColor = Color.FromArgb(203, 223, 241);
            btnIdioma.FlatStyle = FlatStyle.Flat;
            btnIdioma.UseVisualStyleBackColor = false;
            lblTotal.Name = "lblTotal";
            lblTotal.Location = new Point(20, 120);
            lblTotal.Size = new Size(240, 40);
            lblTotal.Text = "Total: 0";
            lblTotal.BackColor = Color.FromArgb(222, 213, 239);
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            lblExitosos.Name = "lblExitosos";
            lblExitosos.Location = new Point(280, 120);
            lblExitosos.Size = new Size(240, 40);
            lblExitosos.Text = "Exitosos: 0";
            lblExitosos.BackColor = Color.FromArgb(188, 226, 206);
            lblExitosos.TextAlign = ContentAlignment.MiddleLeft;
            lblFallidos.Name = "lblFallidos";
            lblFallidos.Location = new Point(540, 120);
            lblFallidos.Size = new Size(240, 40);
            lblFallidos.Text = "Fallidos: 0";
            lblFallidos.BackColor = Color.FromArgb(255, 210, 218);
            lblFallidos.TextAlign = ContentAlignment.MiddleLeft;
            dgvAuditoria.Name = "dgvAuditoria";
            dgvAuditoria.Location = new Point(20, 180);
            dgvAuditoria.Size = new Size(760, 380);
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            cmbResultado.DropDownStyle = ComboBoxStyle.DropDownList;
            dgvAuditoria.ReadOnly = true;
            dgvAuditoria.AllowUserToAddRows = false;
            dgvAuditoria.AllowUserToDeleteRows = false;
            dgvAuditoria.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuditoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuditoria.BackgroundColor = Color.White;
            dgvAuditoria.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 580);
            MinimumSize = new Size(816, 450);
            BackColor = Color.FromArgb(255, 225, 230);
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FormAuditoria";
            Text = "Auditoría";
            Controls.Add(lblTitulo);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(cmbResultado);
            Controls.Add(btnActualizar);
            Controls.Add(btnIdioma);
            Controls.Add(lblTotal);
            Controls.Add(lblExitosos);
            Controls.Add(lblFallidos);
            Controls.Add(dgvAuditoria);
            ((System.ComponentModel.ISupportInitialize)dgvAuditoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
