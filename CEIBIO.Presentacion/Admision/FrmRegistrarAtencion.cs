using System.Text;
using CEIBIO.Entidades;
using CEIBIO.Negocio;
using CEIBIO.Presentacion.Mantenedores;

namespace CEIBIO.Presentacion.Admision
{
    public partial class FrmRegistrarAtencion : Form
    {
        private readonly AtencionNegocio negocio = new();
        private readonly PacienteNegocio pacientes = new();
        private readonly List<Examen> seleccionados = new();
        private Paciente? paciente;
        private string direccionSugerida = "";
        private string telefonoSugerido = "";

        public FrmRegistrarAtencion()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Ui.SoloDigitos(txtDni, 8);
            Ui.SoloDigitos(txtTelefono, 9);
            txtMedicamentos.MaxLength = 200;
            txtDireccion.MaxLength = 150;
            txtReferencia.MaxLength = 150;
            txtExamen.MaxLength = 60;

            btnBuscar.Click += (s, e) => Ui.Intentar(BuscarPaciente);
            Ui.AlPresionarEnter(txtDni, BuscarPaciente);
            txtDni.TextChanged += (s, e) =>
            {
                if (paciente != null && txtDni.Text.Trim() != paciente.Dni) Asignar(null);
            };
            btnPaciente.Click += (s, e) => Ui.Intentar(() => AbrirPaciente(txtDni.Text));
            rdbSede.CheckedChanged += (s, e) => Ui.Intentar(CambiarModalidad);
            rdbDomicilio.CheckedChanged += (s, e) => Ui.Intentar(CambiarModalidad);
            Ui.AlCambiar(cboConvenio, Refrescar);
            btnBuscarExamen.Click += (s, e) => Ui.Intentar(BuscarExamen);
            Ui.AlPresionarEnter(txtExamen, BuscarExamen);
            btnAgregar.Click += (s, e) => Ui.Intentar(Agregar);
            Ui.AlPresionarEnter(cboExamen, Agregar);
            btnQuitar.Click += (s, e) => Ui.Intentar(Quitar);
            Ui.AlDobleClic(dgvExamenes, Quitar);
            btnRegistrar.Click += (s, e) => Ui.Intentar(Registrar);
            btnImprimir.Click += (s, e) => Ui.Intentar(Imprimir);
            btnLimpiar.Click += (s, e) => Ui.Intentar(() =>
            {
                if (seleccionados.Count == 0 || Ui.Confirmar("Se descartará la atención en curso. ¿Continuar?")) Limpiar();
            });
            btnCerrar.Click += (s, e) => Close();
            Load += (s, e) => Ui.Intentar(Iniciar);
        }

        private void Iniciar()
        {
            var lista = new List<Convenio> { new Convenio { IdConvenio = 0, Institucion = "Sin convenio" } };
            lista.AddRange(negocio.ListarConvenios());
            Ui.Combo(cboConvenio, lista, "Descripcion", "IdConvenio", 0);
            dtpFechaVisita.MinDate = DateTime.Today;
            dtpFechaVisita.MaxDate = DateTime.Today.AddDays(60);
            Limpiar();
        }

        private void Limpiar()
        {
            paciente = null;
            seleccionados.Clear();
            txtDni.Clear();
            txtPaciente.Clear();
            txtSexoEdad.Clear();
            rdbSede.Checked = true;
            cboConvenio.SelectedIndex = cboConvenio.Items.Count > 0 ? 0 : -1;
            nudAyuno.Value = 0;
            txtMedicamentos.Clear();
            txtExamen.Clear();
            cboExamen.DataSource = null;
            cboExamen.Items.Clear();
            grpBuscarExamen.Text = "Agregar exámenes";
            txtDireccion.Clear();
            txtReferencia.Clear();
            txtTelefono.Clear();
            direccionSugerida = "";
            telefonoSugerido = "";
            dtpFechaVisita.Value = DateTime.Today.AddDays(1) <= dtpFechaVisita.MaxDate ? DateTime.Today.AddDays(1) : DateTime.Today;
            CambiarModalidad();
            Refrescar();
            txtDni.Focus();
        }

        private void BuscarPaciente()
        {
            string dni = txtDni.Text.Trim();
            if (!Validacion.EsDni(dni))
            {
                Ui.Aviso("Ingrese un DNI de 8 dígitos.");
                txtDni.Focus();
                return;
            }
            var p = pacientes.BuscarPorDni(dni);
            if (p == null)
            {
                Asignar(null);
                if (Ui.Confirmar("El paciente con DNI " + dni + " no está registrado. ¿Desea registrarlo ahora?")) AbrirPaciente(dni);
                return;
            }
            if (!p.Habilitado)
            {
                Asignar(null);
                Ui.Aviso("El paciente " + p.NombreCompleto + " está inhabilitado. Habilítelo en la opción Pacientes para registrarle una atención.");
                return;
            }
            Asignar(p);
        }

        private void AbrirPaciente(string dni)
        {
            using var f = new FrmMantPacientes(dni, true);
            if (f.ShowDialog(this) == DialogResult.OK && f.Paciente != null) Asignar(f.Paciente);
        }

        private void Asignar(Paciente? p)
        {
            paciente = p;
            txtPaciente.Text = p?.NombreCompleto ?? "";
            txtSexoEdad.Text = p == null ? "" : p.Sexo + ", " + p.Edad + " años";
            if (txtDireccion.Text.Trim().Length == 0 || txtDireccion.Text == direccionSugerida)
            {
                direccionSugerida = p?.Direccion ?? "";
                txtDireccion.Text = direccionSugerida;
                txtReferencia.Clear();
            }
            if (txtTelefono.Text.Trim().Length == 0 || txtTelefono.Text == telefonoSugerido)
            {
                telefonoSugerido = p?.Telefono ?? "";
                txtTelefono.Text = telefonoSugerido;
            }
            if (p != null)
            {
                txtDni.Text = p.Dni;
                txtExamen.Focus();
            }
        }

        private void CambiarModalidad()
        {
            bool domicilio = rdbDomicilio.Checked;
            grpVisita.Enabled = domicilio;
            nudAyuno.Enabled = !domicilio;
            if (domicilio) nudAyuno.Value = 0;
            Refrescar();
        }

        private void BuscarExamen()
        {
            string texto = txtExamen.Text.Trim();
            if (texto.Length < 2)
            {
                Ui.Aviso("Escriba al menos 2 letras del nombre o código del examen.");
                txtExamen.Focus();
                return;
            }
            var lista = negocio.BuscarExamenes(texto);
            Ui.Combo(cboExamen, lista, "", "IdExamen");
            if (lista.Count == 0)
            {
                grpBuscarExamen.Text = "Agregar exámenes";
                Ui.Aviso("No se encontraron exámenes con \"" + texto + "\".");
                return;
            }
            cboExamen.SelectedIndex = 0;
            cboExamen.Focus();
            bool exacto = lista[0].Codigo.Equals(texto, StringComparison.OrdinalIgnoreCase) ||
                          lista[0].Nombre.Equals(texto, StringComparison.OrdinalIgnoreCase);
            if (lista.Count > 1 && !exacto) cboExamen.DroppedDown = true;
            grpBuscarExamen.Text = lista.Count == 1 ? "Agregar exámenes (1 resultado)" : "Agregar exámenes (" + lista.Count + " resultados: elija el correcto)";
        }

        private void Agregar()
        {
            var ex = Ui.ItemCombo<Examen>(cboExamen);
            if (ex == null)
            {
                Ui.Aviso("Busque y seleccione un examen.");
                return;
            }
            if (seleccionados.Any(x => x.IdExamen == ex.IdExamen))
            {
                Ui.Aviso("El examen " + ex.Nombre + " ya fue agregado.");
                return;
            }
            if (ex.Parametros == 0)
            {
                Ui.Aviso("El examen " + ex.Nombre + " todavía no tiene parámetros de resultado configurados. Pida al Administrador que los registre antes de usarlo.");
                return;
            }
            seleccionados.Add(ex);
            Refrescar();
            txtExamen.SelectAll();
            txtExamen.Focus();
        }

        private void Quitar()
        {
            var ex = Ui.Seleccionado<Examen>(dgvExamenes);
            if (ex == null)
            {
                Ui.Aviso("Seleccione el examen que desea quitar.");
                return;
            }
            seleccionados.Remove(ex);
            Refrescar();
        }

        private void Refrescar()
        {
            Ui.Llenar(dgvExamenes, seleccionados, e => new object?[] { e.Codigo, e.Nombre, e.Area, e.AyunoTexto, Ui.Soles(e.Tarifa) });
            var costo = AtencionNegocio.Calcular(seleccionados, Ui.ItemCombo<Convenio>(cboConvenio));
            lblSubtotal.Text = Ui.Soles(costo.Subtotal);
            lblDescuento.Text = Ui.Soles(costo.Descuento);
            lblTotal.Text = Ui.Soles(costo.Total);
            txtIndicaciones.Text = seleccionados.Count == 0 ? "" : AtencionNegocio.TextoIndicaciones(seleccionados);
            btnQuitar.Enabled = seleccionados.Count > 0;
            btnImprimir.Enabled = seleccionados.Count > 0;
        }

        private void Registrar()
        {
            string modalidad = rdbDomicilio.Checked ? Modalidad.ADomicilio : Modalidad.EnSede;
            VisitaDomiciliaria? visita = null;
            if (rdbDomicilio.Checked)
                visita = new VisitaDomiciliaria
                {
                    Direccion = txtDireccion.Text,
                    Referencia = txtReferencia.Text,
                    Telefono = txtTelefono.Text,
                    FechaProgramada = dtpFechaVisita.Value.Date
                };
            int? ayuno = rdbSede.Checked ? (int)nudAyuno.Value : null;
            var r = negocio.Registrar(paciente, modalidad, Ui.ItemCombo<Convenio>(cboConvenio), seleccionados.ToList(), ayuno, txtMedicamentos.Text, visita);
            if (!Ui.Correcto(r)) return;
            if (Ui.Confirmar(r.Mensaje + Environment.NewLine + Environment.NewLine + "¿Desea imprimir las indicaciones para el paciente?"))
                Ui.Imprimir("Indicaciones " + r.Dato, TextoImpresion(r.Dato));
            Limpiar();
        }

        private void Imprimir()
        {
            if (seleccionados.Count == 0)
            {
                Ui.Aviso("Agregue al menos un examen.");
                return;
            }
            Ui.Imprimir("Indicaciones", TextoImpresion(""));
        }

        private string TextoImpresion(string numero)
        {
            var sb = new StringBuilder();
            sb.AppendLine("LABORATORIO CLÍNICO CEIBIO S.A.C.");
            sb.AppendLine("INDICACIONES PARA EL PACIENTE" + (numero.Length > 0 ? " - Atención " + numero : ""));
            sb.AppendLine(new string('-', 60));
            sb.AppendLine("Paciente : " + (paciente?.NombreCompleto ?? ""));
            sb.AppendLine("DNI      : " + (paciente?.Dni ?? ""));
            sb.AppendLine("Modalidad: " + (rdbDomicilio.Checked ? Modalidad.ADomicilio + " - " + dtpFechaVisita.Value.ToString("dd/MM/yyyy") : Modalidad.EnSede));
            sb.AppendLine(new string('-', 60));
            foreach (var e in seleccionados) sb.AppendLine("- " + e.Nombre);
            sb.AppendLine();
            sb.AppendLine("Total a pagar: " + lblTotal.Text);
            sb.AppendLine();
            sb.AppendLine(txtIndicaciones.Text);
            if (numero.Length > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Acérquese a Caja para realizar el pago.");
            }
            return sb.ToString();
        }
    }
}
