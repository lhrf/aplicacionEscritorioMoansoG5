using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Admision
{
    public partial class FrmVisitas : Form
    {
        private readonly VisitaNegocio negocio = new();
        private List<VisitaDomiciliaria> visitas = new();

        public FrmVisitas()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.AlEscribir(txtBuscar, () => Filtrar(0));
            Ui.SoloDigitos(txtTelefono, 9);
            txtDireccion.MaxLength = 150;
            txtReferencia.MaxLength = 150;
            txtMotivo.MaxLength = 200;
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlCambiar(cboEstado, () => Cargar(0));
            Ui.AlSeleccionar(dgvVisitas, Mostrar);
            btnReprogramar.Click += (s, e) => Ui.Intentar(Reprogramar);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Iniciar);
        }

        private void Iniciar()
        {
            Ui.Opciones(cboEstado, new[] { "Todos" }.Concat(EstadoVisita.Todos), 0);
            dtpDesde.Value = DateTime.Today.AddDays(-7);
            dtpHasta.Value = DateTime.Today.AddDays(30);
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.MaxDate = DateTime.Today.AddDays(60);
            Cargar(0);
        }

        private void Cargar(int id)
        {
            if (!Ui.RangoValido(dtpDesde, dtpHasta)) return;
            if (id == 0) id = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas)?.IdVisita ?? 0;
            string? estado = cboEstado.SelectedIndex <= 0 ? null : cboEstado.SelectedItem?.ToString();
            visitas = negocio.Listar(dtpDesde.Value.Date, dtpHasta.Value.Date, estado);
            Filtrar(id);
        }

        private void Filtrar(int id)
        {
            if (id == 0) id = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas)?.IdVisita ?? 0;
            var lista = visitas.Where(v => Ui.Coincide(txtBuscar.Text, v.Dni, v.NombrePaciente, v.NumeroAtencion, v.Direccion)).ToList();
            Ui.Llenar(dgvVisitas, lista, v => new object?[]
            {
                v.NumeroAtencion, v.NombrePaciente, v.Direccion, v.Telefono, Ui.Fecha(v.FechaProgramada), v.Estado, v.Motivo
            });
            if (id > 0) Ui.Seleccionar<VisitaDomiciliaria>(dgvVisitas, v => v.IdVisita == id);
            grpVisitas.Text = "Visitas (" + (lista.Count == visitas.Count ? lista.Count.ToString() : lista.Count + " de " + visitas.Count) + ")";
            Mostrar();
        }

        private void Mostrar()
        {
            var v = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas);
            txtDireccion.Text = v?.Direccion ?? "";
            txtReferencia.Text = v?.Referencia ?? "";
            txtTelefono.Text = v?.Telefono ?? "";
            txtMotivo.Clear();
            var fecha = v == null || v.FechaProgramada.Date < DateTime.Today ? DateTime.Today : v.FechaProgramada.Date;
            dtpFecha.Value = fecha > dtpFecha.MaxDate ? dtpFecha.MaxDate : fecha;
            bool puede = v != null && v.Estado != EstadoVisita.Realizada &&
                         (v.EstadoAtencion == EstadoAtencion.PendientePago || v.EstadoAtencion == EstadoAtencion.VisitaProgramada);
            grpReprogramar.Text = v == null ? "Reprogramar visita"
                : puede ? "Reprogramar visita de " + v.NombrePaciente
                : "La visita de " + v.NombrePaciente + " ya no se puede reprogramar (atención: " + v.EstadoAtencion + ")";
            grpReprogramar.Enabled = puede;
            btnReprogramar.Enabled = puede;
        }

        private void Reprogramar()
        {
            var v = Ui.Seleccionado<VisitaDomiciliaria>(dgvVisitas);
            if (v == null)
            {
                Ui.Aviso("Seleccione la visita que desea reprogramar.");
                return;
            }
            var nueva = new VisitaDomiciliaria
            {
                IdVisita = v.IdVisita,
                IdAtencion = v.IdAtencion,
                NombrePaciente = v.NombrePaciente,
                Estado = v.Estado,
                EstadoAtencion = v.EstadoAtencion,
                Direccion = txtDireccion.Text,
                Referencia = txtReferencia.Text,
                Telefono = txtTelefono.Text,
                FechaProgramada = dtpFecha.Value.Date,
                Motivo = txtMotivo.Text
            };
            if (Ui.Mostrar(negocio.Reprogramar(nueva))) Cargar(v.IdVisita);
        }
    }
}
