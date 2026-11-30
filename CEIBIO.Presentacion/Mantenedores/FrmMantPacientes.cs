using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Mantenedores
{
    public partial class FrmMantPacientes : Form
    {
        private readonly PacienteNegocio negocio = new();
        private readonly Mantenedor mant;
        private readonly bool seleccionar;
        private readonly string dniInicial;

        public Paciente? Paciente { get; private set; }

        public FrmMantPacientes() : this(null, false)
        {
        }

        public FrmMantPacientes(string? dni, bool seleccionar)
        {
            InitializeComponent();
            this.seleccionar = seleccionar;
            dniInicial = dni?.Trim() ?? "";
            btnUsar.Visible = seleccionar;
            Ui.Preparar(this);
            mant = new Mantenedor(grpDatos, btnNuevo, btnEditar, btnGuardar, btnCancelar, btnInhabilitar, dgvPacientes);
            cboSexo.Items.AddRange(Catalogo.Sexos);
            Ui.SoloDigitos(txtDni, 8);
            Ui.SoloDigitos(txtTelefono, 9);
            txtBuscar.MaxLength = 60;
            dtpNacimiento.MaxDate = DateTime.Today;
            dtpNacimiento.MinDate = DateTime.Today.AddYears(-120);
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvPacientes, Mostrar);
            Ui.AlDobleClic(dgvPacientes, () => { if (seleccionar) Usar(); else Editar(); });
            btnUsar.Click += (s, e) => Ui.Intentar(Usar);
            dtpNacimiento.ValueChanged += (s, e) => MostrarEdad();
            btnNuevo.Click += (s, e) => Ui.Intentar(Nuevo);
            btnEditar.Click += (s, e) => Ui.Intentar(Editar);
            btnGuardar.Click += (s, e) => Ui.Intentar(Guardar);
            btnCancelar.Click += (s, e) => Ui.Intentar(Cancelar);
            btnInhabilitar.Click += (s, e) => Ui.Intentar(CambiarEstado);
            btnCerrar.Click += (s, e) => Close();
            FormClosing += (s, e) =>
            {
                if (mant.Editando && DialogResult != DialogResult.OK && !Ui.Confirmar("Hay cambios sin guardar. ¿Desea cerrar de todos modos?")) e.Cancel = true;
            };
            Load += (s, e) => Ui.Intentar(Iniciar);
        }

        private void Iniciar()
        {
            if (!Validacion.EsDni(dniInicial))
            {
                Cargar(0);
                txtBuscar.Focus();
                return;
            }
            txtBuscar.Text = dniInicial;
            Cargar(0);
            var existente = Ui.Seleccionado<Paciente>(dgvPacientes);
            if (existente != null && existente.Dni == dniInicial) return;
            if (seleccionar)
            {
                Nuevo();
                txtDni.Text = dniInicial;
                txtNombres.Focus();
            }
        }

        private void Cargar(int id)
        {
            var lista = negocio.Listar(txtBuscar.Text);
            Ui.Llenar(dgvPacientes, lista, x => new object?[]
            {
                x.Dni, x.NombreCompleto, x.Sexo, x.Edad, x.Telefono, x.Direccion, Ui.Fecha(x.FechaRegistro), x.EstadoTexto
            });
            if (id > 0 && !Ui.Seleccionar<Paciente>(dgvPacientes, x => x.IdPaciente == id) && txtBuscar.Text.Length > 0)
            {
                txtBuscar.Clear();
                Cargar(id);
                return;
            }
            grpPacientes.Text = "Pacientes registrados (" + lista.Count + ")";
            Mostrar();
        }

        private void Mostrar()
        {
            if (mant.Editando) return;
            var x = Ui.Seleccionado<Paciente>(dgvPacientes);
            Ui.Limpiar(grpDatos);
            mant.Estado(x?.Habilitado);
            btnEditar.Enabled = x != null;
            btnInhabilitar.Enabled = x != null;
            btnUsar.Enabled = x != null;
            if (x == null)
            {
                txtEdad.Clear();
                return;
            }
            txtDni.Text = x.Dni;
            cboSexo.SelectedItem = x.Sexo;
            txtNombres.Text = x.Nombres;
            txtApellidos.Text = x.Apellidos;
            dtpNacimiento.Value = x.FechaNacimiento < dtpNacimiento.MinDate ? dtpNacimiento.MinDate : x.FechaNacimiento;
            txtTelefono.Text = x.Telefono ?? "";
            txtDireccion.Text = x.Direccion ?? "";
            txtRegistro.Text = Ui.Fecha(x.FechaRegistro);
            MostrarEdad();
        }

        private void MostrarEdad()
        {
            txtEdad.Text = new Paciente { FechaNacimiento = dtpNacimiento.Value.Date }.Edad + " años";
        }

        private void Nuevo()
        {
            mant.Nuevo();
            btnUsar.Enabled = false;
            txtDni.ReadOnly = false;
            dtpNacimiento.Value = DateTime.Today.AddYears(-30);
            txtRegistro.Text = Ui.Fecha(DateTime.Today);
            MostrarEdad();
            txtDni.Focus();
        }

        private void Editar()
        {
            var x = Ui.Seleccionado<Paciente>(dgvPacientes);
            if (x == null)
            {
                Ui.Aviso("Seleccione el paciente que desea editar.");
                return;
            }
            mant.Editar(x.IdPaciente);
            btnUsar.Enabled = false;
            txtDni.ReadOnly = true;
            txtNombres.Focus();
        }

        private void Guardar()
        {
            var x = new Paciente
            {
                IdPaciente = mant.Id,
                Dni = txtDni.Text,
                Nombres = txtNombres.Text,
                Apellidos = txtApellidos.Text,
                Sexo = cboSexo.SelectedItem?.ToString() ?? "",
                FechaNacimiento = dtpNacimiento.Value.Date,
                Telefono = txtTelefono.Text,
                Direccion = txtDireccion.Text
            };
            var r = negocio.Guardar(x);
            if (seleccionar ? !Ui.Correcto(r) : !Ui.Mostrar(r)) return;
            mant.Cancelar();
            txtDni.ReadOnly = false;
            if (seleccionar)
            {
                Paciente = negocio.ObtenerPorId(r.Id);
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            Cargar(r.Id);
        }

        private void Cancelar()
        {
            mant.Cancelar();
            txtDni.ReadOnly = false;
            Mostrar();
        }

        private void Usar()
        {
            var x = Ui.Seleccionado<Paciente>(dgvPacientes);
            if (mant.Editando) return;
            if (x == null)
            {
                Ui.Aviso("Seleccione al paciente o registre uno nuevo.");
                return;
            }
            if (!x.Habilitado)
            {
                Ui.Aviso("El paciente está inhabilitado. Presione Habilitar si desea registrarle una atención.");
                return;
            }
            Paciente = x;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CambiarEstado()
        {
            var x = Ui.Seleccionado<Paciente>(dgvPacientes);
            if (x == null)
            {
                Ui.Aviso("Seleccione un paciente.");
                return;
            }
            if (x.Habilitado)
            {
                if (!Ui.Confirmar("¿Inhabilitar a " + x.NombreCompleto + "? No se le podrán registrar nuevas atenciones, pero su historial se conserva.")) return;
                Ui.Correcto(negocio.Inhabilitar(x.IdPaciente));
            }
            else
            {
                Ui.Mostrar(negocio.Habilitar(x.IdPaciente));
            }
            Cargar(x.IdPaciente);
        }
    }
}
