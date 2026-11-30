namespace CEIBIO.Presentacion.Laboratorio
{
    partial class FrmRecibirMuestra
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
            btnBuscar = new Button();
            grpPorRecibir = new GroupBox();
            dgvPorRecibir = new DataGridView();
            DataGridViewCellStyle estiloPorRecibir = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaPorRecibir = new DataGridViewCellStyle();
            colCodigo = new DataGridViewTextBoxColumn();
            colAtencion = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colModalidad = new DataGridViewTextBoxColumn();
            colExtraccion = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            grpTubos = new GroupBox();
            dgvTubos = new DataGridView();
            DataGridViewCellStyle estiloTubos = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaTubos = new DataGridViewCellStyle();
            colTubo = new DataGridViewTextBoxColumn();
            colTapa = new DataGridViewTextBoxColumn();
            colCentrifugacion = new DataGridViewTextBoxColumn();
            grpRecepcion = new GroupBox();
            lblMuestraEtiqueta = new Label();
            txtMuestra = new TextBox();
            lblConservacionEtiqueta = new Label();
            cboConservacion = new ComboBox();
            lblMinutosEtiqueta = new Label();
            nudMinutos = new NumericUpDown();
            btnRecibir = new Button();
            btnRechazar = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpPorRecibir.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPorRecibir).BeginInit();
            grpTubos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTubos).BeginInit();
            grpRecepcion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutos).BeginInit();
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
            lblTitulo.Text = "Recepción de muestras";
            // 
            // grpBuscar
            // 
            grpBuscar.Font = new Font("Segoe UI", 10F);
            grpBuscar.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscar.Location = new Point(20, 64);
            grpBuscar.Name = "grpBuscar";
            grpBuscar.Text = "Buscar muestra";
            grpBuscar.Padding = new Padding(10, 6, 10, 10);
            grpBuscar.Size = new Size(1020, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "Código de muestra";
            grpBuscar.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(154, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(180, 30);
            grpBuscar.Controls.Add(txtBuscar);
            // 
            // btnBuscar
            // 
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 36);
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Margin = new Padding(6, 0, 0, 0);
            btnBuscar.BackColor = Color.FromArgb(11, 61, 110);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            btnBuscar.Location = new Point(342, 27);
            btnBuscar.Margin = new Padding(0);
            grpBuscar.Controls.Add(btnBuscar);
            // 
            // grpPorRecibir
            // 
            grpPorRecibir.Font = new Font("Segoe UI", 10F);
            grpPorRecibir.ForeColor = Color.FromArgb(11, 61, 110);
            grpPorRecibir.Location = new Point(20, 154);
            grpPorRecibir.Name = "grpPorRecibir";
            grpPorRecibir.Text = "Muestras enviadas al laboratorio";
            grpPorRecibir.Padding = new Padding(10, 6, 10, 10);
            grpPorRecibir.Size = new Size(1020, 200);
            grpPorRecibir.Controls.Add(dgvPorRecibir);
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Muestra";
            colCodigo.Name = "colCodigo";
            colCodigo.FillWeight = 50F;
            colCodigo.MinimumWidth = 77;
            colCodigo.ReadOnly = true;
            colCodigo.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colModalidad
            // 
            colModalidad.HeaderText = "Modalidad";
            colModalidad.Name = "colModalidad";
            colModalidad.FillWeight = 55F;
            colModalidad.MinimumWidth = 92;
            colModalidad.ReadOnly = true;
            colModalidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colExtraccion
            // 
            colExtraccion.HeaderText = "Extracción";
            colExtraccion.Name = "colExtraccion";
            colExtraccion.FillWeight = 65F;
            colExtraccion.MinimumWidth = 93;
            colExtraccion.ReadOnly = true;
            colExtraccion.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvPorRecibir
            // 
            estiloPorRecibir.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloPorRecibir.BackColor = Color.FromArgb(11, 61, 110);
            estiloPorRecibir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloPorRecibir.ForeColor = Color.White;
            estiloPorRecibir.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloPorRecibir.SelectionForeColor = Color.White;
            estiloPorRecibir.WrapMode = DataGridViewTriState.False;
            estiloPorRecibir.Padding = new Padding(4, 0, 4, 0);
            alternaPorRecibir.BackColor = Color.FromArgb(246, 249, 252);
            dgvPorRecibir.AllowUserToAddRows = false;
            dgvPorRecibir.AllowUserToDeleteRows = false;
            dgvPorRecibir.AllowUserToResizeRows = false;
            dgvPorRecibir.AlternatingRowsDefaultCellStyle = alternaPorRecibir;
            dgvPorRecibir.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPorRecibir.BackgroundColor = Color.White;
            dgvPorRecibir.BorderStyle = BorderStyle.None;
            dgvPorRecibir.ColumnHeadersDefaultCellStyle = estiloPorRecibir;
            dgvPorRecibir.ColumnHeadersHeight = 34;
            dgvPorRecibir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPorRecibir.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colAtencion, colPaciente, colModalidad, colExtraccion, colExamenes });
            dgvPorRecibir.Dock = DockStyle.Fill;
            dgvPorRecibir.EnableHeadersVisualStyles = false;
            dgvPorRecibir.Font = new Font("Segoe UI", 9.5F);
            dgvPorRecibir.ForeColor = Color.FromArgb(31, 35, 40);
            dgvPorRecibir.MultiSelect = false;
            dgvPorRecibir.Name = "dgvPorRecibir";
            dgvPorRecibir.ReadOnly = true;
            dgvPorRecibir.RowHeadersVisible = false;
            dgvPorRecibir.RowTemplate.Height = 30;
            dgvPorRecibir.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPorRecibir.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpTubos
            // 
            grpTubos.Font = new Font("Segoe UI", 10F);
            grpTubos.ForeColor = Color.FromArgb(11, 61, 110);
            grpTubos.Location = new Point(20, 366);
            grpTubos.Name = "grpTubos";
            grpTubos.Text = "Tubos de la muestra";
            grpTubos.Padding = new Padding(10, 6, 10, 10);
            grpTubos.Size = new Size(604, 170);
            grpTubos.Controls.Add(dgvTubos);
            // 
            // colTubo
            // 
            colTubo.HeaderText = "Tubo o recipiente";
            colTubo.Name = "colTubo";
            colTubo.FillWeight = 100F;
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
            // colCentrifugacion
            // 
            colCentrifugacion.HeaderText = "Centrifugar (min)";
            colCentrifugacion.Name = "colCentrifugacion";
            colCentrifugacion.FillWeight = 50F;
            colCentrifugacion.MinimumWidth = 136;
            colCentrifugacion.ReadOnly = true;
            colCentrifugacion.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            dgvTubos.Columns.AddRange(new DataGridViewColumn[] { colTubo, colTapa, colCentrifugacion });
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
            // grpRecepcion
            // 
            grpRecepcion.Font = new Font("Segoe UI", 10F);
            grpRecepcion.ForeColor = Color.FromArgb(11, 61, 110);
            grpRecepcion.Location = new Point(636, 366);
            grpRecepcion.Name = "grpRecepcion";
            grpRecepcion.Text = "Recepción";
            grpRecepcion.Padding = new Padding(10, 6, 10, 10);
            grpRecepcion.Size = new Size(403, 158);
            // 
            // lblMuestraEtiqueta
            // 
            lblMuestraEtiqueta.AutoSize = true;
            lblMuestraEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMuestraEtiqueta.Location = new Point(15, 34);
            lblMuestraEtiqueta.Name = "lblMuestraEtiqueta";
            lblMuestraEtiqueta.Text = "Muestra";
            grpRecepcion.Controls.Add(lblMuestraEtiqueta);
            // 
            // txtMuestra
            // 
            txtMuestra.BorderStyle = BorderStyle.FixedSingle;
            txtMuestra.Location = new Point(164, 30);
            txtMuestra.Name = "txtMuestra";
            txtMuestra.Size = new Size(214, 30);
            txtMuestra.ReadOnly = true;
            txtMuestra.BackColor = Color.FromArgb(243, 244, 246);
            txtMuestra.TabStop = false;
            grpRecepcion.Controls.Add(txtMuestra);
            // 
            // lblConservacionEtiqueta
            // 
            lblConservacionEtiqueta.AutoSize = true;
            lblConservacionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblConservacionEtiqueta.Location = new Point(15, 74);
            lblConservacionEtiqueta.Name = "lblConservacionEtiqueta";
            lblConservacionEtiqueta.Text = "Conservación";
            grpRecepcion.Controls.Add(lblConservacionEtiqueta);
            // 
            // cboConservacion
            // 
            cboConservacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConservacion.FormattingEnabled = true;
            cboConservacion.Location = new Point(164, 70);
            cboConservacion.Name = "cboConservacion";
            cboConservacion.Size = new Size(214, 31);
            grpRecepcion.Controls.Add(cboConservacion);
            // 
            // lblMinutosEtiqueta
            // 
            lblMinutosEtiqueta.AutoSize = true;
            lblMinutosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMinutosEtiqueta.Location = new Point(15, 114);
            lblMinutosEtiqueta.Name = "lblMinutosEtiqueta";
            lblMinutosEtiqueta.Text = "Centrifugación (min)";
            grpRecepcion.Controls.Add(lblMinutosEtiqueta);
            // 
            // nudMinutos
            // 
            nudMinutos.Location = new Point(164, 110);
            nudMinutos.Name = "nudMinutos";
            nudMinutos.Size = new Size(130, 30);
            nudMinutos.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudMinutos.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudMinutos.DecimalPlaces = 0;
            nudMinutos.TextAlign = HorizontalAlignment.Right;
            nudMinutos.ThousandsSeparator = false;
            grpRecepcion.Controls.Add(nudMinutos);
            grpRecepcion.Size = new Size(403, 170);
            // 
            // btnRecibir
            // 
            btnRecibir.Cursor = Cursors.Hand;
            btnRecibir.FlatStyle = FlatStyle.Flat;
            btnRecibir.Name = "btnRecibir";
            btnRecibir.Size = new Size(150, 36);
            btnRecibir.Text = "Recibir muestra";
            btnRecibir.UseVisualStyleBackColor = false;
            btnRecibir.Margin = new Padding(6, 0, 0, 0);
            btnRecibir.BackColor = Color.FromArgb(11, 61, 110);
            btnRecibir.ForeColor = Color.White;
            btnRecibir.FlatAppearance.BorderSize = 0;
            btnRecibir.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnRechazar
            // 
            btnRechazar.Cursor = Cursors.Hand;
            btnRechazar.FlatStyle = FlatStyle.Flat;
            btnRechazar.Name = "btnRechazar";
            btnRechazar.Size = new Size(160, 36);
            btnRechazar.Text = "Rechazar muestra";
            btnRechazar.UseVisualStyleBackColor = false;
            btnRechazar.Margin = new Padding(6, 0, 0, 0);
            btnRechazar.BackColor = Color.FromArgb(180, 35, 24);
            btnRechazar.ForeColor = Color.White;
            btnRechazar.FlatAppearance.BorderSize = 0;
            btnRechazar.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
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
            flpBotones.Controls.Add(btnRechazar);
            flpBotones.Controls.Add(btnRecibir);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1060, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmRecibirMuestra
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1060, 612);
            Controls.Add(grpRecepcion);
            Controls.Add(grpTubos);
            Controls.Add(grpPorRecibir);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRecibirMuestra";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Recepción de muestras";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpPorRecibir.ResumeLayout(false);
            grpPorRecibir.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPorRecibir).EndInit();
            grpTubos.ResumeLayout(false);
            grpTubos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTubos).EndInit();
            grpRecepcion.ResumeLayout(false);
            grpRecepcion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpBuscar;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private GroupBox grpPorRecibir;
        private DataGridView dgvPorRecibir;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colModalidad;
        private DataGridViewTextBoxColumn colExtraccion;
        private DataGridViewTextBoxColumn colExamenes;
        private GroupBox grpTubos;
        private DataGridView dgvTubos;
        private DataGridViewTextBoxColumn colTubo;
        private DataGridViewTextBoxColumn colTapa;
        private DataGridViewTextBoxColumn colCentrifugacion;
        private GroupBox grpRecepcion;
        private Label lblMuestraEtiqueta;
        private TextBox txtMuestra;
        private Label lblConservacionEtiqueta;
        private ComboBox cboConservacion;
        private Label lblMinutosEtiqueta;
        private NumericUpDown nudMinutos;
        private Button btnRecibir;
        private Button btnRechazar;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}
