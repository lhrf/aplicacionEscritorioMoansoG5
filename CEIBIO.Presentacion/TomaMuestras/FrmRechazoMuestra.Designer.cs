namespace CEIBIO.Presentacion.TomaMuestras
{
    partial class FrmRechazoMuestra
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
            flpBotones = new FlowLayoutPanel();
            grpRechazo = new GroupBox();
            lblMuestraEtiqueta = new Label();
            txtMuestra = new TextBox();
            lblMotivoEtiqueta = new Label();
            cboMotivo = new ComboBox();
            lblObservacionEtiqueta = new Label();
            txtObservacion = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpRechazo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(560, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Rechazo de muestra";
            // 
            // grpRechazo
            // 
            grpRechazo.Font = new Font("Segoe UI", 10F);
            grpRechazo.ForeColor = Color.FromArgb(11, 61, 110);
            grpRechazo.Location = new Point(20, 64);
            grpRechazo.Name = "grpRechazo";
            grpRechazo.Text = "Datos del rechazo";
            grpRechazo.Padding = new Padding(10, 6, 10, 10);
            grpRechazo.Size = new Size(520, 208);
            // 
            // lblMuestraEtiqueta
            // 
            lblMuestraEtiqueta.AutoSize = true;
            lblMuestraEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMuestraEtiqueta.Location = new Point(15, 34);
            lblMuestraEtiqueta.Name = "lblMuestraEtiqueta";
            lblMuestraEtiqueta.Text = "Muestra";
            grpRechazo.Controls.Add(lblMuestraEtiqueta);
            // 
            // txtMuestra
            // 
            txtMuestra.BorderStyle = BorderStyle.FixedSingle;
            txtMuestra.Location = new Point(125, 30);
            txtMuestra.Name = "txtMuestra";
            txtMuestra.Size = new Size(370, 30);
            txtMuestra.ReadOnly = true;
            txtMuestra.BackColor = Color.FromArgb(243, 244, 246);
            txtMuestra.TabStop = false;
            grpRechazo.Controls.Add(txtMuestra);
            // 
            // lblMotivoEtiqueta
            // 
            lblMotivoEtiqueta.AutoSize = true;
            lblMotivoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMotivoEtiqueta.Location = new Point(15, 74);
            lblMotivoEtiqueta.Name = "lblMotivoEtiqueta";
            lblMotivoEtiqueta.Text = "Motivo";
            grpRechazo.Controls.Add(lblMotivoEtiqueta);
            // 
            // cboMotivo
            // 
            cboMotivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMotivo.FormattingEnabled = true;
            cboMotivo.Location = new Point(125, 70);
            cboMotivo.Name = "cboMotivo";
            cboMotivo.Size = new Size(370, 31);
            grpRechazo.Controls.Add(cboMotivo);
            // 
            // lblObservacionEtiqueta
            // 
            lblObservacionEtiqueta.AutoSize = true;
            lblObservacionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblObservacionEtiqueta.Location = new Point(15, 114);
            lblObservacionEtiqueta.Name = "lblObservacionEtiqueta";
            lblObservacionEtiqueta.Text = "Observación";
            grpRechazo.Controls.Add(lblObservacionEtiqueta);
            // 
            // txtObservacion
            // 
            txtObservacion.BorderStyle = BorderStyle.FixedSingle;
            txtObservacion.Location = new Point(125, 110);
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Multiline = true;
            txtObservacion.ScrollBars = ScrollBars.Vertical;
            txtObservacion.Size = new Size(370, 80);
            grpRechazo.Controls.Add(txtObservacion);
            // 
            // btnAceptar
            // 
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(160, 36);
            btnAceptar.Text = "Registrar rechazo";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Margin = new Padding(6, 0, 0, 0);
            btnAceptar.BackColor = Color.FromArgb(180, 35, 24);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
            // 
            // btnCancelar
            // 
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(110, 36);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Margin = new Padding(6, 0, 0, 0);
            btnCancelar.BackColor = Color.FromArgb(229, 231, 235);
            btnCancelar.ForeColor = Color.FromArgb(31, 35, 40);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            // 
            // flpBotones
            // 
            flpBotones.BackColor = Color.White;
            flpBotones.Controls.Add(btnCancelar);
            flpBotones.Controls.Add(btnAceptar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(560, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmRechazoMuestra
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(560, 348);
            Controls.Add(grpRechazo);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRechazoMuestra";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Rechazo de muestra";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpRechazo.ResumeLayout(false);
            grpRechazo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpRechazo;
        private Label lblMuestraEtiqueta;
        private TextBox txtMuestra;
        private Label lblMotivoEtiqueta;
        private ComboBox cboMotivo;
        private Label lblObservacionEtiqueta;
        private TextBox txtObservacion;
        private Button btnAceptar;
        private Button btnCancelar;
    }
}
