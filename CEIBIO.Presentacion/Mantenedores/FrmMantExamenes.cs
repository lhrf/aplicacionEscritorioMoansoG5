using CEIBIO.Entidades;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion.Mantenedores
{
    public partial class FrmMantExamenes : Form
    {
        private readonly ExamenNegocio negocio = new();
        private readonly Mantenedor mant;

        public FrmMantExamenes()
        {
            InitializeComponent();
            Ui.Preparar(this);
            mant = new Mantenedor(grpDatos, btnNuevo, btnEditar, btnGuardar, btnCancelar, btnInhabilitar, dgvExamenes);
            Ui.Mayusculas(txtCodigo);
            cboArea.Items.AddRange(Catalogo.Areas);
            cboTipoMuestra.Items.AddRange(Catalogo.TiposMuestra);
            btnBuscar.Click += (s, e) => Ui.Intentar(() => Cargar(0));
            Ui.AlPresionarEnter(txtBuscar, () => Cargar(0));
            Ui.AlSeleccionar(dgvExamenes, Mostrar);
            Ui.AlDobleClic(dgvExamenes, Editar);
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
                clbTubos.Items.Clear();
                foreach (var t in new TuboNegocio().ListarHabilitados()) clbTubos.Items.Add(t);
                clbEquipos.Items.Clear();
                foreach (var q in new EquipoNegocio().ListarHabilitados()) clbEquipos.Items.Add(q);
                Cargar(0);
            });
        }

        private void Cargar(int id)
        {
            var lista = negocio.Listar(txtBuscar.Text);
            Ui.Llenar(dgvExamenes, lista, x => new object?[] { x.Codigo, x.Nombre, x.Area, x.TipoMuestra, Ui.Soles(x.Tarifa), x.AyunoTexto, x.Tubos, x.Equipos, x.EstadoTexto });
            if (id > 0 && !Ui.Seleccionar<Examen>(dgvExamenes, x => x.IdExamen == id) && txtBuscar.Text.Length > 0)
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
            var x = Ui.Seleccionado<Examen>(dgvExamenes);
            Ui.Limpiar(grpDatos);
            mant.Estado(x?.Habilitado);
            btnEditar.Enabled = x != null;
            btnInhabilitar.Enabled = x != null;
            if (x == null) return;
            var completo = negocio.ObtenerPorId(x.IdExamen) ?? x;
            txtCodigo.Text = completo.Codigo;
            txtNombre.Text = completo.Nombre;
            cboArea.SelectedItem = completo.Area;
            cboTipoMuestra.SelectedItem = completo.TipoMuestra;
            nudTarifa.Value = Math.Min(nudTarifa.Maximum, completo.Tarifa);
            nudAyuno.Value = Math.Min(nudAyuno.Maximum, completo.HorasAyuno);
            txtIndicaciones.Text = completo.Indicaciones ?? "";
            for (int i = 0; i < clbTubos.Items.Count; i++)
                clbTubos.SetItemChecked(i, clbTubos.Items[i] is Tubo t && completo.IdTubos.Contains(t.IdTubo));
            for (int i = 0; i < clbEquipos.Items.Count; i++)
                clbEquipos.SetItemChecked(i, clbEquipos.Items[i] is Equipo q && completo.IdEquipos.Contains(q.IdEquipo));
        }

        private void Nuevo()
        {
            mant.Nuevo();
            txtCodigo.Focus();
        }

        private void Editar()
        {
            var x = Ui.Seleccionado<Examen>(dgvExamenes);
            if (x == null)
            {
                Ui.Aviso("Seleccione el registro que desea editar.");
                return;
            }
            mant.Editar(x.IdExamen);
            txtCodigo.Focus();
        }

        private void Guardar()
        {
            var x = new Examen
            {
                IdExamen = mant.Id,
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Area = cboArea.SelectedItem?.ToString() ?? "",
                TipoMuestra = cboTipoMuestra.SelectedItem?.ToString() ?? "",
                Tarifa = nudTarifa.Value,
                HorasAyuno = (int)nudAyuno.Value,
                Indicaciones = txtIndicaciones.Text,
                IdTubos = clbTubos.CheckedItems.OfType<Tubo>().Select(t => t.IdTubo).ToList(),
                IdEquipos = clbEquipos.CheckedItems.OfType<Equipo>().Select(q => q.IdEquipo).ToList()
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
            var x = Ui.Seleccionado<Examen>(dgvExamenes);
            if (x == null)
            {
                Ui.Aviso("Seleccione un registro.");
                return;
            }
            if (x.Habilitado)
            {
                if (!Ui.Confirmar("¿Inhabilitar " + x.Nombre + "? Ya no aparecerá en las listas de selección.")) return;
                Ui.Correcto(negocio.Inhabilitar(x.IdExamen));
            }
            else
            {
                Ui.Mostrar(negocio.Habilitar(x.IdExamen));
            }
            Cargar(x.IdExamen);
        }
    }
}
