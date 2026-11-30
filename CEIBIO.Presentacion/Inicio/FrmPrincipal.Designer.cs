namespace CEIBIO.Presentacion.Inicio
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            pnlFranja = new Panel();
            pnlContenido = new Panel();
            lblPregunta = new Label();
            lblIndicacion = new Label();
            tlpRoles = new TableLayoutPanel();
            pnlAdmision = new Panel();
            pnlAdmisionBarra = new Panel();
            lblAdmisionTitulo = new Label();
            lblAdmisionTexto = new Label();
            pnlCajero = new Panel();
            pnlCajeroBarra = new Panel();
            lblCajeroTitulo = new Label();
            lblCajeroTexto = new Label();
            pnlTecnico = new Panel();
            pnlTecnicoBarra = new Panel();
            lblTecnicoTitulo = new Label();
            lblTecnicoTexto = new Label();
            pnlTecnologo = new Panel();
            pnlTecnologoBarra = new Panel();
            lblTecnologoTitulo = new Label();
            lblTecnologoTexto = new Label();
            pnlResponsable = new Panel();
            pnlResponsableBarra = new Panel();
            lblResponsableTitulo = new Label();
            lblResponsableTexto = new Label();
            pnlAdministrador = new Panel();
            pnlAdministradorBarra = new Panel();
            lblAdministradorTitulo = new Label();
            lblAdministradorTexto = new Label();
            pnlLineaPie = new Panel();
            pnlPie = new Panel();
            btnSalir = new Button();
            pnlEncabezado.SuspendLayout();
            pnlContenido.SuspendLayout();
            tlpRoles.SuspendLayout();
            pnlAdmision.SuspendLayout();
            pnlCajero.SuspendLayout();
            pnlTecnico.SuspendLayout();
            pnlTecnologo.SuspendLayout();
            pnlResponsable.SuspendLayout();
            pnlAdministrador.SuspendLayout();
            pnlPie.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1000, 90);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 18F);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(28, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Laboratorio Clínico CEIBIO S.A.C.";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.FromArgb(196, 216, 236);
            lblSubtitulo.Location = new Point(31, 54);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Sistema de gestión de análisis clínicos";
            // 
            // pnlFranja
            // 
            pnlFranja.BackColor = Color.FromArgb(0, 150, 136);
            pnlFranja.Dock = DockStyle.Top;
            pnlFranja.Location = new Point(0, 90);
            pnlFranja.Name = "pnlFranja";
            pnlFranja.Size = new Size(1000, 4);
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(243, 246, 249);
            pnlContenido.Controls.Add(tlpRoles);
            pnlContenido.Controls.Add(lblIndicacion);
            pnlContenido.Controls.Add(lblPregunta);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 94);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(22, 22, 22, 18);
            pnlContenido.Size = new Size(1000, 408);
            // 
            // lblPregunta
            // 
            lblPregunta.Dock = DockStyle.Top;
            lblPregunta.Font = new Font("Segoe UI Semibold", 13F);
            lblPregunta.ForeColor = Color.FromArgb(17, 37, 58);
            lblPregunta.Location = new Point(22, 22);
            lblPregunta.Name = "lblPregunta";
            lblPregunta.Padding = new Padding(8, 0, 0, 0);
            lblPregunta.Size = new Size(956, 36);
            lblPregunta.Text = "¿Con qué rol va a trabajar?";
            // 
            // lblIndicacion
            // 
            lblIndicacion.Dock = DockStyle.Top;
            lblIndicacion.ForeColor = Color.FromArgb(90, 100, 112);
            lblIndicacion.Location = new Point(22, 58);
            lblIndicacion.Name = "lblIndicacion";
            lblIndicacion.Padding = new Padding(9, 0, 0, 0);
            lblIndicacion.Size = new Size(956, 32);
            lblIndicacion.Text = "Seleccione su rol para ver las opciones que le corresponden.";
            // 
            // tlpRoles
            // 
            tlpRoles.ColumnCount = 3;
            tlpRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpRoles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpRoles.Controls.Add(pnlAdmision, 0, 0);
            tlpRoles.Controls.Add(pnlCajero, 1, 0);
            tlpRoles.Controls.Add(pnlTecnico, 2, 0);
            tlpRoles.Controls.Add(pnlTecnologo, 0, 1);
            tlpRoles.Controls.Add(pnlResponsable, 1, 1);
            tlpRoles.Controls.Add(pnlAdministrador, 2, 1);
            tlpRoles.Dock = DockStyle.Fill;
            tlpRoles.Location = new Point(22, 90);
            tlpRoles.Name = "tlpRoles";
            tlpRoles.RowCount = 2;
            tlpRoles.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRoles.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpRoles.Size = new Size(956, 300);
            // 
            // pnlAdmision
            // 
            pnlAdmision.BackColor = Color.White;
            pnlAdmision.BorderStyle = BorderStyle.FixedSingle;
            pnlAdmision.Controls.Add(lblAdmisionTexto);
            pnlAdmision.Controls.Add(lblAdmisionTitulo);
            pnlAdmision.Controls.Add(pnlAdmisionBarra);
            pnlAdmision.Cursor = Cursors.Hand;
            pnlAdmision.Dock = DockStyle.Fill;
            pnlAdmision.Margin = new Padding(8);
            pnlAdmision.Name = "pnlAdmision";
            pnlAdmision.TabIndex = 0;
            // 
            // pnlAdmisionBarra
            // 
            pnlAdmisionBarra.BackColor = Color.FromArgb(11, 61, 110);
            pnlAdmisionBarra.Dock = DockStyle.Left;
            pnlAdmisionBarra.Name = "pnlAdmisionBarra";
            pnlAdmisionBarra.Size = new Size(6, 132);
            // 
            // lblAdmisionTitulo
            // 
            lblAdmisionTitulo.Dock = DockStyle.Top;
            lblAdmisionTitulo.Font = new Font("Segoe UI Semibold", 12F);
            lblAdmisionTitulo.ForeColor = Color.FromArgb(17, 37, 58);
            lblAdmisionTitulo.Name = "lblAdmisionTitulo";
            lblAdmisionTitulo.Padding = new Padding(12, 14, 8, 0);
            lblAdmisionTitulo.Size = new Size(290, 46);
            lblAdmisionTitulo.Text = "Asesor de Admisión";
            // 
            // lblAdmisionTexto
            // 
            lblAdmisionTexto.Dock = DockStyle.Fill;
            lblAdmisionTexto.ForeColor = Color.FromArgb(90, 100, 112);
            lblAdmisionTexto.Name = "lblAdmisionTexto";
            lblAdmisionTexto.Padding = new Padding(13, 4, 10, 8);
            lblAdmisionTexto.Size = new Size(290, 86);
            lblAdmisionTexto.Text = "Registra pacientes y atenciones, programa visitas a domicilio y entrega los resultados.";
            // 
            // pnlCajero
            // 
            pnlCajero.BackColor = Color.White;
            pnlCajero.BorderStyle = BorderStyle.FixedSingle;
            pnlCajero.Controls.Add(lblCajeroTexto);
            pnlCajero.Controls.Add(lblCajeroTitulo);
            pnlCajero.Controls.Add(pnlCajeroBarra);
            pnlCajero.Cursor = Cursors.Hand;
            pnlCajero.Dock = DockStyle.Fill;
            pnlCajero.Margin = new Padding(8);
            pnlCajero.Name = "pnlCajero";
            pnlCajero.TabIndex = 1;
            // 
            // pnlCajeroBarra
            // 
            pnlCajeroBarra.BackColor = Color.FromArgb(0, 121, 107);
            pnlCajeroBarra.Dock = DockStyle.Left;
            pnlCajeroBarra.Name = "pnlCajeroBarra";
            pnlCajeroBarra.Size = new Size(6, 132);
            // 
            // lblCajeroTitulo
            // 
            lblCajeroTitulo.Dock = DockStyle.Top;
            lblCajeroTitulo.Font = new Font("Segoe UI Semibold", 12F);
            lblCajeroTitulo.ForeColor = Color.FromArgb(17, 37, 58);
            lblCajeroTitulo.Name = "lblCajeroTitulo";
            lblCajeroTitulo.Padding = new Padding(12, 14, 8, 0);
            lblCajeroTitulo.Size = new Size(290, 46);
            lblCajeroTitulo.Text = "Cajero";
            // 
            // lblCajeroTexto
            // 
            lblCajeroTexto.Dock = DockStyle.Fill;
            lblCajeroTexto.ForeColor = Color.FromArgb(90, 100, 112);
            lblCajeroTexto.Name = "lblCajeroTexto";
            lblCajeroTexto.Padding = new Padding(13, 4, 10, 8);
            lblCajeroTexto.Size = new Size(290, 86);
            lblCajeroTexto.Text = "Cobra las atenciones, emite las boletas con el turno y revisa la recaudación del día.";
            // 
            // pnlTecnico
            // 
            pnlTecnico.BackColor = Color.White;
            pnlTecnico.BorderStyle = BorderStyle.FixedSingle;
            pnlTecnico.Controls.Add(lblTecnicoTexto);
            pnlTecnico.Controls.Add(lblTecnicoTitulo);
            pnlTecnico.Controls.Add(pnlTecnicoBarra);
            pnlTecnico.Cursor = Cursors.Hand;
            pnlTecnico.Dock = DockStyle.Fill;
            pnlTecnico.Margin = new Padding(8);
            pnlTecnico.Name = "pnlTecnico";
            pnlTecnico.TabIndex = 2;
            // 
            // pnlTecnicoBarra
            // 
            pnlTecnicoBarra.BackColor = Color.FromArgb(198, 40, 40);
            pnlTecnicoBarra.Dock = DockStyle.Left;
            pnlTecnicoBarra.Name = "pnlTecnicoBarra";
            pnlTecnicoBarra.Size = new Size(6, 132);
            // 
            // lblTecnicoTitulo
            // 
            lblTecnicoTitulo.Dock = DockStyle.Top;
            lblTecnicoTitulo.Font = new Font("Segoe UI Semibold", 12F);
            lblTecnicoTitulo.ForeColor = Color.FromArgb(17, 37, 58);
            lblTecnicoTitulo.Name = "lblTecnicoTitulo";
            lblTecnicoTitulo.Padding = new Padding(12, 14, 8, 0);
            lblTecnicoTitulo.Size = new Size(290, 46);
            lblTecnicoTitulo.Text = "Técnico de Toma de Muestras";
            // 
            // lblTecnicoTexto
            // 
            lblTecnicoTexto.Dock = DockStyle.Fill;
            lblTecnicoTexto.ForeColor = Color.FromArgb(90, 100, 112);
            lblTecnicoTexto.Name = "lblTecnicoTexto";
            lblTecnicoTexto.Padding = new Padding(13, 4, 10, 8);
            lblTecnicoTexto.Size = new Size(290, 86);
            lblTecnicoTexto.Text = "Toma las muestras en la sede y en las visitas a domicilio.";
            // 
            // pnlTecnologo
            // 
            pnlTecnologo.BackColor = Color.White;
            pnlTecnologo.BorderStyle = BorderStyle.FixedSingle;
            pnlTecnologo.Controls.Add(lblTecnologoTexto);
            pnlTecnologo.Controls.Add(lblTecnologoTitulo);
            pnlTecnologo.Controls.Add(pnlTecnologoBarra);
            pnlTecnologo.Cursor = Cursors.Hand;
            pnlTecnologo.Dock = DockStyle.Fill;
            pnlTecnologo.Margin = new Padding(8);
            pnlTecnologo.Name = "pnlTecnologo";
            pnlTecnologo.TabIndex = 3;
            // 
            // pnlTecnologoBarra
            // 
            pnlTecnologoBarra.BackColor = Color.FromArgb(106, 27, 154);
            pnlTecnologoBarra.Dock = DockStyle.Left;
            pnlTecnologoBarra.Name = "pnlTecnologoBarra";
            pnlTecnologoBarra.Size = new Size(6, 132);
            // 
            // lblTecnologoTitulo
            // 
            lblTecnologoTitulo.Dock = DockStyle.Top;
            lblTecnologoTitulo.Font = new Font("Segoe UI Semibold", 12F);
            lblTecnologoTitulo.ForeColor = Color.FromArgb(17, 37, 58);
            lblTecnologoTitulo.Name = "lblTecnologoTitulo";
            lblTecnologoTitulo.Padding = new Padding(12, 14, 8, 0);
            lblTecnologoTitulo.Size = new Size(290, 46);
            lblTecnologoTitulo.Text = "Tecnólogo Médico";
            // 
            // lblTecnologoTexto
            // 
            lblTecnologoTexto.Dock = DockStyle.Fill;
            lblTecnologoTexto.ForeColor = Color.FromArgb(90, 100, 112);
            lblTecnologoTexto.Name = "lblTecnologoTexto";
            lblTecnologoTexto.Padding = new Padding(13, 4, 10, 8);
            lblTecnologoTexto.Size = new Size(290, 86);
            lblTecnologoTexto.Text = "Recibe las muestras en el laboratorio y registra los resultados de los análisis.";
            // 
            // pnlResponsable
            // 
            pnlResponsable.BackColor = Color.White;
            pnlResponsable.BorderStyle = BorderStyle.FixedSingle;
            pnlResponsable.Controls.Add(lblResponsableTexto);
            pnlResponsable.Controls.Add(lblResponsableTitulo);
            pnlResponsable.Controls.Add(pnlResponsableBarra);
            pnlResponsable.Cursor = Cursors.Hand;
            pnlResponsable.Dock = DockStyle.Fill;
            pnlResponsable.Margin = new Padding(8);
            pnlResponsable.Name = "pnlResponsable";
            pnlResponsable.TabIndex = 4;
            // 
            // pnlResponsableBarra
            // 
            pnlResponsableBarra.BackColor = Color.FromArgb(2, 119, 189);
            pnlResponsableBarra.Dock = DockStyle.Left;
            pnlResponsableBarra.Name = "pnlResponsableBarra";
            pnlResponsableBarra.Size = new Size(6, 132);
            // 
            // lblResponsableTitulo
            // 
            lblResponsableTitulo.Dock = DockStyle.Top;
            lblResponsableTitulo.Font = new Font("Segoe UI Semibold", 12F);
            lblResponsableTitulo.ForeColor = Color.FromArgb(17, 37, 58);
            lblResponsableTitulo.Name = "lblResponsableTitulo";
            lblResponsableTitulo.Padding = new Padding(12, 14, 8, 0);
            lblResponsableTitulo.Size = new Size(290, 46);
            lblResponsableTitulo.Text = "Responsable del Laboratorio";
            // 
            // lblResponsableTexto
            // 
            lblResponsableTexto.Dock = DockStyle.Fill;
            lblResponsableTexto.ForeColor = Color.FromArgb(90, 100, 112);
            lblResponsableTexto.Name = "lblResponsableTexto";
            lblResponsableTexto.Padding = new Padding(13, 4, 10, 8);
            lblResponsableTexto.Size = new Size(290, 86);
            lblResponsableTexto.Text = "Valida los resultados y genera los reportes para el paciente.";
            // 
            // pnlAdministrador
            // 
            pnlAdministrador.BackColor = Color.White;
            pnlAdministrador.BorderStyle = BorderStyle.FixedSingle;
            pnlAdministrador.Controls.Add(lblAdministradorTexto);
            pnlAdministrador.Controls.Add(lblAdministradorTitulo);
            pnlAdministrador.Controls.Add(pnlAdministradorBarra);
            pnlAdministrador.Cursor = Cursors.Hand;
            pnlAdministrador.Dock = DockStyle.Fill;
            pnlAdministrador.Margin = new Padding(8);
            pnlAdministrador.Name = "pnlAdministrador";
            pnlAdministrador.TabIndex = 5;
            // 
            // pnlAdministradorBarra
            // 
            pnlAdministradorBarra.BackColor = Color.FromArgb(69, 90, 100);
            pnlAdministradorBarra.Dock = DockStyle.Left;
            pnlAdministradorBarra.Name = "pnlAdministradorBarra";
            pnlAdministradorBarra.Size = new Size(6, 132);
            // 
            // lblAdministradorTitulo
            // 
            lblAdministradorTitulo.Dock = DockStyle.Top;
            lblAdministradorTitulo.Font = new Font("Segoe UI Semibold", 12F);
            lblAdministradorTitulo.ForeColor = Color.FromArgb(17, 37, 58);
            lblAdministradorTitulo.Name = "lblAdministradorTitulo";
            lblAdministradorTitulo.Padding = new Padding(12, 14, 8, 0);
            lblAdministradorTitulo.Size = new Size(290, 46);
            lblAdministradorTitulo.Text = "Administrador del Sistema";
            // 
            // lblAdministradorTexto
            // 
            lblAdministradorTexto.Dock = DockStyle.Fill;
            lblAdministradorTexto.ForeColor = Color.FromArgb(90, 100, 112);
            lblAdministradorTexto.Name = "lblAdministradorTexto";
            lblAdministradorTexto.Padding = new Padding(13, 4, 10, 8);
            lblAdministradorTexto.Size = new Size(290, 86);
            lblAdministradorTexto.Text = "Mantiene los exámenes, parámetros, tubos, convenios, medios de pago y equipos.";
            // 
            // pnlLineaPie
            // 
            pnlLineaPie.BackColor = Color.FromArgb(214, 220, 226);
            pnlLineaPie.Dock = DockStyle.Bottom;
            pnlLineaPie.Name = "pnlLineaPie";
            pnlLineaPie.Size = new Size(1000, 1);
            // 
            // pnlPie
            // 
            pnlPie.BackColor = Color.White;
            pnlPie.Controls.Add(btnSalir);
            pnlPie.Dock = DockStyle.Bottom;
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(1000, 60);
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSalir.BackColor = Color.FromArgb(229, 231, 235);
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.ForeColor = Color.FromArgb(17, 37, 58);
            btnSalir.Location = new Point(850, 12);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(120, 36);
            btnSalir.TabIndex = 10;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(1000, 563);
            Controls.Add(pnlContenido);
            Controls.Add(pnlLineaPie);
            Controls.Add(pnlPie);
            Controls.Add(pnlFranja);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CEIBIO - Laboratorio Clínico";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlContenido.ResumeLayout(false);
            tlpRoles.ResumeLayout(false);
            pnlAdmision.ResumeLayout(false);
            pnlCajero.ResumeLayout(false);
            pnlTecnico.ResumeLayout(false);
            pnlTecnologo.ResumeLayout(false);
            pnlResponsable.ResumeLayout(false);
            pnlAdministrador.ResumeLayout(false);
            pnlPie.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlFranja;
        private Panel pnlContenido;
        private Label lblPregunta;
        private Label lblIndicacion;
        private TableLayoutPanel tlpRoles;
        private Panel pnlAdmision;
        private Panel pnlAdmisionBarra;
        private Label lblAdmisionTitulo;
        private Label lblAdmisionTexto;
        private Panel pnlCajero;
        private Panel pnlCajeroBarra;
        private Label lblCajeroTitulo;
        private Label lblCajeroTexto;
        private Panel pnlTecnico;
        private Panel pnlTecnicoBarra;
        private Label lblTecnicoTitulo;
        private Label lblTecnicoTexto;
        private Panel pnlTecnologo;
        private Panel pnlTecnologoBarra;
        private Label lblTecnologoTitulo;
        private Label lblTecnologoTexto;
        private Panel pnlResponsable;
        private Panel pnlResponsableBarra;
        private Label lblResponsableTitulo;
        private Label lblResponsableTexto;
        private Panel pnlAdministrador;
        private Panel pnlAdministradorBarra;
        private Label lblAdministradorTitulo;
        private Label lblAdministradorTexto;
        private Panel pnlLineaPie;
        private Panel pnlPie;
        private Button btnSalir;
    }
}
