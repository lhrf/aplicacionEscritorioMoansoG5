using CEIBIO.Entidades;
using CEIBIO.Negocio;
using CEIBIO.Presentacion.TomaMuestras;

namespace CEIBIO.Presentacion.Laboratorio
{
    public partial class FrmRecibirMuestra : Form
    {
        private readonly MuestraNegocio negocio = new();
        private Muestra? muestra;

        public FrmRecibirMuestra()
        {
            InitializeComponent();
            Ui.Preparar(this);
            txtBuscar.MaxLength = 12;
            Ui.Mayusculas(txtBuscar);
            cboConservacion.Items.AddRange(Catalogo.Conservacion);
            btnBuscar.Click += (s, e) => Ui.Intentar(Buscar);
            Ui.AlPresionarEnter(txtBuscar, Buscar);
            Ui.AlSeleccionar(dgvPorRecibir, () => Mostrar(Ui.Seleccionado<Muestra>(dgvPorRecibir)));
            cboConservacion.SelectedIndexChanged += (s, e) => ActualizarBotones();
            btnRecibir.Click += (s, e) => Ui.Intentar(Recibir);
            btnRechazar.Click += (s, e) => Ui.Intentar(Rechazar);
            btnActualizar.Click += (s, e) => Ui.Intentar(Cargar);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Cargar);
        }

        private void Cargar()
        {
            int id = Ui.Seleccionado<Muestra>(dgvPorRecibir)?.IdMuestra ?? 0;
            var lista = negocio.ListarPorRecibir();
            Ui.Llenar(dgvPorRecibir, lista, m => new object?[]
            {
                m.Codigo, m.NumeroAtencion, m.NombrePaciente, m.Modalidad, Ui.FechaHora(m.HoraExtraccion), m.Examenes
            });
            if (id > 0) Ui.Seleccionar<Muestra>(dgvPorRecibir, m => m.IdMuestra == id);
            grpPorRecibir.Text = "Muestras enviadas al laboratorio (" + lista.Count + ")";
            Mostrar(Ui.Seleccionado<Muestra>(dgvPorRecibir));
            txtBuscar.Focus();
        }

        private void Buscar()
        {
            var m = negocio.BuscarPorCodigo(txtBuscar.Text);
            if (m == null)
            {
                Ui.Aviso("No existe una muestra con el código " + txtBuscar.Text.Trim() + ".");
                txtBuscar.SelectAll();
                return;
            }
            Ui.Seleccionar<Muestra>(dgvPorRecibir, x => x.IdMuestra == m.IdMuestra);
            Mostrar(m);
            if (m.Estado != EstadoMuestra.Tomada) Ui.Info("La muestra " + m.Codigo + " está en estado: " + m.Estado + ".");
        }

        private void Mostrar(Muestra? m)
        {
            muestra = m;
            var tubos = m == null ? new List<TuboRequerido>() : negocio.ListarTubos(m.IdAtencion);
            Ui.Llenar(dgvTubos, tubos, t => new object?[] { t.Tubo, t.ColorTapa, t.MinutosCentrifugacion > 0 ? t.MinutosCentrifugacion.ToString() : "No" });
            txtMuestra.Text = m == null ? "" : m.Codigo + " - " + m.NombrePaciente;
            nudMinutos.Value = tubos.Count == 0 ? 0 : Math.Min(nudMinutos.Maximum, tubos.Max(t => t.MinutosCentrifugacion));
            cboConservacion.SelectedIndex = m != null && m.Estado == EstadoMuestra.Tomada ? 0 : -1;
            grpRecepcion.Enabled = m != null && m.Estado == EstadoMuestra.Tomada;
            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            bool tomada = muestra != null && muestra.Estado == EstadoMuestra.Tomada;
            btnRecibir.Enabled = tomada && cboConservacion.SelectedItem?.ToString() == "Adecuado";
            btnRechazar.Enabled = muestra != null && (tomada || muestra.Estado == EstadoMuestra.Recibida);
        }

        private void Recibir()
        {
            if (Ui.Mostrar(negocio.Recibir(muestra, cboConservacion.SelectedItem?.ToString() ?? "", (int)nudMinutos.Value)))
            {
                txtBuscar.Clear();
                Cargar();
            }
        }

        private void Rechazar()
        {
            if (muestra == null)
            {
                Ui.Aviso("Busque la muestra por su código.");
                return;
            }
            using var f = new FrmRechazoMuestra(muestra.Codigo + " - " + muestra.NombrePaciente, Catalogo.MotivosRechazoLaboratorio, "Rechazo en el laboratorio",
                muestra.Modalidad == Modalidad.ADomicilio
                    ? "Se borran sus resultados y la visita queda por reprogramar"
                    : "Se borran sus resultados y el paciente vuelve a la cola");
            if (f.ShowDialog(this) != DialogResult.OK) return;
            if (Ui.Correcto(negocio.RechazarEnLaboratorio(muestra, f.Motivo, f.Observacion)))
            {
                txtBuscar.Clear();
                Cargar();
            }
        }
    }
}
