using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Mantenedores
{
    public partial class FrmMantTubos : Form
    {
        private readonly TuboNegocio negocio = new();
        private readonly Mantenedor mant;

        public FrmMantTubos()
        {
            InitializeComponent();
            Ui.Preparar(this);
            mant = new Mantenedor(grpDatos, btnNuevo, btnEditar, btnGuardar, btnCancelar, btnInhabilitar, dgvTubos);
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvTubos, Mostrar);
            Ui.AlDobleClic(dgvTubos, Editar);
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
                Cargar(0);
            });
        }

        private void Cargar(int id)
        {
            var lista = negocio.Listar(txtBuscar.Text);
            Ui.Llenar(dgvTubos, lista, x => new object?[] { x.Nombre, x.ColorTapa, x.Aditivo, x.MinutosCentrifugacion > 0 ? x.MinutosCentrifugacion.ToString() : "No", x.EstadoTexto });
            if (id > 0 && !Ui.Seleccionar<Tubo>(dgvTubos, x => x.IdTubo == id) && txtBuscar.Text.Length > 0)
            {
                txtBuscar.Clear();
                Cargar(id);
                return;
            }
            Mostrar();
        }

        private void Mostrar()
        {
            if (mant.Editando) return;
            var x = Ui.Seleccionado<Tubo>(dgvTubos);
            Ui.Limpiar(grpDatos);
            mant.Estado(x?.Habilitado);
            btnEditar.Enabled = x != null;
            btnInhabilitar.Enabled = x != null;
            if (x == null) return;
            txtNombre.Text = x.Nombre;
            txtColor.Text = x.ColorTapa;
            txtAditivo.Text = x.Aditivo ?? "";
            nudMinutos.Value = Math.Min(nudMinutos.Maximum, x.MinutosCentrifugacion);
        }

        private void Nuevo()
        {
            mant.Nuevo();
            txtNombre.Focus();
        }

        private void Editar()
        {
            var x = Ui.Seleccionado<Tubo>(dgvTubos);
            if (x == null)
            {
                Ui.Aviso("Seleccione el registro que desea editar.");
                return;
            }
            mant.Editar(x.IdTubo);
            txtNombre.Focus();
        }

        private void Guardar()
        {
            var x = new Tubo
            {
                IdTubo = mant.Id,
                Nombre = txtNombre.Text,
                ColorTapa = txtColor.Text,
                Aditivo = txtAditivo.Text,
                MinutosCentrifugacion = (int)nudMinutos.Value
            };
            var r = negocio.Guardar(x);
            if (!Ui.Mostrar(r)) return;
            mant.Cancelar();
            Cargar(r.Id);
        }

        private void Cancelar()
        {
            mant.Cancelar();
            Mostrar();
        }

        private void CambiarEstado()
        {
            var x = Ui.Seleccionado<Tubo>(dgvTubos);
            if (x == null)
            {
                Ui.Aviso("Seleccione un registro.");
                return;
            }
            if (x.Habilitado)
            {
                if (!Ui.Confirmar("¿Inhabilitar " + x.Nombre + "? Ya no aparecerá en las listas de selección.")) return;
                Ui.Correcto(negocio.Inhabilitar(x.IdTubo));
            }
            else
            {
                Ui.Mostrar(negocio.Habilitar(x.IdTubo));
            }
            Cargar(x.IdTubo);
        }
    }
}
