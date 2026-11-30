using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.TomaMuestras
{
    public partial class FrmTomaMuestraDomicilio : Form
    {
        private readonly MuestraNegocio negocio = new();
        private List<VisitaDomiciliaria> visitas = new();
        private Muestra? muestra;
        private List<TuboRequerido> tubos = new();

        public FrmTomaMuestraDomicilio()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.AlEscribir(txtBuscar, Filtrar);
            Ui.AlSeleccionar(dgvVisitas, MostrarSeleccion);
            btnIniciar.Click += (s, e) => Ui.Intentar(Iniciar);
            btnEtiquetas.Click += (s, e) => Ui.Intentar(Etiquetas);
            btnRechazar.Click += (s, e) => Ui.Intentar(Rechazar);
            btnConfirmar.Click += (s, e) => Ui.Intentar(Confirmar);
            btnNoRealizada.Click += (s, e) => Ui.Intentar(NoRealizada);
            btnActualizar.Click += (s, e) => Ui.Intentar(Cargar);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Cargar);
        }

        private void Cargar()
        {
            visitas = negocio.VisitasPendientes();
            Filtrar();
        }
        private void Filtrar()
        {
            int id = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas)?.IdVisita ?? 0;
            var lista = visitas.Where(v => Ui.Coincide(txtBuscar.Text, v.Dni, v.NombrePaciente, v.Direccion, v.Referencia, v.NumeroAtencion)).ToList();
            Ui.Llenar(dgvVisitas, lista, v => new object?[]
            {
                v.NumeroAtencion, v.NombrePaciente, v.Direccion, v.Referencia, v.Telefono, Ui.Fecha(v.FechaProgramada), v.Examenes
            });
            if (id > 0) Ui.Seleccionar<VisitaDomiciliaria>(dgvVisitas, v => v.IdVisita == id);
            grpVisitas.Text = "Visitas programadas hasta hoy (" + (lista.Count == visitas.Count ? lista.Count.ToString() : lista.Count + " de " + visitas.Count) + ")";
            MostrarSeleccion();
        }

        private void NoRealizada()
        {
            var v = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas);
            if (v == null)
            {
                Ui.Aviso("Seleccione la visita.");
                return;
            }
            if (muestra != null && muestra.Estado != EstadoMuestra.Generada)
            {
                Ui.Aviso("La muestra de esta visita ya fue tomada.");
                return;
            }
            string? motivo = Ui.Pedir("Visita no realizada", "¿Por qué no se pudo realizar la visita de " + v.NombrePaciente + "? Admisión deberá reprogramarla.");
            if (motivo == null) return;
            if (Ui.Correcto(negocio.VisitaNoRealizada(v, motivo))) Cargar();
        }

        private void MostrarSeleccion()
        {
            var sel = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas);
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
                txtPaciente.Text = sel.NombrePaciente;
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
            btnNoRealizada.Enabled = sel != null && (muestra == null || generada);
        }

        private void Iniciar()
        {
            var sel = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas);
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
