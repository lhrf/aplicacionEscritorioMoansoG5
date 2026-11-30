namespace CEIBIO.Presentacion.TomaMuestras
{
    public partial class FrmRechazoMuestra : Form
    {
        public string Motivo => cboMotivo.SelectedItem?.ToString() ?? "";
        public string Observacion => txtObservacion.Text.Trim();

        public FrmRechazoMuestra(string muestra, IEnumerable<string> motivos, string titulo, string? aviso = null)
        {
            InitializeComponent();
            Ui.Preparar(this);
            Text = titulo;
            lblTitulo.Text = titulo;
            txtMuestra.Text = muestra;
            if (!string.IsNullOrWhiteSpace(aviso)) grpRechazo.Text = aviso;
            txtObservacion.MaxLength = 200;
            cboMotivo.Items.AddRange(motivos.Cast<object>().ToArray());
            AcceptButton = null;
            CancelButton = btnCancelar;
            btnAceptar.Click += (s, e) => Aceptar();
            btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            Load += (s, e) => cboMotivo.Focus();
        }

        private void Aceptar()
        {
            if (cboMotivo.SelectedIndex < 0)
            {
                Ui.Aviso("Seleccione el motivo del rechazo.");
                cboMotivo.Focus();
                return;
            }
            if (Motivo == "Otro" && Observacion.Length == 0)
            {
                Ui.Aviso("Describa el motivo en la observación.");
                txtObservacion.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
