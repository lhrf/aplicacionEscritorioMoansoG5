using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Caja
{
    public partial class FrmRecaudacion : Form
    {
        private readonly CajaNegocio negocio = new();
        private List<Comprobante> lista = new();

        public FrmRecaudacion()
        {
            InitializeComponent();
            Ui.Preparar(this);
            dtpFecha.MaxDate = DateTime.Today;
            btnConsultar.Click += (s, e) => Ui.Intentar(Consultar);
            dtpFecha.ValueChanged += (s, e) => { if (Visible) Ui.Intentar(Consultar); };
            btnImprimir.Click += (s, e) => Ui.Intentar(Imprimir);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Consultar);
        }

        private void Consultar()
        {
            lista = negocio.Recaudacion(dtpFecha.Value.Date);
            Ui.Llenar(dgvComprobantes, lista, c => new object?[]
            {
                c.Numero, c.Fecha.ToString("HH:mm"), c.NombrePaciente, c.MedioPago, Ui.Soles(c.Total), c.Estado
            });
            var emitidos = lista.Where(c => c.Estado == EstadoComprobante.Emitido).ToList();
            var resumen = emitidos.GroupBy(c => c.MedioPago)
                .Select(g => new { Medio = g.Key, Cantidad = g.Count(), Importe = g.Sum(c => c.Total) }).ToList();
            Ui.Llenar(dgvResumen, resumen, r => new object?[] { r.Medio, r.Cantidad, Ui.Soles(r.Importe) });
            lblCantidad.Text = emitidos.Count.ToString();
            lblAnulados.Text = (lista.Count - emitidos.Count).ToString();
            lblTotal.Text = Ui.Soles(emitidos.Sum(c => c.Total));
            btnImprimir.Enabled = lista.Count > 0;
        }

        private void Imprimir()
        {
            if (lista.Count == 0)
            {
                Ui.Aviso("No hay comprobantes en la fecha elegida.");
                return;
            }
            Ui.Imprimir("Recaudación " + dtpFecha.Value.ToString("dd/MM/yyyy"), CajaNegocio.TextoRecaudacion(dtpFecha.Value.Date, lista));
        }
    }
}
