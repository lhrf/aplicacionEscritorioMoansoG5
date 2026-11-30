using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Caja
{
    public partial class FrmComprobantes : Form
    {
        private readonly CajaNegocio negocio = new();
        private Comprobante? actual;

        public FrmComprobantes()
        {
            InitializeComponent();
            Ui.Preparar(this);
            txtBuscar.MaxLength = 60;
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvComprobantes, Mostrar);
            btnAnular.Click += (s, e) => Ui.Intentar(Anular);
            btnReimprimir.Click += (s, e) => Ui.Intentar(Reimprimir);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(() =>
            {
                dtpDesde.Value = DateTime.Today.AddDays(-7);
                dtpHasta.Value = DateTime.Today;
                Cargar(0);
            });
        }

        private void Cargar(int id)
        {
            if (!Ui.RangoValido(dtpDesde, dtpHasta)) return;
            if (id == 0) id = Ui.Seleccionado<Comprobante>(dgvComprobantes)?.IdComprobante ?? 0;
            string texto = txtBuscar.Text.Trim();
            string? dni = Validacion.EsDni(texto) ? texto : null;
            var lista = negocio.Consultar(dtpDesde.Value.Date, dtpHasta.Value.Date, dni);
            if (dni == null) lista = lista.Where(c => Ui.Coincide(texto, c.Dni, c.NombrePaciente, c.Numero, c.NumeroAtencion)).ToList();
            Ui.Llenar(dgvComprobantes, lista, c => new object?[]
            {
                c.Numero, Ui.FechaHora(c.Fecha), c.NumeroAtencion, c.NombrePaciente, c.MedioPago, Ui.Soles(c.Total), c.Estado, c.EstadoAtencion
            });
            if (id > 0) Ui.Seleccionar<Comprobante>(dgvComprobantes, c => c.IdComprobante == id);
            Mostrar();
        }

        private void Mostrar()
        {
            var sel = Ui.Seleccionado<Comprobante>(dgvComprobantes);
            actual = sel == null ? null : negocio.ObtenerComprobante(sel.IdComprobante);
            txtComprobante.Text = actual == null ? "" : CajaNegocio.TextoComprobante(actual)
                + (actual.MotivoAnulacion != null ? Environment.NewLine + "Motivo de anulación: " + actual.MotivoAnulacion : "");
            btnReimprimir.Enabled = actual != null;
            btnAnular.Enabled = actual != null && actual.Estado == EstadoComprobante.Emitido &&
                                (actual.EstadoAtencion == EstadoAtencion.EnEsperaToma || actual.EstadoAtencion == EstadoAtencion.VisitaProgramada);
        }

        private void Anular()
        {
            if (actual == null)
            {
                Ui.Aviso("Seleccione el comprobante que desea anular.");
                return;
            }
            string? motivo = Ui.Pedir("Anular boleta " + actual.Numero, "Motivo de la anulación (luego devuelva S/ " + actual.Total.ToString("0.00") + " al paciente):");
            if (motivo == null) return;
            if (Ui.Correcto(negocio.Anular(actual, motivo))) Cargar(actual.IdComprobante);
        }

        private void Reimprimir()
        {
            if (actual == null)
            {
                Ui.Aviso("Seleccione un comprobante.");
                return;
            }
            Ui.Imprimir("Boleta " + actual.Numero, CajaNegocio.TextoComprobante(actual));
        }
    }
}
