using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Admision
{
    public partial class FrmConsultarAtenciones : Form
    {
        private readonly AtencionNegocio negocio = new();

        public FrmConsultarAtenciones()
        {
            InitializeComponent();
            Ui.Preparar(this);
            txtBuscar.MaxLength = 60;
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvAtenciones, Mostrar);
            Ui.AlCambiar(cboEstado, () => Cargar(0));
            btnAnular.Click += (s, e) => Ui.Intentar(Anular);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Iniciar);
        }

        private void Iniciar()
        {
            Ui.Opciones(cboEstado, new[] { "Todos" }.Concat(EstadoAtencion.Todos), 0);
            dtpDesde.Value = DateTime.Today.AddDays(-30);
            dtpHasta.Value = DateTime.Today;
            Cargar(0);
        }

        private void Cargar(int id)
        {
            if (!Ui.RangoValido(dtpDesde, dtpHasta)) return;
            if (id == 0) id = Ui.Seleccionado<Atencion>(dgvAtenciones)?.IdAtencion ?? 0;
            string texto = txtBuscar.Text.Trim();
            string? dni = Validacion.EsDni(texto) ? texto : null;
            string? estado = cboEstado.SelectedIndex <= 0 ? null : cboEstado.SelectedItem?.ToString();
            var lista = negocio.Consultar(dtpDesde.Value.Date, dtpHasta.Value.Date, estado, dni);
            if (dni == null) lista = lista.Where(a => Ui.Coincide(texto, a.Dni, a.NombrePaciente, a.NumeroAtencion)).ToList();
            Ui.Llenar(dgvAtenciones, lista, a => new object?[]
            {
                a.NumeroAtencion, Ui.FechaHora(a.FechaRegistro), a.NombrePaciente, a.Dni, a.Modalidad, a.Examenes, Ui.Soles(a.Total), a.Estado
            });
            if (id > 0) Ui.Seleccionar<Atencion>(dgvAtenciones, a => a.IdAtencion == id);
            Mostrar();
            grpAtenciones.Text = "Atenciones (" + lista.Count + ")";
        }

        private void Mostrar()
        {
            var a = Ui.Seleccionado<Atencion>(dgvAtenciones);
            if (a == null)
            {
                dgvDetalle.Rows.Clear();
                Ui.Limpiar(grpInformacion);
                btnAnular.Enabled = false;
                return;
            }
            Ui.Llenar(dgvDetalle, negocio.ListarExamenes(a.IdAtencion), x => new object?[] { x.NombreExamen, x.Area, Ui.Soles(x.Tarifa), x.Estado });
            txtConvenio.Text = a.Convenio ?? "Sin convenio";
            txtTurno.Text = a.NumeroTurno.HasValue ? a.TurnoTexto + " (" + Ui.Fecha(a.FechaTurno) + ")" : "";
            txtAyuno.Text = a.HorasAyuno?.ToString() ?? "";
            txtMedicamentos.Text = a.Medicamentos ?? "";
            txtMotivoAnulacion.Text = a.MotivoAnulacion ?? "";
            btnAnular.Enabled = a.Estado == EstadoAtencion.PendientePago;
        }

        private void Anular()
        {
            var a = Ui.Seleccionado<Atencion>(dgvAtenciones);
            if (a == null)
            {
                Ui.Aviso("Seleccione la atención que desea anular.");
                return;
            }
            string? motivo = Ui.Pedir("Anular atención " + a.NumeroAtencion, "Motivo de la anulación de " + a.NumeroAtencion + " (" + a.NombrePaciente + "):");
            if (motivo == null) return;
            if (Ui.Correcto(negocio.Anular(a.IdAtencion, motivo))) Cargar(a.IdAtencion);
        }
    }
}
