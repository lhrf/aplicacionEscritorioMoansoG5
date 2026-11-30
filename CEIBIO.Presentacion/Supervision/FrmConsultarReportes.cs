using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Supervision
{
    public partial class FrmConsultarReportes : Form
    {
        private readonly ReporteNegocio negocio = new();

        public FrmConsultarReportes()
        {
            InitializeComponent();
            Ui.Preparar(this);
            txtBuscar.MaxLength = 60;
            btnBuscar.Click += (s, e) => Ui.Intentar(Cargar);
            Ui.AlPresionarEnter(txtBuscar, Cargar);
            Ui.AlSeleccionar(dgvReportes, Mostrar);
            Ui.AlCambiar(cboEstado, Cargar);
            btnImprimir.Click += (s, e) => Ui.Intentar(Imprimir);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(() =>
            {
                Ui.Opciones(cboEstado, new[] { "Todos" }.Concat(EstadoReporte.Todos), 0);
                dtpDesde.Value = DateTime.Today.AddDays(-30);
                dtpHasta.Value = DateTime.Today;
                Cargar();
            });
        }

        private void Cargar()
        {
            if (!Ui.RangoValido(dtpDesde, dtpHasta)) return;
            int id = Ui.Seleccionado<Reporte>(dgvReportes)?.IdReporte ?? 0;
            string texto = txtBuscar.Text.Trim();
            string? dni = Validacion.EsDni(texto) ? texto : null;
            string? estado = cboEstado.SelectedIndex <= 0 ? null : cboEstado.SelectedItem?.ToString();
            var lista = negocio.Consultar(dtpDesde.Value.Date, dtpHasta.Value.Date, dni, estado);
            if (dni == null) lista = lista.Where(r => Ui.Coincide(texto, r.Dni, r.NombrePaciente, r.NumeroAtencion, r.NumeroComprobante)).ToList();
            Ui.Llenar(dgvReportes, lista, r => new object?[]
            {
                r.NumeroAtencion, r.NumeroComprobante, r.NombrePaciente, r.Dni, Ui.FechaHora(r.FechaGeneracion), r.Estado,
                Ui.FechaHora(r.FechaEntrega), r.NombreRecibe == null ? "" : r.NombreRecibe + " (" + r.Relacion + ")"
            });
            if (id > 0) Ui.Seleccionar<Reporte>(dgvReportes, r => r.IdReporte == id);
            grpReportes.Text = "Reportes (" + lista.Count + ")";
            Mostrar();
        }

        private void Mostrar()
        {
            var r = Ui.Seleccionado<Reporte>(dgvReportes);
            txtReporte.Text = r?.Contenido.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) ?? "";
            btnImprimir.Enabled = r != null;
        }

        private void Imprimir()
        {
            var r = Ui.Seleccionado<Reporte>(dgvReportes);
            if (r == null)
            {
                Ui.Aviso("Seleccione un reporte.");
                return;
            }
            Ui.Imprimir("Reporte " + r.NumeroAtencion, r.Contenido);
        }
    }
}
