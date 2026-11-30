using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Mantenedores
{
    public partial class FrmMantEquipos : Form
    {
        private readonly EquipoNegocio negocio = new();
        private readonly Mantenedor mant;

        public FrmMantEquipos()
        {
            InitializeComponent();
            Ui.Preparar(this);
            mant = new Mantenedor(grpDatos, btnNuevo, btnEditar, btnGuardar, btnCancelar, btnInhabilitar, dgvEquipos);
            Ui.Mayusculas(txtCodigo);
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvEquipos, Mostrar);
            Ui.AlDobleClic(dgvEquipos, Editar);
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
            Ui.Llenar(dgvEquipos, lista, x => new object?[] { x.Codigo, x.Nombre, x.Marca, x.Modelo, x.EstadoTexto });
            if (id > 0 && !Ui.Seleccionar<Equipo>(dgvEquipos, x => x.IdEquipo == id) && txtBuscar.Text.Length > 0)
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
            var x = Ui.Seleccionado<Equipo>(dgvEquipos);
            Ui.Limpiar(grpDatos);
            mant.Estado(x?.Habilitado);
            btnEditar.Enabled = x != null;
            btnInhabilitar.Enabled = x != null;
            if (x == null) return;
            txtCodigo.Text = x.Codigo;
            txtNombre.Text = x.Nombre;
            txtMarca.Text = x.Marca ?? "";
            txtModelo.Text = x.Modelo ?? "";
        }

        private void Nuevo()
        {
            mant.Nuevo();
            txtCodigo.Focus();
        }

        private void Editar()
        {
            var x = Ui.Seleccionado<Equipo>(dgvEquipos);
            if (x == null)
            {
                Ui.Aviso("Seleccione el registro que desea editar.");
                return;
            }
            mant.Editar(x.IdEquipo);
            txtCodigo.Focus();
        }

        private void Guardar()
        {
            var x = new Equipo
            {
                IdEquipo = mant.Id,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Marca = txtMarca.Text,
                Modelo = txtModelo.Text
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
            var x = Ui.Seleccionado<Equipo>(dgvEquipos);
            if (x == null)
            {
                Ui.Aviso("Seleccione un registro.");
                return;
            }
            if (x.Habilitado)
            {
                if (!Ui.Confirmar("¿Inhabilitar " + x.Nombre + "? Ya no aparecerá en las listas de selección.")) return;
                Ui.Correcto(negocio.Inhabilitar(x.IdEquipo));
            }
            else
            {
                Ui.Mostrar(negocio.Habilitar(x.IdEquipo));
            }
            Cargar(x.IdEquipo);
        }
    }
}
