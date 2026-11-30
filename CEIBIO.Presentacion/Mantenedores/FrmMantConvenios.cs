using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Mantenedores
{
    public partial class FrmMantConvenios : Form
    {
        private readonly ConvenioNegocio negocio = new();
        private readonly Mantenedor mant;

        public FrmMantConvenios()
        {
            InitializeComponent();
            Ui.Preparar(this);
            mant = new Mantenedor(grpDatos, btnNuevo, btnEditar, btnGuardar, btnCancelar, btnInhabilitar, dgvConvenios);
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvConvenios, Mostrar);
            Ui.AlDobleClic(dgvConvenios, Editar);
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
            Ui.Llenar(dgvConvenios, lista, x => new object?[] { x.Institucion, x.PorcentajeDescuento.ToString("0.##") + " %", Ui.Fecha(x.FechaInicio), Ui.Fecha(x.FechaFin), x.EstadoTexto });
            if (id > 0 && !Ui.Seleccionar<Convenio>(dgvConvenios, x => x.IdConvenio == id) && txtBuscar.Text.Length > 0)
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
            var x = Ui.Seleccionado<Convenio>(dgvConvenios);
            Ui.Limpiar(grpDatos);
            mant.Estado(x?.Habilitado);
            btnEditar.Enabled = x != null;
            btnInhabilitar.Enabled = x != null;
            if (x == null) return;
            txtInstitucion.Text = x.Institucion;
            nudDescuento.Value = Math.Min(nudDescuento.Maximum, x.PorcentajeDescuento);
            dtpInicio.Value = x.FechaInicio;
            dtpFin.Value = x.FechaFin;
        }

        private void Nuevo()
        {
            mant.Nuevo();
            dtpFin.Value = DateTime.Today.AddYears(1);
            txtInstitucion.Focus();
        }

        private void Editar()
        {
            var x = Ui.Seleccionado<Convenio>(dgvConvenios);
            if (x == null)
            {
                Ui.Aviso("Seleccione el registro que desea editar.");
                return;
            }
            mant.Editar(x.IdConvenio);
            txtInstitucion.Focus();
        }

        private void Guardar()
        {
            var x = new Convenio
            {
                IdConvenio = mant.Id,
                Institucion = txtInstitucion.Text,
                PorcentajeDescuento = nudDescuento.Value,
                FechaInicio = dtpInicio.Value.Date,
                FechaFin = dtpFin.Value.Date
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
            var x = Ui.Seleccionado<Convenio>(dgvConvenios);
            if (x == null)
            {
                Ui.Aviso("Seleccione un registro.");
                return;
            }
            if (x.Habilitado)
            {
                if (!Ui.Confirmar("¿Inhabilitar " + x.Institucion + "? Ya no aparecerá en las listas de selección.")) return;
                Ui.Correcto(negocio.Inhabilitar(x.IdConvenio));
            }
            else
            {
                Ui.Mostrar(negocio.Habilitar(x.IdConvenio));
            }
            Cargar(x.IdConvenio);
        }
    }
}
