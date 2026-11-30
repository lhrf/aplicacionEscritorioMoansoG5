using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Laboratorio
{
    public partial class FrmRegistrarResultados : Form
    {
        private readonly ResultadoNegocio negocio = new();
        private readonly MuestraNegocio muestras = new();
        private List<Muestra> enAnalisis = new();
        private Atencion? atencion;
        private bool cargando;

        public FrmRegistrarResultados()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.AlEscribir(txtBuscar, Filtrar);
            txtObservacion.MaxLength = 300;
            colValor.MaxInputLength = 100;
            Ui.AlSeleccionar(dgvMuestras, MostrarMuestra);
            Ui.AlCambiar(cboExamen, () => { if (!cargando) MostrarExamen(); });
            dgvResultados.CellEndEdit += (s, e) => Ui.Intentar(() => MarcarFila(e.RowIndex));
            dgvResultados.DataError += (s, e) => e.ThrowException = false;
            btnGuardar.Click += (s, e) => Ui.Intentar(() => Guardar(true));
            btnEnviar.Click += (s, e) => Ui.Intentar(Enviar);
            btnActualizar.Click += (s, e) => Ui.Intentar(Cargar);
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Iniciar);
        }

        private void Iniciar()
        {
            Cargar();
        }

        private void Cargar()
        {
            enAnalisis = muestras.ListarEnAnalisis();
            Filtrar();
        }
        private void Filtrar()
        {
            int id = Ui.Seleccionado<Muestra>(dgvMuestras)?.IdMuestra ?? 0;
            var lista = enAnalisis.Where(m => Ui.Coincide(txtBuscar.Text, m.Codigo, m.Dni, m.NombrePaciente, m.NumeroAtencion)).ToList();
            Ui.Llenar(dgvMuestras, lista, m => new object?[]
            {
                m.Codigo, m.NumeroAtencion, m.NombrePaciente, Ui.FechaHora(m.FechaRecepcion), m.Examenes, m.Avance
            });
            if (id > 0) Ui.Seleccionar<Muestra>(dgvMuestras, m => m.IdMuestra == id);
            grpMuestras.Text = "Muestras en análisis (" + (lista.Count == enAnalisis.Count ? lista.Count.ToString() : lista.Count + " de " + enAnalisis.Count) + ")";
            MostrarMuestra();
        }

        private void MostrarMuestra()
        {
            var m = Ui.Seleccionado<Muestra>(dgvMuestras);
            atencion = m == null ? null : negocio.ObtenerAtencion(m.IdAtencion);
            txtPaciente.Text = atencion?.NombrePaciente ?? "";
            txtSexoEdad.Text = atencion == null ? "" : atencion.Sexo + ", " + new Paciente { FechaNacimiento = atencion.FechaNacimiento }.Edad + " años";
            cargando = true;
            try
            {
                var examenes = atencion == null ? new List<AtencionExamen>() : negocio.ListarExamenes(atencion.IdAtencion);
                Ui.Combo(cboExamen, examenes, "", "IdExamen");
                int indice = examenes.FindIndex(x => x.Estado == EstadoExamen.Pendiente);
                cboExamen.SelectedIndex = examenes.Count == 0 ? -1 : Math.Max(0, indice);
            }
            finally
            {
                cargando = false;
            }
            MostrarExamen();
        }

        private void MostrarExamen()
        {
            var ex = Ui.ItemCombo<AtencionExamen>(cboExamen);
            var lista = atencion == null || ex == null ? new List<Resultado>() : negocio.ListarParaRegistro(atencion.IdAtencion, ex.IdExamen);
            Ui.Llenar(dgvResultados, lista, r => new object?[] { r.Parametro, r.Valor, r.Unidad, r.Referencia, r.FueraTexto });
            for (int i = 0; i < dgvResultados.Rows.Count; i++) MarcarFila(i);
            bool editable = ex != null && ex.Estado == EstadoExamen.Pendiente;
            dgvResultados.ReadOnly = !editable;
            foreach (DataGridViewColumn c in dgvResultados.Columns) c.ReadOnly = c != colValor || !editable;
            cboEquipo.Enabled = editable;
            txtObservacion.ReadOnly = !editable;
            btnGuardar.Enabled = editable;
            btnEnviar.Enabled = editable;
            txtObservacion.Text = ex?.Observacion ?? "";
            var equipos = ex == null ? new List<Equipo>() : negocio.ListarEquipos(ex.IdExamen);
            var opciones = equipos.Count == 1 ? equipos
                : new List<Equipo> { new Equipo { IdEquipo = 0, Nombre = equipos.Count == 0 ? "(El examen no tiene equipos asignados)" : "(Seleccione el equipo)" } }.Concat(equipos).ToList();
            Ui.Combo(cboEquipo, opciones, "Nombre", "IdEquipo", 0);
            if (ex?.IdEquipo is int guardado && equipos.Any(q => q.IdEquipo == guardado)) cboEquipo.SelectedValue = guardado;
            txtRepetir.Text = lista.Select(r => r.MotivoRepeticion).FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
            grpExamen.Text = TextoAvance(ex);
            if (editable && dgvResultados.Rows.Count > 0)
            {
                dgvResultados.CurrentCell = dgvResultados.Rows[0].Cells[colValor.Index];
            }
        }

        private string TextoAvance(AtencionExamen? ex)
        {
            if (ex == null) return "Examen";
            var todos = cboExamen.Items.OfType<AtencionExamen>().ToList();
            var faltan = todos.Where(x => x.Estado == EstadoExamen.Pendiente).Select(x => x.NombreExamen).ToList();
            string avance = "   |   Enviados " + (todos.Count - faltan.Count) + " de " + todos.Count + (faltan.Count > 0 ? ". Falta enviar: " + string.Join(", ", faltan) : ". Todos enviados");
            string texto = "Examen: " + ex.NombreExamen + " (" + ex.Estado + ")" + avance;
            return texto.Length <= 150 ? texto : texto.Substring(0, 147) + "...";
        }

        private void MarcarFila(int fila)
        {
            if (fila < 0 || fila >= dgvResultados.Rows.Count) return;
            var row = dgvResultados.Rows[fila];
            if (row.Tag is not Resultado r) return;
            string texto = row.Cells[colValor.Index].Value?.ToString() ?? "";
            bool fuera = r.EsNumerico && Validacion.EsNumero(texto, out decimal v) && Rango.Fuera(v, r.Minimo, r.Maximo);
            row.Cells[colFuera.Index].Value = fuera ? "Sí" : "";
            row.DefaultCellStyle.ForeColor = fuera ? Color.FromArgb(180, 35, 24) : Color.FromArgb(31, 35, 40);
        }

        private List<Resultado> Valores()
        {
            dgvResultados.EndEdit();
            var lista = new List<Resultado>();
            foreach (DataGridViewRow row in dgvResultados.Rows)
            {
                if (row.Tag is not Resultado r) continue;
                r.Valor = row.Cells[colValor.Index].Value?.ToString();
                lista.Add(r);
            }
            return lista;
        }

        private bool Guardar(bool avisar)
        {
            if (atencion == null)
            {
                Ui.Aviso("Seleccione una muestra.");
                return false;
            }
            var ex = Ui.ItemCombo<AtencionExamen>(cboExamen);
            var equipo = Ui.ItemCombo<Equipo>(cboEquipo);
            int? idEquipo = equipo == null || equipo.IdEquipo == 0 ? null : equipo.IdEquipo;
            var r = negocio.Guardar(atencion.IdAtencion, ex, idEquipo, txtObservacion.Text, Valores());
            if (!r.Exito || avisar) Ui.Mostrar(r);
            if (r.Exito && avisar) RecargarExamen(ex?.IdExamen ?? 0);
            return r.Exito;
        }

        private void Enviar()
        {
            var ex = Ui.ItemCombo<AtencionExamen>(cboExamen);
            if (atencion == null || ex == null)
            {
                Ui.Aviso("Seleccione la muestra y el examen.");
                return;
            }
            var equipo = Ui.ItemCombo<Equipo>(cboEquipo);
            if (equipo == null || equipo.IdEquipo == 0)
            {
                Ui.Aviso("Seleccione el equipo con el que se procesó " + ex.NombreExamen + ". Solo aparecen los equipos asignados a este examen.");
                cboEquipo.Focus();
                cboEquipo.DroppedDown = true;
                return;
            }
            var otros = cboExamen.Items.OfType<AtencionExamen>().Where(x => x.IdExamen != ex.IdExamen && x.Estado == EstadoExamen.Pendiente).Select(x => x.NombreExamen).ToList();
            string siguiente = otros.Count == 0
                ? "Es el último examen pendiente: la atención pasará al Responsable del Laboratorio."
                : "La atención seguirá En análisis hasta que envíe también: " + string.Join(", ", otros) + ".";
            if (!Ui.Confirmar("¿Enviar los resultados de " + ex.NombreExamen + " a validación? Después ya no podrá modificarlos." +
                              Environment.NewLine + Environment.NewLine + siguiente)) return;
            if (!Guardar(false)) return;
            var r = negocio.Enviar(atencion.IdAtencion, ex);
            if (!Ui.Correcto(r)) return;
            Cargar();
        }

        private void RecargarExamen(int idExamen)
        {
            if (atencion == null) return;
            cargando = true;
            try
            {
                var examenes = negocio.ListarExamenes(atencion.IdAtencion);
                Ui.Combo(cboExamen, examenes, "", "IdExamen");
                int indice = idExamen > 0 ? examenes.FindIndex(x => x.IdExamen == idExamen) : examenes.FindIndex(x => x.Estado == EstadoExamen.Pendiente);
                cboExamen.SelectedIndex = examenes.Count == 0 ? -1 : Math.Max(0, indice);
            }
            finally
            {
                cargando = false;
            }
            MostrarExamen();
        }
    }
}
