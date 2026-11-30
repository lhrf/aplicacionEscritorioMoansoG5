namespace CEIBIO.Presentacion.TomaMuestras
{
    partial class FrmTomaMuestraDomicilio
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
            grpBuscar = new GroupBox();
            lblBuscarEtiqueta = new Label();
            txtBuscar = new TextBox();
            grpVisitas = new GroupBox();
            dgvVisitas = new DataGridView();
            DataGridViewCellStyle estiloVisitas = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaVisitas = new DataGridViewCellStyle();
            colAtencion = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDireccion = new DataGridViewTextBoxColumn();
            colReferencia = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            grpMuestra = new GroupBox();
            lblCodigoEtiqueta = new Label();
            txtCodigo = new TextBox();
            lblEstadoEtiqueta = new Label();
            txtEstado = new TextBox();
            lblPacienteEtiqueta = new Label();
            txtPaciente = new TextBox();
            lblHoraEtiqueta = new Label();
            dtpHora = new DateTimePicker();
            grpTubos = new GroupBox();
            dgvTubos = new DataGridView();
            DataGridViewCellStyle estiloTubos = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaTubos = new DataGridViewCellStyle();
            colTubo = new DataGridViewTextBoxColumn();
            colTapa = new DataGridViewTextBoxColumn();
            colTuboExamenes = new DataGridViewTextBoxColumn();
            btnIniciar = new Button();
            btnEtiquetas = new Button();
            btnRechazar = new Button();
            btnConfirmar = new Button();
            btnNoRealizada = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpVisitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).BeginInit();
            grpMuestra.SuspendLayout();
            grpTubos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTubos).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1140, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Toma de muestras a domicilio";
            // 
            // grpBuscar
            // 
            grpBuscar.Font = new Font("Segoe UI", 10F);
            grpBuscar.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscar.Location = new Point(20, 64);
            grpBuscar.Name = "grpBuscar";
            grpBuscar.Text = "Buscar en la lista";
            grpBuscar.Padding = new Padding(10, 6, 10, 10);
            grpBuscar.Size = new Size(1100, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "DNI, paciente o dirección";
            grpBuscar.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(194, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(340, 30);
            txtBuscar.MaxLength = 60;
            grpBuscar.Controls.Add(txtBuscar);
            // 
            // grpVisitas
            // 
            grpVisitas.Font = new Font("Segoe UI", 10F);
            grpVisitas.ForeColor = Color.FromArgb(11, 61, 110);
            grpVisitas.Location = new Point(20, 154);
            grpVisitas.Name = "grpVisitas";
            grpVisitas.Text = "Visitas programadas hasta hoy";
            grpVisitas.Padding = new Padding(10, 6, 10, 10);
            grpVisitas.Size = new Size(1100, 190);
            grpVisitas.Controls.Add(dgvVisitas);
            // 
            // colAtencion
            // 
            colAtencion.HeaderText = "Atención";
            colAtencion.Name = "colAtencion";
            colAtencion.FillWeight = 55F;
            colAtencion.MinimumWidth = 81;
            colAtencion.ReadOnly = true;
            colAtencion.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaciente
            // 
            colPaciente.HeaderText = "Paciente";
            colPaciente.Name = "colPaciente";
            colPaciente.FillWeight = 120F;
            colPaciente.MinimumWidth = 80;
            colPaciente.ReadOnly = true;
            colPaciente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDireccion
            // 
            colDireccion.HeaderText = "Dirección";
            colDireccion.Name = "colDireccion";
            colDireccion.FillWeight = 130F;
            colDireccion.MinimumWidth = 85;
            colDireccion.ReadOnly = true;
            colDireccion.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colReferencia
            // 
            colReferencia.HeaderText = "Referencia";
            colReferencia.Name = "colReferencia";
            colReferencia.FillWeight = 90F;
            colReferencia.MinimumWidth = 93;
            colReferencia.ReadOnly = true;
            colReferencia.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTelefono
            // 
            colTelefono.HeaderText = "Teléfono";
            colTelefono.Name = "colTelefono";
            colTelefono.FillWeight = 55F;
            colTelefono.MinimumWidth = 80;
            colTelefono.ReadOnly = true;
            colTelefono.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.FillWeight = 55F;
            colFecha.MinimumWidth = 62;
            colFecha.ReadOnly = true;
            colFecha.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colExamenes
            // 
            colExamenes.HeaderText = "Exámenes";
            colExamenes.Name = "colExamenes";
            colExamenes.FillWeight = 150F;
            colExamenes.MinimumWidth = 91;
            colExamenes.ReadOnly = true;
            colExamenes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvVisitas
            // 
            estiloVisitas.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloVisitas.BackColor = Color.FromArgb(11, 61, 110);
            estiloVisitas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloVisitas.ForeColor = Color.White;
            estiloVisitas.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloVisitas.SelectionForeColor = Color.White;
            estiloVisitas.WrapMode = DataGridViewTriState.False;
            estiloVisitas.Padding = new Padding(4, 0, 4, 0);
            alternaVisitas.BackColor = Color.FromArgb(246, 249, 252);
            dgvVisitas.AllowUserToAddRows = false;
            dgvVisitas.AllowUserToDeleteRows = false;
            dgvVisitas.AllowUserToResizeRows = false;
            dgvVisitas.AlternatingRowsDefaultCellStyle = alternaVisitas;
            dgvVisitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVisitas.BackgroundColor = Color.White;
            dgvVisitas.BorderStyle = BorderStyle.None;
            dgvVisitas.ColumnHeadersDefaultCellStyle = estiloVisitas;
            dgvVisitas.ColumnHeadersHeight = 34;
            dgvVisitas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVisitas.Columns.AddRange(new DataGridViewColumn[] { colAtencion, colPaciente, colDireccion, colReferencia, colTelefono, colFecha, colExamenes });
            dgvVisitas.Dock = DockStyle.Fill;
            dgvVisitas.EnableHeadersVisualStyles = false;
            dgvVisitas.Font = new Font("Segoe UI", 9.5F);
            dgvVisitas.ForeColor = Color.FromArgb(31, 35, 40);
            dgvVisitas.MultiSelect = false;
            dgvVisitas.Name = "dgvVisitas";
            dgvVisitas.ReadOnly = true;
            dgvVisitas.RowHeadersVisible = false;
            dgvVisitas.RowTemplate.Height = 30;
            dgvVisitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVisitas.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpMuestra
            // 
            grpMuestra.Font = new Font("Segoe UI", 10F);
            grpMuestra.ForeColor = Color.FromArgb(11, 61, 110);
            grpMuestra.Location = new Point(20, 356);
            grpMuestra.Name = "grpMuestra";
            grpMuestra.Text = "Muestra";
            grpMuestra.Padding = new Padding(10, 6, 10, 10);
            grpMuestra.Size = new Size(1100, 118);
            // 
            // lblCodigoEtiqueta
            // 
            lblCodigoEtiqueta.AutoSize = true;
            lblCodigoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblCodigoEtiqueta.Location = new Point(15, 34);
            lblCodigoEtiqueta.Name = "lblCodigoEtiqueta";
            lblCodigoEtiqueta.Text = "Código";
            grpMuestra.Controls.Add(lblCodigoEtiqueta);
            // 
            // txtCodigo
            // 
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Location = new Point(87, 30);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(180, 30);
            txtCodigo.ReadOnly = true;
            txtCodigo.BackColor = Color.FromArgb(243, 244, 246);
            txtCodigo.TabStop = false;
            grpMuestra.Controls.Add(txtCodigo);
            // 
            // lblEstadoEtiqueta
            // 
            lblEstadoEtiqueta.AutoSize = true;
            lblEstadoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblEstadoEtiqueta.Location = new Point(550, 34);
            lblEstadoEtiqueta.Name = "lblEstadoEtiqueta";
            lblEstadoEtiqueta.Text = "Estado";
            grpMuestra.Controls.Add(lblEstadoEtiqueta);
            // 
            // txtEstado
            // 
            txtEstado.BorderStyle = BorderStyle.FixedSingle;
            txtEstado.Location = new Point(689, 30);
            txtEstado.Name = "txtEstado";
            txtEstado.Size = new Size(180, 30);
            txtEstado.ReadOnly = true;
            txtEstado.BackColor = Color.FromArgb(243, 244, 246);
            txtEstado.TabStop = false;
            grpMuestra.Controls.Add(txtEstado);
            // 
            // lblPacienteEtiqueta
            // 
            lblPacienteEtiqueta.AutoSize = true;
            lblPacienteEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblPacienteEtiqueta.Location = new Point(15, 74);
            lblPacienteEtiqueta.Name = "lblPacienteEtiqueta";
            lblPacienteEtiqueta.Text = "Paciente";
            grpMuestra.Controls.Add(lblPacienteEtiqueta);
            // 
            // txtPaciente
            // 
            txtPaciente.BorderStyle = BorderStyle.FixedSingle;
            txtPaciente.Location = new Point(87, 70);
            txtPaciente.Name = "txtPaciente";
            txtPaciente.Size = new Size(453, 30);
            txtPaciente.ReadOnly = true;
            txtPaciente.BackColor = Color.FromArgb(243, 244, 246);
            txtPaciente.TabStop = false;
            grpMuestra.Controls.Add(txtPaciente);
            // 
            // lblHoraEtiqueta
            // 
            lblHoraEtiqueta.AutoSize = true;
            lblHoraEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblHoraEtiqueta.Location = new Point(550, 74);
            lblHoraEtiqueta.Name = "lblHoraEtiqueta";
            lblHoraEtiqueta.Text = "Hora de extracción";
            grpMuestra.Controls.Add(lblHoraEtiqueta);
            // 
            // dtpHora
            // 
            dtpHora.Location = new Point(689, 70);
            dtpHora.Name = "dtpHora";
            dtpHora.Size = new Size(150, 30);
            dtpHora.Format = DateTimePickerFormat.Custom;
            dtpHora.CustomFormat = "HH:mm";
            dtpHora.ShowUpDown = true;
            grpMuestra.Controls.Add(dtpHora);
            // 
            // grpTubos
            // 
            grpTubos.Font = new Font("Segoe UI", 10F);
            grpTubos.ForeColor = Color.FromArgb(11, 61, 110);
            grpTubos.Location = new Point(20, 486);
            grpTubos.Name = "grpTubos";
            grpTubos.Text = "Tubos a extraer";
            grpTubos.Padding = new Padding(10, 6, 10, 10);
            grpTubos.Size = new Size(1100, 150);
            grpTubos.Controls.Add(dgvTubos);
            // 
            // colTubo
            // 
            colTubo.HeaderText = "Tubo o recipiente";
            colTubo.Name = "colTubo";
            colTubo.FillWeight = 90F;
            colTubo.MinimumWidth = 137;
            colTubo.ReadOnly = true;
            colTubo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTapa
            // 
            colTapa.HeaderText = "Tapa";
            colTapa.Name = "colTapa";
            colTapa.FillWeight = 50F;
            colTapa.MinimumWidth = 55;
            colTapa.ReadOnly = true;
            colTapa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTuboExamenes
            // 
            colTuboExamenes.HeaderText = "Exámenes";
            colTuboExamenes.Name = "colTuboExamenes";
            colTuboExamenes.FillWeight = 200F;
            colTuboExamenes.MinimumWidth = 91;
            colTuboExamenes.ReadOnly = true;
            colTuboExamenes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvTubos
            // 
            estiloTubos.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloTubos.BackColor = Color.FromArgb(11, 61, 110);
            estiloTubos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloTubos.ForeColor = Color.White;
            estiloTubos.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloTubos.SelectionForeColor = Color.White;
            estiloTubos.WrapMode = DataGridViewTriState.False;
            estiloTubos.Padding = new Padding(4, 0, 4, 0);
            alternaTubos.BackColor = Color.FromArgb(246, 249, 252);
            dgvTubos.AllowUserToAddRows = false;
            dgvTubos.AllowUserToDeleteRows = false;
            dgvTubos.AllowUserToResizeRows = false;
            dgvTubos.AlternatingRowsDefaultCellStyle = alternaTubos;
            dgvTubos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTubos.BackgroundColor = Color.White;
            dgvTubos.BorderStyle = BorderStyle.None;
            dgvTubos.ColumnHeadersDefaultCellStyle = estiloTubos;
            dgvTubos.ColumnHeadersHeight = 34;
            dgvTubos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTubos.Columns.AddRange(new DataGridViewColumn[] { colTubo, colTapa, colTuboExamenes });
            dgvTubos.Dock = DockStyle.Fill;
            dgvTubos.EnableHeadersVisualStyles = false;
            dgvTubos.Font = new Font("Segoe UI", 9.5F);
            dgvTubos.ForeColor = Color.FromArgb(31, 35, 40);
            dgvTubos.MultiSelect = false;
            dgvTubos.Name = "dgvTubos";
            dgvTubos.ReadOnly = true;
            dgvTubos.RowHeadersVisible = false;
            dgvTubos.RowTemplate.Height = 30;
            dgvTubos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTubos.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // btnIniciar
            // 
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(130, 36);
            btnIniciar.Text = "Iniciar toma";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Margin = new Padding(6, 0, 0, 0);
            btnIniciar.BackColor = Color.FromArgb(11, 61, 110);
            btnIniciar.ForeColor = Color.White;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnEtiquetas
            // 
            btnEtiquetas.Cursor = Cursors.Hand;
            btnEtiquetas.FlatStyle = FlatStyle.Flat;
            btnEtiquetas.Name = "btnEtiquetas";
            btnEtiquetas.Size = new Size(160, 36);
            btnEtiquetas.Text = "Imprimir etiquetas";
            btnEtiquetas.UseVisualStyleBackColor = false;
            btnEtiquetas.Margin = new Padding(6, 0, 0, 0);
            btnEtiquetas.BackColor = Color.White;
            btnEtiquetas.ForeColor = Color.FromArgb(11, 61, 110);
            btnEtiquetas.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnEtiquetas.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnRechazar
            // 
            btnRechazar.Cursor = Cursors.Hand;
            btnRechazar.FlatStyle = FlatStyle.Flat;
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(160, 36);
            btnRechazar.Text = "Registrar rechazo";
            btnRechazar.UseVisualStyleBackColor = false;
            btnRechazar.Margin = new Padding(6, 0, 0, 0);
            btnRechazar.BackColor = Color.FromArgb(180, 35, 24);
            btnRechazar.ForeColor = Color.White;
            btnRechazar.FlatAppearance.BorderSize = 0;
            btnRechazar.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
            // 
            // btnConfirmar
            // 
            btnConfirmar.Cursor = Cursors.Hand;
            btnConfirmar.FlatStyle = FlatStyle.Flat;
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(150, 36);
            btnConfirmar.Text = "Confirmar toma";
            btnConfirmar.UseVisualStyleBackColor = false;
            btnConfirmar.Margin = new Padding(6, 0, 0, 0);
            btnConfirmar.BackColor = Color.FromArgb(11, 61, 110);
            btnConfirmar.ForeColor = Color.White;
            btnConfirmar.FlatAppearance.BorderSize = 0;
            btnConfirmar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnNoRealizada
            // 
            btnNoRealizada.Cursor = Cursors.Hand;
            btnNoRealizada.FlatStyle = FlatStyle.Flat;
            btnNoRealizada.Name = "btnNoRealizada";
            btnNoRealizada.Size = new Size(170, 36);
            btnNoRealizada.Text = "Visita no realizada";
            btnNoRealizada.UseVisualStyleBackColor = false;
            btnNoRealizada.Margin = new Padding(6, 0, 0, 0);
            btnNoRealizada.BackColor = Color.FromArgb(180, 35, 24);
            btnNoRealizada.ForeColor = Color.White;
            btnNoRealizada.FlatAppearance.BorderSize = 0;
            btnNoRealizada.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
            // 
            // btnActualizar
            // 
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 36);
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Margin = new Padding(6, 0, 0, 0);
            btnActualizar.BackColor = Color.White;
            btnActualizar.ForeColor = Color.FromArgb(11, 61, 110);
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnActualizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnCerrar
            // 
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(110, 36);
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Margin = new Padding(6, 0, 0, 0);
            btnCerrar.BackColor = Color.FromArgb(229, 231, 235);
            btnCerrar.ForeColor = Color.FromArgb(31, 35, 40);
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            // 
            // flpBotones
            // 
            flpBotones.BackColor = Color.White;
            flpBotones.Controls.Add(btnCerrar);
            flpBotones.Controls.Add(btnActualizar);
            flpBotones.Controls.Add(btnNoRealizada);
            flpBotones.Controls.Add(btnConfirmar);
            flpBotones.Controls.Add(btnRechazar);
            flpBotones.Controls.Add(btnEtiquetas);
            flpBotones.Controls.Add(btnIniciar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1140, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmTomaMuestraDomicilio
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1140, 712);
            Controls.Add(grpTubos);
            Controls.Add(grpMuestra);
            Controls.Add(grpVisitas);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTomaMuestraDomicilio";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Toma de muestras a domicilio";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpVisitas.ResumeLayout(false);
            grpVisitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).EndInit();
            grpMuestra.ResumeLayout(false);
            grpMuestra.PerformLayout();
            grpTubos.ResumeLayout(false);
            grpTubos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTubos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpBuscar;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private GroupBox grpVisitas;
        private DataGridView dgvVisitas;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDireccion;
        private DataGridViewTextBoxColumn colReferencia;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colExamenes;
        private GroupBox grpMuestra;
        private Label lblCodigoEtiqueta;
        private TextBox txtCodigo;
        private Label lblEstadoEtiqueta;
        private TextBox txtEstado;
        private Label lblPacienteEtiqueta;
        private TextBox txtPaciente;
        private Label lblHoraEtiqueta;
        private DateTimePicker dtpHora;
        private GroupBox grpTubos;
        private DataGridView dgvTubos;
        private DataGridViewTextBoxColumn colTubo;
        private DataGridViewTextBoxColumn colTapa;
        private DataGridViewTextBoxColumn colTuboExamenes;
        private Button btnIniciar;
        private Button btnEtiquetas;
        private Button btnRechazar;
        private Button btnConfirmar;
        private Button btnNoRealizada;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}
