using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Supervision
{
    public partial class FrmValidarResultados : Form
    {
        private readonly ResultadoNegocio negocio = new();
        private List<Atencion> pendientes = new();
        private List<Resultado> resultados = new();

        public FrmValidarResultados()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.AlEscribir(txtBuscar, Filtrar);
            txtMotivo.MaxLength = 200;
            Ui.AlSeleccionar(dgvAtenciones, Mostrar);
            btnAprobar.Click += (s, e) => Ui.Intentar(Aprobar);
            btnRepetir.Click += (s, e) => Ui.Intentar(Repetir);
            btnVistaPrevia.Click += (s, e) => Ui.Intentar(VistaPrevia);
            btnActualizar.Click += (s, e) => Ui.Intentar(Cargar);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Cargar);
        }

        private void Cargar()
        {
            pendientes = negocio.ListarPendientesValidacion();
            Filtrar();
        }
        private void Filtrar()
        {
            int id = Ui.Seleccionado<Atencion>(dgvAtenciones)?.IdAtencion ?? 0;
            var lista = pendientes.Where(a => Ui.Coincide(txtBuscar.Text, a.Dni, a.NombrePaciente, a.NumeroAtencion)).ToList();
            Ui.Llenar(dgvAtenciones, lista, a => new object?[]
            {
                a.NumeroAtencion, a.NombrePaciente, a.Dni, a.Sexo, new Paciente { FechaNacimiento = a.FechaNacimiento }.Edad, a.Examenes
            });
            if (id > 0) Ui.Seleccionar<Atencion>(dgvAtenciones, a => a.IdAtencion == id);
            grpAtenciones.Text = "Atenciones pendientes de validación (" + (lista.Count == pendientes.Count ? lista.Count.ToString() : lista.Count + " de " + pendientes.Count) + ")";
            Mostrar();
        }

        private void Mostrar()
        {
            var a = Ui.Seleccionado<Atencion>(dgvAtenciones);
            resultados = a == null ? new List<Resultado>() : negocio.ListarPorAtencion(a.IdAtencion);
            Ui.Llenar(dgvResultados, resultados, r => new object?[]
            {
                r.NombreExamen, r.Parametro, r.Valor, r.Unidad, r.Referencia, r.FueraTexto
            });
            foreach (DataGridViewRow row in dgvResultados.Rows)
                if (row.Tag is Resultado r && r.FueraDeRango)
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(180, 35, 24);
            var examenes = a == null ? new List<AtencionExamen>() : negocio.ListarExamenes(a.IdAtencion);
            Ui.Combo(cboExamen, examenes.Where(x => x.Estado == EstadoExamen.Enviado), "NombreExamen", "IdExamen");
            txtMotivo.Clear();
            int fuera = resultados.Count(r => r.FueraDeRango);
            string? problema = a == null ? null
                : examenes.Count == 0 ? "esta atención no tiene exámenes registrados"
                : examenes.Any(x => x.Estado != EstadoExamen.Enviado) ? "hay exámenes que todavía no se enviaron a validación"
                : resultados.Count == 0 || resultados.Any(r => Validacion.Vacio(r.Valor)) ? "hay resultados sin registrar"
                : null;
            grpResultados.Text = problema != null ? "Resultados registrados - No se puede aprobar: " + problema
                : "Resultados registrados" + (fuera > 0 ? " (" + fuera + " fuera de rango, en rojo)" : "");
            btnAprobar.Enabled = a != null && problema == null;
            btnRepetir.Enabled = a != null && cboExamen.Items.Count > 0;
            btnVistaPrevia.Enabled = a != null && resultados.Count > 0;
            grpRepetir.Enabled = a != null && cboExamen.Items.Count > 0;
        }

        private void Aprobar()
        {
            var a = Ui.Seleccionado<Atencion>(dgvAtenciones);
            if (a == null)
            {
                Ui.Aviso("Seleccione la atención.");
                return;
            }
            int fuera = resultados.Count(r => r.FueraDeRango);
            if (!Ui.Confirmar("¿Aprobar los resultados de " + a.NombrePaciente + " y generar el reporte?" +
                              (fuera > 0 ? Environment.NewLine + "Tiene " + fuera + " valor(es) fuera del rango de referencia." : ""))) return;
            if (Ui.Correcto(negocio.Aprobar(a.IdAtencion))) Cargar();
        }

        private void Repetir()
        {
            var a = Ui.Seleccionado<Atencion>(dgvAtenciones);
            if (a == null)
            {
                Ui.Aviso("Seleccione la atención.");
                return;
            }
            var ex = Ui.ItemCombo<AtencionExamen>(cboExamen);
            if (ex == null)
            {
                Ui.Aviso("Seleccione el examen que se debe repetir.");
                cboExamen.Focus();
                return;
            }
            if (Validacion.Vacio(txtMotivo.Text))
            {
                Ui.Aviso("Indique por qué se debe repetir " + ex.NombreExamen + ".");
                txtMotivo.Focus();
                return;
            }
            if (!Ui.Confirmar("¿Pedir que se repita " + ex.NombreExamen + "? La atención volverá a En análisis y el Tecnólogo Médico deberá registrar y enviar ese examen otra vez.")) return;
            if (Ui.Correcto(negocio.Repetir(a.IdAtencion, ex.IdExamen, ex.NombreExamen, txtMotivo.Text))) Cargar();
        }

        private void VistaPrevia()
        {
            var a = Ui.Seleccionado<Atencion>(dgvAtenciones);
            if (a == null || resultados.Count == 0)
            {
                Ui.Aviso("Seleccione una atención con resultados.");
                return;
            }
            Ui.Imprimir("Vista previa " + a.NumeroAtencion, ReporteNegocio.Construir(a, resultados, DateTime.Now));
        }
    }
}
