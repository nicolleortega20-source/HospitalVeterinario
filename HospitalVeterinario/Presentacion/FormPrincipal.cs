using System;
using System.Windows.Forms;
using HospitalVeterinario.Servicios;
namespace HospitalVeterinario.Presentacion
{
    /// <summary>Menú de acceso a los módulos del hospital.</summary>
    public partial class FormPrincipal : Form
    {
        private bool ingles;
        /// <summary>Inicializa el menú y sus eventos.</summary>
        public FormPrincipal()
        {
            InitializeComponent();
            Load += (_, _) => CargarConfiguracion();
            btnMascotas.Click += (_, _) => Abrir(() => new FormMascota());
            btnClientes.Click += (_, _) => Abrir(() => new FormCliente());
            btnVeterinarios.Click += (_, _) => Abrir(() => new FormVeterinario());
            btnServicios.Click += (_, _) => Abrir(() => new FormServicio());
            btnOrdenes.Click += (_, _) => Abrir(() => new FormOrden());
            btnCSV.Click += (_, _) => Abrir(() => new FormCSV());
            btnAuditoria.Click += (_, _) => Abrir(() => new FormAuditoria());
            btnConfiguracion.Click += (_, _) => MostrarConfiguracion();
            btnIdioma.Click += (_, _) => CambiarIdioma();
            btnSalir.Click += (_, _) => Close();
        }
        private string T(string es, string en) => ingles ? en : es;
        /// <summary>Lee la configuración del negocio.</summary>
        private void CargarConfiguracion()
        {
            try
            {
                var config = ConfiguracionServicio.Cargar();
                ingles = config.Idioma == "en";
                lblTitulo.Text = config.NombreNegocio;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            AplicarIdioma();
        }
        /// <summary>Actualiza los textos del menú.</summary>
        private void AplicarIdioma()
        {
            Text = T("Menú principal", "Main menu");
            lblSubtitulo.Text = T("Selecciona un módulo", "Select a module");
            btnMascotas.Text = "🐾\n" + T("Mascotas", "Pets");
            btnClientes.Text = "👤\n" + T("Clientes", "Clients");
            btnVeterinarios.Text = "🩺\n" + T("Veterinarios", "Veterinarians");
            btnServicios.Text = "💉\n" + T("Servicios", "Services");
            btnOrdenes.Text = "📋\n" + T("Órdenes", "Orders");
            btnCSV.Text = "📁\n" + T("Archivos CSV", "CSV files");
            btnAuditoria.Text = "📊\n" + T("Auditoría", "Audit");
            btnConfiguracion.Text = "⚙\n" + T("Configuración", "Settings");
            btnIdioma.Text = T("English", "Español");
            btnSalir.Text = T("Salir", "Exit");
        }
        /// <summary>Abre un módulo y libera sus recursos al cerrarlo.</summary>
        private void Abrir(Func<Form> crear)
        {
            try
            {
                using Form formulario = crear();
                formulario.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        /// <summary>Guarda el idioma seleccionado en el JSON.</summary>
        private void CambiarIdioma()
        {
            try
            {
                var config = ConfiguracionServicio.Cargar();
                config.Idioma = ingles ? "es" : "en";
                ConfiguracionServicio.Guardar(config);
                CargarConfiguracion();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        /// <summary>Consulta los datos generales de configuración.</summary>
        private void MostrarConfiguracion()
        {
            try
            {
                var c = ConfiguracionServicio.Cargar();
                MessageBox.Show($"{c.NombreNegocio}\n{T("Horario", "Hours")}: {c.HorarioApertura} - {c.HorarioCierre}\n{T("Impuesto", "Tax")}: {c.Impuesto:P0}\n{T("Moneda", "Currency")}: {c.Moneda}", T("Configuración", "Settings"));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
