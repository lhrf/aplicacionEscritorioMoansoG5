using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Caja
{
    public partial class FrmCobrar : Form
    {
        private readonly CajaNegocio negocio = new();
        private List<Atencion> pendientes = new();

        public FrmCobrar()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.AlEscribir(txtBuscar, Filtrar);
            Ui.Mayusculas(txtOperacion);
            Ui.AlSeleccionar(dgvPendientes, Mostrar);
            Ui.AlCambiar(cboMedio, CambiarMedio);
            nudRecibido.ValueChanged += (s, e) => CalcularVuelto();
            nudRecibido.KeyUp += (s, e) => CalcularVuelto();
            btnCobrar.Click += (s, e) => Ui.Intentar(Cobrar);
            btnActualizar.Click += (s, e) => Ui.Intentar(() => Cargar());
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Iniciar);
        }

        private void Iniciar()
        {
            Ui.Combo(cboMedio, negocio.ListarMedios(), "Nombre", "IdMedioPago", 0);
            Cargar();
        }

        private void Cargar()
        {
            pendientes = negocio.ListarPendientes();
            Filtrar();
        }
        private void Filtrar()
        {
            int id = Ui.Seleccionado<Atencion>(dgvPendientes)?.IdAtencion ?? 0;
            var lista = pendientes.Where(a => Ui.Coincide(txtBuscar.Text, a.Dni, a.NombrePaciente, a.NumeroAtencion)).ToList();
            Ui.Llenar(dgvPendientes, lista, a => new object?[]
            {
                a.NumeroAtencion, Ui.FechaHora(a.FechaRegistro), a.NombrePaciente, a.Dni, a.Modalidad, a.Convenio ?? "", Ui.Soles(a.Total)
            });
            if (id > 0) Ui.Seleccionar<Atencion>(dgvPendientes, a => a.IdAtencion == id);
            grpPendientes.Text = "Atenciones pendientes de pago (" + (lista.Count == pendientes.Count ? lista.Count.ToString() : lista.Count + " de " + pendientes.Count) + ")";
            Mostrar();
        }

        private void Mostrar()
        {
            var a = Ui.Seleccionado<Atencion>(dgvPendientes);
            if (a == null)
            {
                dgvDetalle.Rows.Clear();
                lblSubtotal.Text = Ui.Soles(0);
                lblDescuento.Text = Ui.Soles(0);
                lblTotal.Text = Ui.Soles(0);
                nudRecibido.Value = 0;
                txtOperacion.Clear();
                grpPago.Enabled = false;
                btnCobrar.Enabled = false;
                CalcularVuelto();
                return;
            }
            Ui.Llenar(dgvDetalle, negocio.ListarDetalle(a.IdAtencion), x => new object?[] { x.NombreExamen, Ui.Soles(x.Tarifa) });
            lblSubtotal.Text = Ui.Soles(a.Subtotal);
            lblDescuento.Text = Ui.Soles(a.Descuento) + (a.Convenio != null ? "  (" + a.Convenio + ")" : "");
            lblTotal.Text = Ui.Soles(a.Total);
            nudRecibido.Value = Math.Min(nudRecibido.Maximum, a.Total);
            txtOperacion.Clear();
            grpPago.Enabled = true;
            btnCobrar.Enabled = true;
            CambiarMedio();
        }

        private void CambiarMedio()
        {
            var m = Ui.ItemCombo<MedioPago>(cboMedio);
            bool efectivo = m != null && m.EsEfectivo;
            nudRecibido.Enabled = efectivo;
            txtOperacion.Enabled = m != null && !efectivo && m.RequiereOperacion;
            if (!txtOperacion.Enabled) txtOperacion.Clear();
            CalcularVuelto();
        }

        private void CalcularVuelto()
        {
            var a = Ui.Seleccionado<Atencion>(dgvPendientes);
            var m = Ui.ItemCombo<MedioPago>(cboMedio);
            if (a == null || m == null || !m.EsEfectivo)
            {
                lblVuelto.Text = Ui.Soles(0);
                lblVuelto.ForeColor = Color.FromArgb(11, 61, 110);
                return;
            }
            decimal vuelto = nudRecibido.Value - a.Total;
            lblVuelto.Text = vuelto < 0 ? "Falta " + Ui.Soles(-vuelto) : Ui.Soles(vuelto);
            lblVuelto.ForeColor = vuelto < 0 ? Color.FromArgb(180, 35, 24) : Color.FromArgb(11, 61, 110);
        }

        private void Cobrar()
        {
            var a = Ui.Seleccionado<Atencion>(dgvPendientes);
            if (a == null)
            {
                Ui.Aviso("Seleccione la atención que va a cobrar.");
                return;
            }
            var medio = Ui.ItemCombo<MedioPago>(cboMedio);
            if (!Ui.Confirmar("¿Cobrar " + Ui.Soles(a.Total) + " a " + a.NombrePaciente + (medio != null ? " con " + medio.Nombre : "") + "?")) return;
            var r = negocio.Cobrar(a, medio, nudRecibido.Value, txtOperacion.Text);
            if (!Ui.Correcto(r)) return;
            var c = negocio.ObtenerComprobante(r.Id);
            if (c != null) Ui.Imprimir("Boleta " + c.Numero, CajaNegocio.TextoComprobante(c));
            Cargar();
        }
    }
}
