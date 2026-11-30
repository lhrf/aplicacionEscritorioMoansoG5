using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.TomaMuestras
{
    public partial class FrmTomaMuestraSede : Form
    {
        private readonly MuestraNegocio negocio = new();
        private List<Atencion> cola = new();
        private Muestra? muestra;
        private List<TuboRequerido> tubos = new();

        public FrmTomaMuestraSede()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.AlEscribir(txtBuscar, Filtrar);
            Ui.AlSeleccionar(dgvCola, MostrarSeleccion);
            btnIniciar.Click += (s, e) => Ui.Intentar(Iniciar);
            btnEtiquetas.Click += (s, e) => Ui.Intentar(Etiquetas);
            btnRechazar.Click += (s, e) => Ui.Intentar(Rechazar);
            btnConfirmar.Click += (s, e) => Ui.Intentar(Confirmar);
            btnActualizar.Click += (s, e) => Ui.Intentar(Cargar);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Cargar);
        }

        private void Cargar()
        {
            cola = negocio.ColaSede();
            Filtrar();
        }
        private void Filtrar()
        {
            int id = Ui.Seleccionado<Atencion>(dgvCola)?.IdAtencion ?? 0;
            var lista = cola.Where(a => Ui.Coincide(txtBuscar.Text, a.Dni, a.NombrePaciente, a.TurnoTexto, a.NumeroAtencion)).ToList();
            Ui.Llenar(dgvCola, lista, a => new object?[]
            {
                a.TurnoTexto + (a.FechaTurno.HasValue && a.FechaTurno.Value.Date != DateTime.Today ? " (" + a.FechaTurno.Value.ToString("dd/MM") + ")" : ""),
                a.NumeroAtencion, a.NombrePaciente, a.Dni, a.Examenes, a.HorasAyuno.HasValue ? a.HorasAyuno + " h" : ""
            });
            if (id > 0) Ui.Seleccionar<Atencion>(dgvCola, a => a.IdAtencion == id);
            grpCola.Text = "Pacientes en espera (" + (lista.Count == cola.Count ? lista.Count.ToString() : lista.Count + " de " + cola.Count) + ")";
            MostrarSeleccion();
        }

        private void MostrarSeleccion()
        {
            var sel = Ui.Seleccionado<Atencion>(dgvCola);
            if (sel == null)
            {
                muestra = null;
                tubos = new();
                txtPaciente.Clear();
            }
            else
            {
                muestra = negocio.ObtenerActual(sel.IdAtencion);
                tubos = negocio.ListarTubos(sel.IdAtencion);
                txtPaciente.Text = sel.TurnoTexto + " - " + sel.NombrePaciente;
            }
            Ui.Llenar(dgvTubos, tubos, t => new object?[] { t.Tubo, t.ColorTapa, t.Examenes });
            txtCodigo.Text = muestra?.Codigo ?? "Sin generar";
            txtEstado.Text = muestra?.Estado ?? "";
            dtpHora.Value = DateTime.Now;
            bool generada = muestra != null && muestra.Estado == EstadoMuestra.Generada;
            btnIniciar.Enabled = sel != null && muestra == null;
            btnEtiquetas.Enabled = generada;
            btnRechazar.Enabled = generada;
            btnConfirmar.Enabled = generada;
            dtpHora.Enabled = generada;
        }

        private void Iniciar()
        {
            var sel = Ui.Seleccionado<Atencion>(dgvCola);
            if (sel == null)
            {
                Ui.Aviso("Seleccione al paciente.");
                return;
            }
            var r = negocio.Iniciar(sel.IdAtencion);
            if (!Ui.Correcto(r)) return;
            MostrarSeleccion();
            Etiquetas();
        }

        private void Etiquetas()
        {
            if (muestra == null)
            {
                Ui.Aviso("Primero inicie la toma.");
                return;
            }
            Ui.Imprimir("Etiquetas " + muestra.Codigo, MuestraNegocio.TextoEtiquetas(muestra, tubos));
        }

        private void Rechazar()
        {
            if (muestra == null)
            {
                Ui.Aviso("Primero inicie la toma.");
                return;
            }
            using var f = new FrmRechazoMuestra(muestra.Codigo + " - " + muestra.NombrePaciente, Catalogo.MotivosRechazoToma, "Rechazo en la toma de muestra",
                "La muestra conserva su código: vuelva a extraerla");
            if (f.ShowDialog(this) != DialogResult.OK) return;
            Ui.Correcto(negocio.RechazarEnToma(muestra, f.Motivo, f.Observacion));
            MostrarSeleccion();
        }

        private void Confirmar()
        {
            if (muestra == null)
            {
                Ui.Aviso("Primero inicie la toma.");
                return;
            }
            var hora = DateTime.Today.Add(dtpHora.Value.TimeOfDay);
            if (!Ui.Confirmar("¿Confirma que extrajo todos los tubos de la muestra " + muestra.Codigo + "?")) return;
            if (Ui.Correcto(negocio.ConfirmarToma(muestra, hora))) Cargar();
        }
    }
}
