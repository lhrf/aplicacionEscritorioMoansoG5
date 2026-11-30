using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Mantenedores
{
    public partial class FrmMantParametros : Form
    {
        private readonly ParametroNegocio negocio = new();
        private readonly ExamenNegocio examenes = new();
        private readonly Mantenedor mant;
        private Examen? mostrado;

        public FrmMantParametros()
        {
            InitializeComponent();
            Ui.Preparar(this);
            mant = new Mantenedor(grpDatos, btnNuevo, btnEditar, btnGuardar, btnCancelar, btnInhabilitar, dgvParametros);
            foreach (var t in new[] { txtMinHombre, txtMaxHombre, txtMinMujer, txtMaxMujer })
                t.KeyPress += (s, e) =>
                {
                    if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',') e.Handled = true;
                };
            cboFiltroExamen.DropDownStyle = ComboBoxStyle.DropDown;
            cboFiltroExamen.AutoCompleteMode = AutoCompleteMode.None;
            cboFiltroExamen.MaxLength = 60;
            Ui.AlCambiar(cboFiltroExamen, () =>
            {
                if (Ui.ItemCombo<Examen>(cboFiltroExamen) != null) Cargar(0);
            });
            Ui.AlPresionarEnter(cboFiltroExamen, ElegirExamen);
            cboFiltroExamen.Leave += (s, e) => Ui.Intentar(Restaurar);
            Ui.AlSeleccionar(dgvParametros, Mostrar);
            Ui.AlDobleClic(dgvParametros, Editar);
            btnNuevo.Click += (s, e) => Ui.Intentar(Nuevo);
            btnEditar.Click += (s, e) => Ui.Intentar(Editar);
            btnGuardar.Click += (s, e) => Ui.Intentar(Guardar);
            btnCancelar.Click += (s, e) => Ui.Intentar(Cancelar);
            btnInhabilitar.Click += (s, e) => Ui.Intentar(CambiarEstado);
            btnCerrar.Click += (s, e) => Close();
            FormClosing += (s, e) =>
            {
                if (mant.Editando && !Ui.Confirmar("Hay cambios sin guardar. ¿Desea cerrar de todos modos?")) e.Cancel = true;
            };
            Load += (s, e) => Ui.Intentar(() =>
            {
                Ui.Combo(cboFiltroExamen, examenes.Listar(""), "", "IdExamen", 0);
                Cargar(0);
            });
        }

        private void ElegirExamen()
        {
            if (!cboFiltroExamen.Enabled) return;
            string texto = cboFiltroExamen.Text.Trim();
            var actual = Ui.ItemCombo<Examen>(cboFiltroExamen);
            if (actual != null && actual.ToString() == texto)
            {
                if (actual != mostrado) Cargar(0);
                return;
            }
            var lista = cboFiltroExamen.Items.OfType<Examen>().Where(x => Ui.Coincide(texto, x.Codigo, x.Nombre)).ToList();
            if (texto.Length == 0 || lista.Count == 0)
            {
                if (texto.Length > 0) Ui.Aviso("No hay exámenes que coincidan con \"" + texto + "\".");
                Restaurar();
                return;
            }
            var elegido = Ui.Elegir("Elija el examen (" + lista.Count + " coincidencias)", lista, x => x.ToString() + (x.Habilitado ? "" : " (inhabilitado)"));
            if (elegido == null)
            {
                Restaurar();
                return;
            }
            cboFiltroExamen.SelectedItem = elegido;
            if (elegido != mostrado) Cargar(0);
        }

        private void Restaurar()
        {
            if (mostrado == null || Ui.ItemCombo<Examen>(cboFiltroExamen) == mostrado && cboFiltroExamen.Text == mostrado.ToString()) return;
            cboFiltroExamen.SelectedItem = mostrado;
            cboFiltroExamen.Text = mostrado.ToString();
        }

        private void Cargar(int id)
        {
            var ex = Ui.ItemCombo<Examen>(cboFiltroExamen);
            mostrado = ex;
            var lista = ex == null ? new List<Parametro>() : negocio.ListarPorExamen(ex.IdExamen);
            Ui.Llenar(dgvParametros, lista, x => new object?[] { x.Orden, x.Nombre, x.Unidad, x.ReferenciaHombre, x.ReferenciaMujer, x.EstadoTexto });
            if (id > 0) Ui.Seleccionar<Parametro>(dgvParametros, x => x.IdParametro == id);
            grpParametros.Text = ex == null ? "Parámetros del examen" : "Parámetros de " + ex.Nombre + " (" + lista.Count + ")";
            btnNuevo.Enabled = ex != null && !mant.Editando;
            Mostrar();
        }

        private void Mostrar()
        {
            if (mant.Editando) return;
            var x = Ui.Seleccionado<Parametro>(dgvParametros);
            Ui.Limpiar(grpDatos);
            nudOrden.Value = 1;
            mant.Estado(x?.Habilitado);
            btnEditar.Enabled = x != null;
            btnInhabilitar.Enabled = x != null;
            if (x == null) return;
            txtNombre.Text = x.Nombre;
            nudOrden.Value = Math.Max(nudOrden.Minimum, Math.Min(nudOrden.Maximum, x.Orden));
            txtUnidad.Text = x.Unidad ?? "";
            txtReferencia.Text = x.ReferenciaTexto ?? "";
            txtMinHombre.Text = Numero(x.MinimoHombre);
            txtMaxHombre.Text = Numero(x.MaximoHombre);
            txtMinMujer.Text = Numero(x.MinimoMujer);
            txtMaxMujer.Text = Numero(x.MaximoMujer);
        }

        private static string Numero(decimal? v) => v.HasValue ? Rango.Numero(v.Value) : "";

        private static bool Leer(TextBox caja, string nombre, out decimal? valor)
        {
            valor = null;
            if (Validacion.Vacio(caja.Text)) return true;
            if (Validacion.EsNumero(caja.Text, out decimal v))
            {
                valor = v;
                return true;
            }
            Ui.Aviso("El valor de " + nombre + " no es un número válido.");
            caja.Focus();
            return false;
        }

        private void Nuevo()
        {
            if (Ui.ItemCombo<Examen>(cboFiltroExamen) == null)
            {
                Ui.Aviso("Seleccione primero el examen.");
                return;
            }
            mant.Nuevo();
            cboFiltroExamen.Enabled = false;
            nudOrden.Value = Math.Min(nudOrden.Maximum, dgvParametros.Rows.Count + 1);
            txtNombre.Focus();
        }

        private void Editar()
        {
            var x = Ui.Seleccionado<Parametro>(dgvParametros);
            if (x == null)
            {
                Ui.Aviso("Seleccione el parámetro que desea editar.");
                return;
            }
            mant.Editar(x.IdParametro);
            cboFiltroExamen.Enabled = false;
            txtNombre.Focus();
        }

        private void Guardar()
        {
            var ex = Ui.ItemCombo<Examen>(cboFiltroExamen);
            if (!Leer(txtMinHombre, "mínimo hombre", out var minH) || !Leer(txtMaxHombre, "máximo hombre", out var maxH) ||
                !Leer(txtMinMujer, "mínimo mujer", out var minM) || !Leer(txtMaxMujer, "máximo mujer", out var maxM)) return;
            var x = new Parametro
            {
                IdParametro = mant.Id,
                IdExamen = ex?.IdExamen ?? 0,
                Nombre = txtNombre.Text,
                Unidad = txtUnidad.Text,
                ReferenciaTexto = txtReferencia.Text,
                Orden = (int)nudOrden.Value,
                MinimoHombre = minH,
                MaximoHombre = maxH,
                MinimoMujer = minM,
                MaximoMujer = maxM
            };
            var r = negocio.Guardar(x);
            if (!Ui.Mostrar(r)) return;
            mant.Cancelar();
            cboFiltroExamen.Enabled = true;
            Cargar(r.Id);
        }

        private void Cancelar()
        {
            mant.Cancelar();
            cboFiltroExamen.Enabled = true;
            Cargar(Ui.Seleccionado<Parametro>(dgvParametros)?.IdParametro ?? 0);
        }

        private void CambiarEstado()
        {
            var x = Ui.Seleccionado<Parametro>(dgvParametros);
            if (x == null)
            {
                Ui.Aviso("Seleccione un parámetro.");
                return;
            }
            if (x.Habilitado)
            {
                if (!Ui.Confirmar("¿Inhabilitar el parámetro " + x.Nombre + "? Ya no se pedirá al registrar resultados.")) return;
                Ui.Correcto(negocio.Inhabilitar(x.IdParametro));
            }
            else
            {
                Ui.Mostrar(negocio.Habilitar(x.IdParametro));
            }
            Cargar(x.IdParametro);
        }
    }
}
