namespace CEIBIO.Presentacion.Inicio
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
            Ui.Preparar(this);
            Tarjeta.Activar(pnlAdmision, () => Abrir(FrmMenuRol.Admision));
            Tarjeta.Activar(pnlCajero, () => Abrir(FrmMenuRol.Cajero));
            Tarjeta.Activar(pnlTecnico, () => Abrir(FrmMenuRol.Tecnico));
            Tarjeta.Activar(pnlTecnologo, () => Abrir(FrmMenuRol.Tecnologo));
            Tarjeta.Activar(pnlResponsable, () => Abrir(FrmMenuRol.Responsable));
            Tarjeta.Activar(pnlAdministrador, () => Abrir(FrmMenuRol.Administrador));
            btnSalir.Click += (s, e) => Close();
            FormClosing += FrmPrincipal_FormClosing;
        }

        private void Abrir(string rol)
        {
            using var menu = new FrmMenuRol(rol);
            Hide();
            menu.ShowDialog();
            Show();
            Activate();
        }

        private void FrmPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !Ui.Confirmar("¿Desea salir del sistema CEIBIO?"))
                e.Cancel = true;
        }
    }
}
