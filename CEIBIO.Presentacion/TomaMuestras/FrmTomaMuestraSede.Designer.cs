namespace CEIBIO.Presentacion.TomaMuestras
{
    partial class FrmTomaMuestraSede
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
            grpCola = new GroupBox();
            dgvCola = new DataGridView();
            DataGridViewCellStyle estiloCola = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaCola = new DataGridViewCellStyle();
            colTurno = new DataGridViewTextBoxColumn();
            colAtencion = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDni = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            colAyuno = new DataGridViewTextBoxColumn();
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
            btnActualizar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpCola.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCola).BeginInit();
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
            pnlEncabezado.Size = new Size(1060, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Toma de muestras en sede";
            // 
            // grpBuscar
            // 
            grpBuscar.Font = new Font("Segoe UI", 10F);
            grpBuscar.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscar.Location = new Point(20, 64);
            grpBuscar.Name = "grpBuscar";
            grpBuscar.Text = "Buscar en la lista";
            grpBuscar.Padding = new Padding(10, 6, 10, 10);
            grpBuscar.Size = new Size(1020, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "DNI, paciente o turno";
            grpBuscar.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(169, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(340, 30);
            txtBuscar.MaxLength = 60;
            grpBuscar.Controls.Add(txtBuscar);
            // 
            // grpCola
            // 
            grpCola.Font = new Font("Segoe UI", 10F);
            grpCola.ForeColor = Color.FromArgb(11, 61, 110);
            grpCola.Location = new Point(20, 154);
            grpCola.Name = "grpCola";
            grpCola.Text = "Pacientes en espera";
            grpCola.Padding = new Padding(10, 6, 10, 10);
            grpCola.Size = new Size(1020, 190);
            grpCola.Controls.Add(dgvCola);
            // 
            // colTurno
            // 
            colTurno.HeaderText = "Turno";
            colTurno.Name = "colTurno";
            colTurno.FillWeight = 35F;
            colTurno.MinimumWidth = 61;
            colTurno.ReadOnly = true;
            colTurno.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            colPaciente.FillWeight = 130F;
            colPaciente.MinimumWidth = 80;
            colPaciente.ReadOnly = true;
            colPaciente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDni
            // 
            colDni.HeaderText = "DNI";
            colDni.Name = "colDni";
            colDni.FillWeight = 50F;
            colDni.MinimumWidth = 47;
            colDni.ReadOnly = true;
            colDni.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colExamenes
            // 
            colExamenes.HeaderText = "Exámenes";
            colExamenes.Name = "colExamenes";
            colExamenes.FillWeight = 170F;
            colExamenes.MinimumWidth = 91;
            colExamenes.ReadOnly = true;
            colExamenes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAyuno
            // 
            colAyuno.HeaderText = "Ayuno";
            colAyuno.Name = "colAyuno";
            colAyuno.FillWeight = 40F;
            colAyuno.MinimumWidth = 65;
            colAyuno.ReadOnly = true;
            colAyuno.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvCola
            // 
            estiloCola.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloCola.BackColor = Color.FromArgb(11, 61, 110);
            estiloCola.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloCola.ForeColor = Color.White;
            estiloCola.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloCola.SelectionForeColor = Color.White;
            estiloCola.WrapMode = DataGridViewTriState.False;
            estiloCola.Padding = new Padding(4, 0, 4, 0);
            alternaCola.BackColor = Color.FromArgb(246, 249, 252);
            dgvCola.AllowUserToAddRows = false;
            dgvCola.AllowUserToDeleteRows = false;
            dgvCola.AllowUserToResizeRows = false;
            dgvCola.AlternatingRowsDefaultCellStyle = alternaCola;
            dgvCola.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCola.BackgroundColor = Color.White;
            dgvCola.BorderStyle = BorderStyle.None;
            dgvCola.ColumnHeadersDefaultCellStyle = estiloCola;
            dgvCola.ColumnHeadersHeight = 34;
            dgvCola.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCola.Columns.AddRange(new DataGridViewColumn[] { colTurno, colAtencion, colPaciente, colDni, colExamenes, colAyuno });
            dgvCola.Dock = DockStyle.Fill;
            dgvCola.EnableHeadersVisualStyles = false;
            dgvCola.Font = new Font("Segoe UI", 9.5F);
            dgvCola.ForeColor = Color.FromArgb(31, 35, 40);
            dgvCola.MultiSelect = false;
            dgvCola.Name = "dgvCola";
            dgvCola.ReadOnly = true;
            dgvCola.RowHeadersVisible = false;
            dgvCola.RowTemplate.Height = 30;
            dgvCola.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCola.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpMuestra
            // 
            grpMuestra.Font = new Font("Segoe UI", 10F);
            grpMuestra.ForeColor = Color.FromArgb(11, 61, 110);
            grpMuestra.Location = new Point(20, 356);
            grpMuestra.Name = "grpMuestra";
            grpMuestra.Text = "Muestra";
            grpMuestra.Padding = new Padding(10, 6, 10, 10);
            grpMuestra.Size = new Size(1020, 118);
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
            lblEstadoEtiqueta.Location = new Point(510, 34);
            lblEstadoEtiqueta.Name = "lblEstadoEtiqueta";
            lblEstadoEtiqueta.Text = "Estado";
            grpMuestra.Controls.Add(lblEstadoEtiqueta);
            // 
            // txtEstado
            // 
            txtEstado.BorderStyle = BorderStyle.FixedSingle;
            txtEstado.Location = new Point(649, 30);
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
            txtPaciente.Size = new Size(413, 30);
            txtPaciente.ReadOnly = true;
            txtPaciente.BackColor = Color.FromArgb(243, 244, 246);
            txtPaciente.TabStop = false;
            grpMuestra.Controls.Add(txtPaciente);
            // 
            // lblHoraEtiqueta
            // 
            lblHoraEtiqueta.AutoSize = true;
            lblHoraEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblHoraEtiqueta.Location = new Point(510, 74);
            lblHoraEtiqueta.Name = "lblHoraEtiqueta";
            lblHoraEtiqueta.Text = "Hora de extracción";
            grpMuestra.Controls.Add(lblHoraEtiqueta);
            // 
            // dtpHora
            // 
            dtpHora.Location = new Point(649, 70);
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
            grpTubos.Size = new Size(1020, 150);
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
            flpBotones.Controls.Add(btnConfirmar);
            flpBotones.Controls.Add(btnRechazar);
            flpBotones.Controls.Add(btnEtiquetas);
            flpBotones.Controls.Add(btnIniciar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1060, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmTomaMuestraSede
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1060, 712);
            Controls.Add(grpTubos);
            Controls.Add(grpMuestra);
            Controls.Add(grpCola);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTomaMuestraSede";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Toma de muestras en sede";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpCola.ResumeLayout(false);
            grpCola.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCola).EndInit();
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
        private GroupBox grpCola;
        private DataGridView dgvCola;
        private DataGridViewTextBoxColumn colTurno;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colExamenes;
        private DataGridViewTextBoxColumn colAyuno;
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
        private Button btnActualizar;
        private Button btnCerrar;
    }
}
