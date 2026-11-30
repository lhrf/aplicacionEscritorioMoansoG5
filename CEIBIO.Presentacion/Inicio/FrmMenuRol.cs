using CEIBIO.Presentacion.Admision;
using CEIBIO.Presentacion.Caja;
using CEIBIO.Presentacion.Laboratorio;
using CEIBIO.Presentacion.Mantenedores;
using CEIBIO.Presentacion.TomaMuestras;
using CEIBIO.Presentacion.Supervision;

namespace CEIBIO.Presentacion.Inicio
{
    public partial class FrmMenuRol : Form
    {
        public const string Admision = "Asesor de Admisión";
        public const string Cajero = "Cajero";
        public const string Tecnico = "Técnico de Toma de Muestras";
        public const string Tecnologo = "Tecnólogo Médico";
        public const string Responsable = "Responsable del Laboratorio";
        public const string Administrador = "Administrador del Sistema";

        private const int AnchoTarjeta = 340;
        private const int AltoTarjeta = 96;

        public FrmMenuRol(string rol)
        {
            InitializeComponent();
            Ui.Preparar(this);
            var color = Estilo(rol);
            lblTitulo.Text = rol;
            Text = "CEIBIO - " + rol;
            pnlFranja.BackColor = color;
            btnVolver.Click += (s, e) => Close();
            var opciones = Opciones(rol);
            foreach (var (texto, descripcion, crear) in opciones)
                Agregar(texto, descripcion, color, crear);
            Load += (s, e) => Ajustar();
        }

        private void Ajustar()
        {
            if (flpOpciones.Controls.Count == 0) return;
            flpOpciones.PerformLayout();
            var ultima = flpOpciones.Controls[flpOpciones.Controls.Count - 1];
            int sobra = flpOpciones.ClientSize.Height - (ultima.Bottom + ultima.Margin.Bottom);
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - sobra + 6);
            CenterToScreen();
        }

        private static Color Estilo(string rol) => rol switch
        {
            Admision => Color.FromArgb(11, 61, 110),
            Cajero => Color.FromArgb(0, 121, 107),
            Tecnico => Color.FromArgb(198, 40, 40),
            Tecnologo => Color.FromArgb(106, 27, 154),
            Responsable => Color.FromArgb(2, 119, 189),
            _ => Color.FromArgb(69, 90, 100)
        };

        private static List<(string, string, Func<Form>)> Opciones(string rol) => rol switch
        {
            Admision => new()
            {
                ("Registrar atención", "Buscar o registrar al paciente y elegir sus exámenes", () => new FrmRegistrarAtencion()),
                ("Pacientes", "Registrar, buscar, editar e inhabilitar pacientes", () => new FrmMantPacientes()),
                ("Visitas domiciliarias", "Ver y reprogramar las visitas a domicilio", () => new FrmVisitas()),
                ("Entregar resultados", "Entregar el reporte al paciente o a un familiar", () => new FrmEntregarResultado()),
                ("Consultar atenciones", "Buscar atenciones y anular las que no se pagaron", () => new FrmConsultarAtenciones())
            },
            Cajero => new()
            {
                ("Cobrar atención", "Registrar el pago y emitir la boleta con el turno", () => new FrmCobrar()),
                ("Comprobantes", "Consultar, reimprimir o anular boletas", () => new FrmComprobantes()),
                ("Recaudación del día", "Total cobrado por medio de pago", () => new FrmRecaudacion())
            },
            Tecnico => new()
            {
                ("Toma de muestras en sede", "Atender a los pacientes por orden de turno", () => new FrmTomaMuestraSede()),
                ("Toma de muestras a domicilio", "Atender las visitas programadas", () => new FrmTomaMuestraDomicilio())
            },
            Tecnologo => new()
            {
                ("Recibir muestras", "Revisar y recibir las muestras que llegan al laboratorio", () => new FrmRecibirMuestra()),
                ("Registrar resultados", "Ingresar los resultados de cada examen", () => new FrmRegistrarResultados())
            },
            Responsable => new()
            {
                ("Validar resultados", "Aprobar los resultados o pedir que se repitan", () => new FrmValidarResultados()),
                ("Consultar reportes", "Ver los reportes generados y su entrega", () => new FrmConsultarReportes())
            },
            Administrador => new()
            {
                ("Pacientes", "Registrar, buscar, editar e inhabilitar pacientes", () => new FrmMantPacientes()),
                ("Exámenes", "Catálogo de exámenes, tarifas y condiciones", () => new FrmMantExamenes()),
                ("Parámetros", "Parámetros y rangos de referencia por examen", () => new FrmMantParametros()),
                ("Tubos y recipientes", "Tubos que se usan en la toma de muestras", () => new FrmMantTubos()),
                ("Convenios", "Instituciones con descuento", () => new FrmMantConvenios()),
                ("Medios de pago", "Formas de pago aceptadas en Caja", () => new FrmMantMediosPago()),
                ("Equipos", "Equipos del laboratorio", () => new FrmMantEquipos())
            },
            _ => new()
        };

        private void Agregar(string texto, string descripcion, Color color, Func<Form> crear)
        {
            var tarjeta = Tarjeta.Crear(texto, descripcion, color, new Size(AnchoTarjeta, AltoTarjeta));
            Tarjeta.Activar(tarjeta, () =>
            {
                using var f = crear();
                f.ShowDialog(this);
            });
            flpOpciones.Controls.Add(tarjeta);
        }
    }
}
