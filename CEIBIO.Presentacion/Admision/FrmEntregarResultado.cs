using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Admision
{
    public partial class FrmEntregarResultado : Form
    {
        private readonly ReporteNegocio negocio = new();

        public FrmEntregarResultado()
        {
            InitializeComponent();
            Ui.Preparar(this);
            txtBuscar.MaxLength = 15;
            Ui.Mayusculas(txtBuscar);
            Ui.SoloDigitos(txtDniRecibe, 8);
            txtNombre.MaxLength = 150;
            Ui.Opciones(cboRelacion, Catalogo.Relaciones);
            btnBuscar.Click += (s, e) => Ui.Intentar(Buscar);
            Ui.AlPresionarEnter(txtBuscar, Buscar);
            Ui.AlSeleccionar(dgvReportes, Mostrar);
            Ui.AlCambiar(cboRelacion, CambiarRelacion);
            btnEntregar.Click += (s, e) => Ui.Intentar(Entregar);
            btnImprimir.Click += (s, e) => Ui.Intentar(Imprimir);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Mostrar);
        }

        private void Buscar() => Buscar(true);

        private void Buscar(bool avisar)
        {
            if (Validacion.Vacio(txtBuscar.Text))
            {
                Ui.Aviso("Ingrese el DNI del paciente, el número de boleta o el número de atención.");
                txtBuscar.Focus();
                return;
            }
            var lista = negocio.BuscarParaEntrega(txtBuscar.Text);
            Ui.Llenar(dgvReportes, lista, r => new object?[]
            {
                r.NumeroAtencion, r.NumeroComprobante, r.NombrePaciente, r.Dni, r.Examenes, Ui.FechaHora(r.FechaGeneracion), r.Estado
            });
            Mostrar();
            if (lista.Count == 0 && avisar) Ui.Info("No hay resultados listos para entregar con ese dato. Puede que todavía estén en proceso o que ya se hayan entregado.");
        }

        private void Mostrar()
        {
            var r = Ui.Seleccionado<Reporte>(dgvReportes);
            txtReporte.Text = r?.Contenido.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) ?? "";
            bool puede = r != null && r.Estado == EstadoReporte.ListoParaEntrega;
            grpEntrega.Enabled = puede;
            btnEntregar.Enabled = puede;
            btnImprimir.Enabled = r != null;
            cboRelacion.SelectedIndex = puede ? 0 : -1;
            CambiarRelacion();
        }

        private void CambiarRelacion()
        {
            var r = Ui.Seleccionado<Reporte>(dgvReportes);
            bool esPaciente = r != null && cboRelacion.SelectedItem?.ToString() == "Paciente";
            txtNombre.Text = esPaciente ? r!.NombrePaciente : "";
            txtDniRecibe.Text = esPaciente ? r!.Dni : "";
            txtNombre.ReadOnly = esPaciente;
            txtDniRecibe.ReadOnly = esPaciente;
        }

        private void Entregar()
        {
            var r = Ui.Seleccionado<Reporte>(dgvReportes);
            if (r == null)
            {
                Ui.Aviso("Seleccione el resultado que va a entregar.");
                return;
            }
            string relacion = cboRelacion.SelectedItem?.ToString() ?? "";
            if (relacion.Length == 0)
            {
                Ui.Aviso("Seleccione quién recoge el resultado.");
                cboRelacion.Focus();
                return;
            }
            if (Validacion.Vacio(txtNombre.Text) || !Validacion.EsDni(txtDniRecibe.Text))
            {
                Ui.Aviso("Ingrese el nombre y el DNI (8 dígitos) de quien recoge.");
                (Validacion.Vacio(txtNombre.Text) ? (Control)txtNombre : txtDniRecibe).Focus();
                return;
            }
            if (!Ui.Confirmar("¿Confirma la entrega del resultado de " + r.NombrePaciente + " a " + txtNombre.Text.Trim() + " (" + relacion + ")?" +
                              Environment.NewLine + "Al aceptar se abrirá el reporte para imprimirlo.")) return;
            var resp = negocio.Entregar(r, relacion, txtNombre.Text, txtDniRecibe.Text);
            if (!Ui.Correcto(resp)) return;
            Ui.Imprimir("Reporte " + r.NumeroAtencion, r.Contenido);
            Buscar(false);
        }

        private void Imprimir()
        {
            var r = Ui.Seleccionado<Reporte>(dgvReportes);
            if (r == null)
            {
                Ui.Aviso("Seleccione un resultado.");
                return;
            }
            Ui.Imprimir("Reporte " + r.NumeroAtencion, r.Contenido);
        }
    }
}
