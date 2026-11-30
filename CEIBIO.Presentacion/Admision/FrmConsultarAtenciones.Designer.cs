namespace CEIBIO.Presentacion.Admision
{
    partial class FrmConsultarAtenciones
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
            grpFiltro = new GroupBox();
            lblDesdeEtiqueta = new Label();
            dtpDesde = new DateTimePicker();
            lblHastaEtiqueta = new Label();
            dtpHasta = new DateTimePicker();
            lblEstadoEtiqueta = new Label();
            cboEstado = new ComboBox();
            lblBuscarEtiqueta = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            grpAtenciones = new GroupBox();
            dgvAtenciones = new DataGridView();
            DataGridViewCellStyle estiloAtenciones = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaAtenciones = new DataGridViewCellStyle();
            colNumero = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDni = new DataGridViewTextBoxColumn();
            colModalidad = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDetalle = new GroupBox();
            dgvDetalle = new DataGridView();
            DataGridViewCellStyle estiloDetalle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaDetalle = new DataGridViewCellStyle();
            colDetalleExamen = new DataGridViewTextBoxColumn();
            colDetalleArea = new DataGridViewTextBoxColumn();
            colDetalleTarifa = new DataGridViewTextBoxColumn();
            colDetalleEstado = new DataGridViewTextBoxColumn();
            grpInformacion = new GroupBox();
            lblConvenioEtiqueta = new Label();
            txtConvenio = new TextBox();
            lblTurnoEtiqueta = new Label();
            txtTurno = new TextBox();
            lblAyunoEtiqueta = new Label();
            txtAyuno = new TextBox();
            lblMedicamentosEtiqueta = new Label();
            txtMedicamentos = new TextBox();
            lblMotivoAnulacionEtiqueta = new Label();
            txtMotivoAnulacion = new TextBox();
            btnAnular = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpAtenciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtenciones).BeginInit();
            grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            grpInformacion.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1100, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Consultar atenciones";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Filtro";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(1060, 118);
            // 
            // lblDesdeEtiqueta
            // 
            lblDesdeEtiqueta.AutoSize = true;
            lblDesdeEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDesdeEtiqueta.Location = new Point(15, 34);
            lblDesdeEtiqueta.Name = "lblDesdeEtiqueta";
            lblDesdeEtiqueta.Text = "Desde";
            grpFiltro.Controls.Add(lblDesdeEtiqueta);
            // 
            // dtpDesde
            // 
            dtpDesde.Location = new Point(155, 30);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(150, 30);
            dtpDesde.Format = DateTimePickerFormat.Short;
            grpFiltro.Controls.Add(dtpDesde);
            // 
            // lblHastaEtiqueta
            // 
            lblHastaEtiqueta.AutoSize = true;
            lblHastaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblHastaEtiqueta.Location = new Point(358, 34);
            lblHastaEtiqueta.Name = "lblHastaEtiqueta";
            lblHastaEtiqueta.Text = "Hasta";
            grpFiltro.Controls.Add(lblHastaEtiqueta);
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(428, 30);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(150, 30);
            dtpHasta.Format = DateTimePickerFormat.Short;
            grpFiltro.Controls.Add(dtpHasta);
            // 
            // lblEstadoEtiqueta
            // 
            lblEstadoEtiqueta.AutoSize = true;
            lblEstadoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblEstadoEtiqueta.Location = new Point(701, 34);
            lblEstadoEtiqueta.Name = "lblEstadoEtiqueta";
            lblEstadoEtiqueta.Text = "Estado";
            grpFiltro.Controls.Add(lblEstadoEtiqueta);
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(771, 30);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new Size(200, 31);
            grpFiltro.Controls.Add(cboEstado);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 74);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "DNI, paciente o N.°";
            grpFiltro.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(155, 70);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(280, 30);
            txtBuscar.MaxLength = 60;
            grpFiltro.Controls.Add(txtBuscar);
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
            btnBuscar.Location = new Point(443, 67);
            btnBuscar.Margin = new Padding(0);
            grpFiltro.Controls.Add(btnBuscar);
            // 
            // grpAtenciones
            // 
            grpAtenciones.Font = new Font("Segoe UI", 10F);
            grpAtenciones.ForeColor = Color.FromArgb(11, 61, 110);
            grpAtenciones.Location = new Point(20, 194);
            grpAtenciones.Name = "grpAtenciones";
            grpAtenciones.Text = "Atenciones";
            grpAtenciones.Padding = new Padding(10, 6, 10, 10);
            grpAtenciones.Size = new Size(1060, 200);
            grpAtenciones.Controls.Add(dgvAtenciones);
            // 
            // colNumero
            // 
            colNumero.HeaderText = "Atención";
            colNumero.Name = "colNumero";
            colNumero.FillWeight = 55F;
            colNumero.MinimumWidth = 81;
            colNumero.ReadOnly = true;
            colNumero.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.FillWeight = 70F;
            colFecha.MinimumWidth = 62;
            colFecha.ReadOnly = true;
            colFecha.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colDni
            // 
            colDni.HeaderText = "DNI";
            colDni.Name = "colDni";
            colDni.FillWeight = 50F;
            colDni.MinimumWidth = 47;
            colDni.ReadOnly = true;
            colDni.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colExamenes
            // 
            colExamenes.HeaderText = "Exámenes";
            colExamenes.Name = "colExamenes";
            colExamenes.FillWeight = 150F;
            colExamenes.MinimumWidth = 91;
            colExamenes.ReadOnly = true;
            colExamenes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.FillWeight = 45F;
            colTotal.MinimumWidth = 55;
            colTotal.ReadOnly = true;
            colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.FillWeight = 85F;
            colEstado.MinimumWidth = 68;
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvAtenciones
            // 
            estiloAtenciones.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloAtenciones.BackColor = Color.FromArgb(11, 61, 110);
            estiloAtenciones.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloAtenciones.ForeColor = Color.White;
            estiloAtenciones.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloAtenciones.SelectionForeColor = Color.White;
            estiloAtenciones.WrapMode = DataGridViewTriState.False;
            estiloAtenciones.Padding = new Padding(4, 0, 4, 0);
            alternaAtenciones.BackColor = Color.FromArgb(246, 249, 252);
            dgvAtenciones.AllowUserToAddRows = false;
            dgvAtenciones.AllowUserToDeleteRows = false;
            dgvAtenciones.AllowUserToResizeRows = false;
            dgvAtenciones.AlternatingRowsDefaultCellStyle = alternaAtenciones;
            dgvAtenciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAtenciones.BackgroundColor = Color.White;
            dgvAtenciones.BorderStyle = BorderStyle.None;
            dgvAtenciones.ColumnHeadersDefaultCellStyle = estiloAtenciones;
            dgvAtenciones.ColumnHeadersHeight = 34;
            dgvAtenciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAtenciones.Columns.AddRange(new DataGridViewColumn[] { colNumero, colFecha, colPaciente, colDni, colModalidad, colExamenes, colTotal, colEstado });
            dgvAtenciones.Dock = DockStyle.Fill;
            dgvAtenciones.EnableHeadersVisualStyles = false;
            dgvAtenciones.Font = new Font("Segoe UI", 9.5F);
            dgvAtenciones.ForeColor = Color.FromArgb(31, 35, 40);
            dgvAtenciones.MultiSelect = false;
            dgvAtenciones.Name = "dgvAtenciones";
            dgvAtenciones.ReadOnly = true;
            dgvAtenciones.RowHeadersVisible = false;
            dgvAtenciones.RowTemplate.Height = 30;
            dgvAtenciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAtenciones.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDetalle
            // 
            grpDetalle.Font = new Font("Segoe UI", 10F);
            grpDetalle.ForeColor = Color.FromArgb(11, 61, 110);
            grpDetalle.Location = new Point(20, 406);
            grpDetalle.Name = "grpDetalle";
            grpDetalle.Text = "Exámenes de la atención";
            grpDetalle.Padding = new Padding(10, 6, 10, 10);
            grpDetalle.Size = new Size(628, 210);
            grpDetalle.Controls.Add(dgvDetalle);
            // 
            // colDetalleExamen
            // 
            colDetalleExamen.HeaderText = "Examen";
            colDetalleExamen.Name = "colDetalleExamen";
            colDetalleExamen.FillWeight = 150F;
            colDetalleExamen.MinimumWidth = 75;
            colDetalleExamen.ReadOnly = true;
            colDetalleExamen.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDetalleArea
            // 
            colDetalleArea.HeaderText = "Área";
            colDetalleArea.Name = "colDetalleArea";
            colDetalleArea.FillWeight = 80F;
            colDetalleArea.MinimumWidth = 54;
            colDetalleArea.ReadOnly = true;
            colDetalleArea.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDetalleTarifa
            // 
            colDetalleTarifa.HeaderText = "Tarifa";
            colDetalleTarifa.Name = "colDetalleTarifa";
            colDetalleTarifa.FillWeight = 45F;
            colDetalleTarifa.MinimumWidth = 60;
            colDetalleTarifa.ReadOnly = true;
            colDetalleTarifa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDetalleEstado
            // 
            colDetalleEstado.HeaderText = "Estado";
            colDetalleEstado.Name = "colDetalleEstado";
            colDetalleEstado.FillWeight = 55F;
            colDetalleEstado.MinimumWidth = 68;
            colDetalleEstado.ReadOnly = true;
            colDetalleEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvDetalle
            // 
            estiloDetalle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloDetalle.BackColor = Color.FromArgb(11, 61, 110);
            estiloDetalle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloDetalle.ForeColor = Color.White;
            estiloDetalle.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloDetalle.SelectionForeColor = Color.White;
            estiloDetalle.WrapMode = DataGridViewTriState.False;
            estiloDetalle.Padding = new Padding(4, 0, 4, 0);
            alternaDetalle.BackColor = Color.FromArgb(246, 249, 252);
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDetalle.AlternatingRowsDefaultCellStyle = alternaDetalle;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.BorderStyle = BorderStyle.None;
            dgvDetalle.ColumnHeadersDefaultCellStyle = estiloDetalle;
            dgvDetalle.ColumnHeadersHeight = 34;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { colDetalleExamen, colDetalleArea, colDetalleTarifa, colDetalleEstado });
            dgvDetalle.Dock = DockStyle.Fill;
            dgvDetalle.EnableHeadersVisualStyles = false;
            dgvDetalle.Font = new Font("Segoe UI", 9.5F);
            dgvDetalle.ForeColor = Color.FromArgb(31, 35, 40);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.RowTemplate.Height = 30;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpInformacion
            // 
            grpInformacion.Font = new Font("Segoe UI", 10F);
            grpInformacion.ForeColor = Color.FromArgb(11, 61, 110);
            grpInformacion.Location = new Point(660, 406);
            grpInformacion.Name = "grpInformacion";
            grpInformacion.Text = "Información";
            grpInformacion.Padding = new Padding(10, 6, 10, 10);
            grpInformacion.Size = new Size(419, 238);
            // 
            // lblConvenioEtiqueta
            // 
            lblConvenioEtiqueta.AutoSize = true;
            lblConvenioEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblConvenioEtiqueta.Location = new Point(15, 34);
            lblConvenioEtiqueta.Name = "lblConvenioEtiqueta";
            lblConvenioEtiqueta.Text = "Convenio";
            grpInformacion.Controls.Add(lblConvenioEtiqueta);
            // 
            // txtConvenio
            // 
            txtConvenio.BorderStyle = BorderStyle.FixedSingle;
            txtConvenio.Location = new Point(141, 30);
            txtConvenio.Name = "txtConvenio";
            txtConvenio.Size = new Size(253, 30);
            txtConvenio.ReadOnly = true;
            txtConvenio.BackColor = Color.FromArgb(243, 244, 246);
            txtConvenio.TabStop = false;
            grpInformacion.Controls.Add(txtConvenio);
            // 
            // lblTurnoEtiqueta
            // 
            lblTurnoEtiqueta.AutoSize = true;
            lblTurnoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTurnoEtiqueta.Location = new Point(15, 74);
            lblTurnoEtiqueta.Name = "lblTurnoEtiqueta";
            lblTurnoEtiqueta.Text = "Turno";
            grpInformacion.Controls.Add(lblTurnoEtiqueta);
            // 
            // txtTurno
            // 
            txtTurno.BorderStyle = BorderStyle.FixedSingle;
            txtTurno.Location = new Point(141, 70);
            txtTurno.Name = "txtTurno";
            txtTurno.Size = new Size(253, 30);
            txtTurno.ReadOnly = true;
            txtTurno.BackColor = Color.FromArgb(243, 244, 246);
            txtTurno.TabStop = false;
            grpInformacion.Controls.Add(txtTurno);
            // 
            // lblAyunoEtiqueta
            // 
            lblAyunoEtiqueta.AutoSize = true;
            lblAyunoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblAyunoEtiqueta.Location = new Point(15, 114);
            lblAyunoEtiqueta.Name = "lblAyunoEtiqueta";
            lblAyunoEtiqueta.Text = "Ayuno (horas)";
            grpInformacion.Controls.Add(lblAyunoEtiqueta);
            // 
            // txtAyuno
            // 
            txtAyuno.BorderStyle = BorderStyle.FixedSingle;
            txtAyuno.Location = new Point(141, 110);
            txtAyuno.Name = "txtAyuno";
            txtAyuno.Size = new Size(253, 30);
            txtAyuno.ReadOnly = true;
            txtAyuno.BackColor = Color.FromArgb(243, 244, 246);
            txtAyuno.TabStop = false;
            grpInformacion.Controls.Add(txtAyuno);
            // 
            // lblMedicamentosEtiqueta
            // 
            lblMedicamentosEtiqueta.AutoSize = true;
            lblMedicamentosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMedicamentosEtiqueta.Location = new Point(15, 154);
            lblMedicamentosEtiqueta.Name = "lblMedicamentosEtiqueta";
            lblMedicamentosEtiqueta.Text = "Medicamentos";
            grpInformacion.Controls.Add(lblMedicamentosEtiqueta);
            // 
            // txtMedicamentos
            // 
            txtMedicamentos.BorderStyle = BorderStyle.FixedSingle;
            txtMedicamentos.Location = new Point(141, 150);
            txtMedicamentos.Name = "txtMedicamentos";
            txtMedicamentos.Size = new Size(253, 30);
            txtMedicamentos.ReadOnly = true;
            txtMedicamentos.BackColor = Color.FromArgb(243, 244, 246);
            txtMedicamentos.TabStop = false;
            grpInformacion.Controls.Add(txtMedicamentos);
            // 
            // lblMotivoAnulacionEtiqueta
            // 
            lblMotivoAnulacionEtiqueta.AutoSize = true;
            lblMotivoAnulacionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMotivoAnulacionEtiqueta.Location = new Point(15, 194);
            lblMotivoAnulacionEtiqueta.Name = "lblMotivoAnulacionEtiqueta";
            lblMotivoAnulacionEtiqueta.Text = "Motivo anulación";
            grpInformacion.Controls.Add(lblMotivoAnulacionEtiqueta);
            // 
            // txtMotivoAnulacion
            // 
            txtMotivoAnulacion.BorderStyle = BorderStyle.FixedSingle;
            txtMotivoAnulacion.Location = new Point(141, 190);
            txtMotivoAnulacion.Name = "txtMotivoAnulacion";
            txtMotivoAnulacion.Size = new Size(253, 30);
            txtMotivoAnulacion.ReadOnly = true;
            txtMotivoAnulacion.BackColor = Color.FromArgb(243, 244, 246);
            txtMotivoAnulacion.TabStop = false;
            grpInformacion.Controls.Add(txtMotivoAnulacion);
            grpDetalle.Size = new Size(628, 238);
            // 
            // btnAnular
            // 
            btnAnular.Cursor = Cursors.Hand;
            btnAnular.FlatStyle = FlatStyle.Flat;
            btnAnular.Name = "btnAnular";
            btnAnular.Size = new Size(150, 36);
            btnAnular.Text = "Anular atención";
            btnAnular.UseVisualStyleBackColor = false;
            btnAnular.Margin = new Padding(6, 0, 0, 0);
            btnAnular.BackColor = Color.FromArgb(180, 35, 24);
            btnAnular.ForeColor = Color.White;
            btnAnular.FlatAppearance.BorderSize = 0;
            btnAnular.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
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
            flpBotones.Controls.Add(btnAnular);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1100, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmConsultarAtenciones
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1100, 720);
            Controls.Add(grpInformacion);
            Controls.Add(grpDetalle);
            Controls.Add(grpAtenciones);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConsultarAtenciones";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Consultar atenciones";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpAtenciones.ResumeLayout(false);
            grpAtenciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtenciones).EndInit();
            grpDetalle.ResumeLayout(false);
            grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            grpInformacion.ResumeLayout(false);
            grpInformacion.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpFiltro;
        private Label lblDesdeEtiqueta;
        private DateTimePicker dtpDesde;
        private Label lblHastaEtiqueta;
        private DateTimePicker dtpHasta;
        private Label lblEstadoEtiqueta;
        private ComboBox cboEstado;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private GroupBox grpAtenciones;
        private DataGridView dgvAtenciones;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colModalidad;
        private DataGridViewTextBoxColumn colExamenes;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDetalle;
        private DataGridView dgvDetalle;
        private DataGridViewTextBoxColumn colDetalleExamen;
        private DataGridViewTextBoxColumn colDetalleArea;
        private DataGridViewTextBoxColumn colDetalleTarifa;
        private DataGridViewTextBoxColumn colDetalleEstado;
        private GroupBox grpInformacion;
        private Label lblConvenioEtiqueta;
        private TextBox txtConvenio;
        private Label lblTurnoEtiqueta;
        private TextBox txtTurno;
        private Label lblAyunoEtiqueta;
        private TextBox txtAyuno;
        private Label lblMedicamentosEtiqueta;
        private TextBox txtMedicamentos;
        private Label lblMotivoAnulacionEtiqueta;
        private TextBox txtMotivoAnulacion;
        private Button btnAnular;
        private Button btnCerrar;
    }
}
