#nullable enable
using System.Drawing;
using System.Windows.Forms;
namespace HospitalVeterinario.Presentacion
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer? components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private Label lblTitulo = null!;
        private Label lblSubtitulo = null!;
        private Button btnMascotas = null!;
        private Button btnClientes = null!;
        private Button btnVeterinarios = null!;
        private Button btnServicios = null!;
        private Button btnOrdenes = null!;
        private Button btnCSV = null!;
        private Button btnAuditoria = null!;
        private Button btnConfiguracion = null!;
        private Button btnIdioma = null!;
        private Button btnSalir = null!;
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnMascotas = new Button();
            btnClientes = new Button();
            btnVeterinarios = new Button();
            btnServicios = new Button();
            btnOrdenes = new Button();
            btnCSV = new Button();
            btnAuditoria = new Button();
            btnConfiguracion = new Button();
            btnIdioma = new Button();
            btnSalir = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(760, 50);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Mascotitas Hospital Veterinario";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSubtitulo.Location = new Point(20, 65);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(760, 35);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Selecciona un módulo";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMascotas
            // 
            btnMascotas.BackColor = Color.FromArgb(188, 226, 206);
            btnMascotas.FlatStyle = FlatStyle.Flat;
            btnMascotas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnMascotas.Location = new Point(20, 115);
            btnMascotas.Name = "btnMascotas";
            btnMascotas.Size = new Size(175, 105);
            btnMascotas.TabIndex = 2;
            btnMascotas.Text = "🐾\nMascotas";
            btnMascotas.UseVisualStyleBackColor = false;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(222, 213, 239);
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnClientes.Location = new Point(215, 115);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(175, 105);
            btnClientes.TabIndex = 3;
            btnClientes.Text = "👤\nClientes";
            btnClientes.UseVisualStyleBackColor = false;
            // 
            // btnVeterinarios
            // 
            btnVeterinarios.BackColor = Color.FromArgb(203, 223, 241);
            btnVeterinarios.FlatStyle = FlatStyle.Flat;
            btnVeterinarios.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnVeterinarios.Location = new Point(410, 115);
            btnVeterinarios.Name = "btnVeterinarios";
            btnVeterinarios.Size = new Size(175, 105);
            btnVeterinarios.TabIndex = 4;
            btnVeterinarios.Text = "\U0001fa7a\nVeterinarios";
            btnVeterinarios.UseVisualStyleBackColor = false;
            // 
            // btnServicios
            // 
            btnServicios.BackColor = Color.FromArgb(255, 241, 207);
            btnServicios.FlatStyle = FlatStyle.Flat;
            btnServicios.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnServicios.Location = new Point(605, 115);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(175, 105);
            btnServicios.TabIndex = 5;
            btnServicios.Text = "💉\nServicios";
            btnServicios.UseVisualStyleBackColor = false;
            // 
            // btnOrdenes
            // 
            btnOrdenes.BackColor = Color.FromArgb(188, 226, 206);
            btnOrdenes.FlatStyle = FlatStyle.Flat;
            btnOrdenes.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnOrdenes.Location = new Point(20, 240);
            btnOrdenes.Name = "btnOrdenes";
            btnOrdenes.Size = new Size(175, 105);
            btnOrdenes.TabIndex = 6;
            btnOrdenes.Text = "📋\nÓrdenes";
            btnOrdenes.UseVisualStyleBackColor = false;
            // 
            // btnCSV
            // 
            btnCSV.BackColor = Color.FromArgb(222, 213, 239);
            btnCSV.FlatStyle = FlatStyle.Flat;
            btnCSV.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnCSV.Location = new Point(215, 240);
            btnCSV.Name = "btnCSV";
            btnCSV.Size = new Size(175, 105);
            btnCSV.TabIndex = 7;
            btnCSV.Text = "📁\nArchivos CSV";
            btnCSV.UseVisualStyleBackColor = false;
            // 
            // btnAuditoria
            // 
            btnAuditoria.BackColor = Color.FromArgb(203, 223, 241);
            btnAuditoria.FlatStyle = FlatStyle.Flat;
            btnAuditoria.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnAuditoria.Location = new Point(410, 240);
            btnAuditoria.Name = "btnAuditoria";
            btnAuditoria.Size = new Size(175, 105);
            btnAuditoria.TabIndex = 8;
            btnAuditoria.Text = "📊\nAuditoría";
            btnAuditoria.UseVisualStyleBackColor = false;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.BackColor = Color.FromArgb(255, 241, 207);
            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnConfiguracion.Location = new Point(605, 240);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(175, 105);
            btnConfiguracion.TabIndex = 9;
            btnConfiguracion.Text = "⚙\nConfiguración";
            btnConfiguracion.UseVisualStyleBackColor = false;
            // 
            // btnIdioma
            // 
            btnIdioma.BackColor = Color.FromArgb(203, 223, 241);
            btnIdioma.FlatStyle = FlatStyle.Flat;
            btnIdioma.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIdioma.Location = new Point(20, 385);
            btnIdioma.Name = "btnIdioma";
            btnIdioma.Size = new Size(130, 40);
            btnIdioma.TabIndex = 10;
            btnIdioma.Text = "English";
            btnIdioma.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(255, 196, 206);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSalir.Location = new Point(650, 385);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(130, 40);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 225, 230);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 444);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnMascotas);
            Controls.Add(btnClientes);
            Controls.Add(btnVeterinarios);
            Controls.Add(btnServicios);
            Controls.Add(btnOrdenes);
            Controls.Add(btnCSV);
            Controls.Add(btnAuditoria);
            Controls.Add(btnConfiguracion);
            Controls.Add(btnIdioma);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú principal";
            ResumeLayout(false);
        }
    }
}