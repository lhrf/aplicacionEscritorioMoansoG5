namespace CEIBIO.Presentacion.Admision
{
    partial class FrmRegistrarAtencion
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
            grpPaciente = new GroupBox();
            lblDniEtiqueta = new Label();
            txtDni = new TextBox();
            btnBuscar = new Button();
            btnPaciente = new Button();
            lblPacienteEtiqueta = new Label();
            txtPaciente = new TextBox();
            lblSexoEdadEtiqueta = new Label();
            txtSexoEdad = new TextBox();
            lblModalidadEtiqueta = new Label();
            rdbSede = new RadioButton();
            rdbDomicilio = new RadioButton();
            lblConvenioEtiqueta = new Label();
            cboConvenio = new ComboBox();
            lblAyunoEtiqueta = new Label();
            nudAyuno = new NumericUpDown();
            lblMedicamentosEtiqueta = new Label();
            txtMedicamentos = new TextBox();
            grpBuscarExamen = new GroupBox();
            lblExamenEtiqueta = new Label();
            txtExamen = new TextBox();
            btnBuscarExamen = new Button();
            lblExamenCboEtiqueta = new Label();
            cboExamen = new ComboBox();
            btnAgregar = new Button();
            grpExamenes = new GroupBox();
            dgvExamenes = new DataGridView();
            DataGridViewCellStyle estiloExamenes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaExamenes = new DataGridViewCellStyle();
            colCodigo = new DataGridViewTextBoxColumn();
            colExamen = new DataGridViewTextBoxColumn();
            colArea = new DataGridViewTextBoxColumn();
            colAyuno = new DataGridViewTextBoxColumn();
            colTarifa = new DataGridViewTextBoxColumn();
            grpVisita = new GroupBox();
            lblDireccionEtiqueta = new Label();
            txtDireccion = new TextBox();
            lblReferenciaEtiqueta = new Label();
            txtReferencia = new TextBox();
            lblTelefonoEtiqueta = new Label();
            txtTelefono = new TextBox();
            lblFechaVisitaEtiqueta = new Label();
            dtpFechaVisita = new DateTimePicker();
            grpImporte = new GroupBox();
            lblSubtotalEtiqueta = new Label();
            lblSubtotal = new Label();
            lblDescuentoEtiqueta = new Label();
            lblDescuento = new Label();
            lblTotalEtiqueta = new Label();
            lblTotal = new Label();
            grpIndicaciones = new GroupBox();
            txtIndicaciones = new TextBox();
            btnRegistrar = new Button();
            btnQuitar = new Button();
            btnImprimir = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpPaciente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAyuno).BeginInit();
            grpBuscarExamen.SuspendLayout();
            grpExamenes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExamenes).BeginInit();
            grpVisita.SuspendLayout();
            grpImporte.SuspendLayout();
            grpIndicaciones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1080, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Registrar atención";
            // 
            // grpPaciente
            // 
            grpPaciente.Font = new Font("Segoe UI", 10F);
            grpPaciente.ForeColor = Color.FromArgb(11, 61, 110);
            grpPaciente.Location = new Point(20, 64);
            grpPaciente.Name = "grpPaciente";
            grpPaciente.Text = "Paciente y atención";
            grpPaciente.Padding = new Padding(10, 6, 10, 10);
            grpPaciente.Size = new Size(1040, 158);
            // 
            // lblDniEtiqueta
            // 
            lblDniEtiqueta.AutoSize = true;
            lblDniEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDniEtiqueta.Location = new Point(15, 34);
            lblDniEtiqueta.Name = "lblDniEtiqueta";
            lblDniEtiqueta.Text = "DNI";
            grpPaciente.Controls.Add(lblDniEtiqueta);
            // 
            // txtDni
            // 
            txtDni.BorderStyle = BorderStyle.FixedSingle;
            txtDni.Location = new Point(130, 30);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(150, 30);
            grpPaciente.Controls.Add(txtDni);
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
            btnBuscar.Location = new Point(288, 27);
            btnBuscar.Margin = new Padding(0);
            grpPaciente.Controls.Add(btnBuscar);
            // 
            // btnPaciente
            // 
            btnPaciente.Cursor = Cursors.Hand;
            btnPaciente.FlatStyle = FlatStyle.Flat;
            btnPaciente.Name = "btnPaciente";
            btnPaciente.Size = new Size(203, 36);
            btnPaciente.Text = "Registrar / editar paciente";
            btnPaciente.UseVisualStyleBackColor = false;
            btnPaciente.Margin = new Padding(6, 0, 0, 0);
            btnPaciente.BackColor = Color.White;
            btnPaciente.ForeColor = Color.FromArgb(11, 61, 110);
            btnPaciente.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnPaciente.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            btnPaciente.Location = new Point(406, 27);
            btnPaciente.Margin = new Padding(0);
            grpPaciente.Controls.Add(btnPaciente);
            // 
            // lblPacienteEtiqueta
            // 
            lblPacienteEtiqueta.AutoSize = true;
            lblPacienteEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblPacienteEtiqueta.Location = new Point(15, 74);
            lblPacienteEtiqueta.Name = "lblPacienteEtiqueta";
            lblPacienteEtiqueta.Text = "Paciente";
            grpPaciente.Controls.Add(lblPacienteEtiqueta);
            // 
            // txtPaciente
            // 
            txtPaciente.BorderStyle = BorderStyle.FixedSingle;
            txtPaciente.Location = new Point(130, 70);
            txtPaciente.Name = "txtPaciente";
            txtPaciente.Size = new Size(211, 30);
            txtPaciente.ReadOnly = true;
            txtPaciente.BackColor = Color.FromArgb(243, 244, 246);
            txtPaciente.TabStop = false;
            grpPaciente.Controls.Add(txtPaciente);
            // 
            // lblSexoEdadEtiqueta
            // 
            lblSexoEdadEtiqueta.AutoSize = true;
            lblSexoEdadEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblSexoEdadEtiqueta.Location = new Point(351, 74);
            lblSexoEdadEtiqueta.Name = "lblSexoEdadEtiqueta";
            lblSexoEdadEtiqueta.Text = "Sexo y edad";
            grpPaciente.Controls.Add(lblSexoEdadEtiqueta);
            // 
            // txtSexoEdad
            // 
            txtSexoEdad.BorderStyle = BorderStyle.FixedSingle;
            txtSexoEdad.Location = new Point(469, 70);
            txtSexoEdad.Name = "txtSexoEdad";
            txtSexoEdad.Size = new Size(208, 30);
            txtSexoEdad.ReadOnly = true;
            txtSexoEdad.BackColor = Color.FromArgb(243, 244, 246);
            txtSexoEdad.TabStop = false;
            grpPaciente.Controls.Add(txtSexoEdad);
            // 
            // lblModalidadEtiqueta
            // 
            lblModalidadEtiqueta.AutoSize = true;
            lblModalidadEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblModalidadEtiqueta.Location = new Point(687, 74);
            lblModalidadEtiqueta.Name = "lblModalidadEtiqueta";
            lblModalidadEtiqueta.Text = "Modalidad";
            grpPaciente.Controls.Add(lblModalidadEtiqueta);
            // 
            // rdbSede
            // 
            rdbSede.AutoSize = true;
            rdbSede.ForeColor = Color.FromArgb(31, 35, 40);
            rdbSede.Location = new Point(802, 73);
            rdbSede.Name = "rdbSede";
            rdbSede.Text = "En sede";
            rdbSede.UseVisualStyleBackColor = true;
            rdbSede.Checked = true;
            grpPaciente.Controls.Add(rdbSede);
            // 
            // rdbDomicilio
            // 
            rdbDomicilio.AutoSize = true;
            rdbDomicilio.ForeColor = Color.FromArgb(31, 35, 40);
            rdbDomicilio.Location = new Point(898, 73);
            rdbDomicilio.Name = "rdbDomicilio";
            rdbDomicilio.Text = "A domicilio";
            rdbDomicilio.UseVisualStyleBackColor = true;
            grpPaciente.Controls.Add(rdbDomicilio);
            // 
            // lblConvenioEtiqueta
            // 
            lblConvenioEtiqueta.AutoSize = true;
            lblConvenioEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblConvenioEtiqueta.Location = new Point(15, 114);
            lblConvenioEtiqueta.Name = "lblConvenioEtiqueta";
            lblConvenioEtiqueta.Text = "Convenio";
            grpPaciente.Controls.Add(lblConvenioEtiqueta);
            // 
            // cboConvenio
            // 
            cboConvenio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboConvenio.FormattingEnabled = true;
            cboConvenio.Location = new Point(130, 110);
            cboConvenio.Name = "cboConvenio";
            cboConvenio.Size = new Size(211, 31);
            grpPaciente.Controls.Add(cboConvenio);
            // 
            // lblAyunoEtiqueta
            // 
            lblAyunoEtiqueta.AutoSize = true;
            lblAyunoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblAyunoEtiqueta.Location = new Point(351, 114);
            lblAyunoEtiqueta.Name = "lblAyunoEtiqueta";
            lblAyunoEtiqueta.Text = "Horas de ayuno";
            grpPaciente.Controls.Add(lblAyunoEtiqueta);
            // 
            // nudAyuno
            // 
            nudAyuno.Location = new Point(469, 110);
            nudAyuno.Name = "nudAyuno";
            nudAyuno.Size = new Size(130, 30);
            nudAyuno.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudAyuno.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            nudAyuno.DecimalPlaces = 0;
            nudAyuno.TextAlign = HorizontalAlignment.Right;
            nudAyuno.ThousandsSeparator = false;
            grpPaciente.Controls.Add(nudAyuno);
            // 
            // lblMedicamentosEtiqueta
            // 
            lblMedicamentosEtiqueta.AutoSize = true;
            lblMedicamentosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMedicamentosEtiqueta.Location = new Point(687, 114);
            lblMedicamentosEtiqueta.Name = "lblMedicamentosEtiqueta";
            lblMedicamentosEtiqueta.Text = "Medicamentos";
            grpPaciente.Controls.Add(lblMedicamentosEtiqueta);
            // 
            // txtMedicamentos
            // 
            txtMedicamentos.BorderStyle = BorderStyle.FixedSingle;
            txtMedicamentos.Location = new Point(802, 110);
            txtMedicamentos.Name = "txtMedicamentos";
            txtMedicamentos.Size = new Size(211, 30);
            grpPaciente.Controls.Add(txtMedicamentos);
            // 
            // grpBuscarExamen
            // 
            grpBuscarExamen.Font = new Font("Segoe UI", 10F);
            grpBuscarExamen.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscarExamen.Location = new Point(20, 234);
            grpBuscarExamen.Name = "grpBuscarExamen";
            grpBuscarExamen.Text = "Agregar exámenes";
            grpBuscarExamen.Padding = new Padding(10, 6, 10, 10);
            grpBuscarExamen.Size = new Size(1040, 78);
            // 
            // lblExamenEtiqueta
            // 
            lblExamenEtiqueta.AutoSize = true;
            lblExamenEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblExamenEtiqueta.Location = new Point(15, 34);
            lblExamenEtiqueta.Name = "lblExamenEtiqueta";
            lblExamenEtiqueta.Text = "Buscar examen";
            grpBuscarExamen.Controls.Add(lblExamenEtiqueta);
            // 
            // txtExamen
            // 
            txtExamen.BorderStyle = BorderStyle.FixedSingle;
            txtExamen.Location = new Point(131, 30);
            txtExamen.Name = "txtExamen";
            txtExamen.Size = new Size(253, 30);
            grpBuscarExamen.Controls.Add(txtExamen);
            // 
            // btnBuscarExamen
            // 
            btnBuscarExamen.Cursor = Cursors.Hand;
            btnBuscarExamen.FlatStyle = FlatStyle.Flat;
            btnBuscarExamen.Name = "btnBuscarExamen";
            btnBuscarExamen.Size = new Size(110, 36);
            btnBuscarExamen.Text = "Buscar";
            btnBuscarExamen.UseVisualStyleBackColor = false;
            btnBuscarExamen.Margin = new Padding(6, 0, 0, 0);
            btnBuscarExamen.BackColor = Color.White;
            btnBuscarExamen.ForeColor = Color.FromArgb(11, 61, 110);
            btnBuscarExamen.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnBuscarExamen.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            btnBuscarExamen.Location = new Point(392, 27);
            btnBuscarExamen.Margin = new Padding(0);
            grpBuscarExamen.Controls.Add(btnBuscarExamen);
            // 
            // lblExamenCboEtiqueta
            // 
            lblExamenCboEtiqueta.AutoSize = true;
            lblExamenCboEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblExamenCboEtiqueta.Location = new Point(520, 34);
            lblExamenCboEtiqueta.Name = "lblExamenCboEtiqueta";
            lblExamenCboEtiqueta.Text = "Resultados";
            grpBuscarExamen.Controls.Add(lblExamenCboEtiqueta);
            // 
            // cboExamen
            // 
            cboExamen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExamen.FormattingEnabled = true;
            cboExamen.Location = new Point(610, 30);
            cboExamen.Name = "cboExamen";
            cboExamen.Size = new Size(279, 31);
            grpBuscarExamen.Controls.Add(cboExamen);
            // 
            // btnAgregar
            // 
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(110, 36);
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Margin = new Padding(6, 0, 0, 0);
            btnAgregar.BackColor = Color.FromArgb(11, 61, 110);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            btnAgregar.Location = new Point(897, 27);
            btnAgregar.Margin = new Padding(0);
            grpBuscarExamen.Controls.Add(btnAgregar);
            // 
            // grpExamenes
            // 
            grpExamenes.Font = new Font("Segoe UI", 10F);
            grpExamenes.ForeColor = Color.FromArgb(11, 61, 110);
            grpExamenes.Location = new Point(20, 324);
            grpExamenes.Name = "grpExamenes";
            grpExamenes.Text = "Exámenes solicitados";
            grpExamenes.Padding = new Padding(10, 6, 10, 10);
            grpExamenes.Size = new Size(1040, 150);
            grpExamenes.Controls.Add(dgvExamenes);
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Código";
            colCodigo.Name = "colCodigo";
            colCodigo.FillWeight = 40F;
            colCodigo.MinimumWidth = 70;
            colCodigo.ReadOnly = true;
            colCodigo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colExamen
            // 
            colExamen.HeaderText = "Examen";
            colExamen.Name = "colExamen";
            colExamen.FillWeight = 150F;
            colExamen.MinimumWidth = 75;
            colExamen.ReadOnly = true;
            colExamen.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colArea
            // 
            colArea.HeaderText = "Área";
            colArea.Name = "colArea";
            colArea.FillWeight = 70F;
            colArea.MinimumWidth = 54;
            colArea.ReadOnly = true;
            colArea.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAyuno
            // 
            colAyuno.HeaderText = "Ayuno";
            colAyuno.Name = "colAyuno";
            colAyuno.FillWeight = 50F;
            colAyuno.MinimumWidth = 65;
            colAyuno.ReadOnly = true;
            colAyuno.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTarifa
            // 
            colTarifa.HeaderText = "Tarifa";
            colTarifa.Name = "colTarifa";
            colTarifa.FillWeight = 45F;
            colTarifa.MinimumWidth = 60;
            colTarifa.ReadOnly = true;
            colTarifa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvExamenes
            // 
            estiloExamenes.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloExamenes.BackColor = Color.FromArgb(11, 61, 110);
            estiloExamenes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloExamenes.ForeColor = Color.White;
            estiloExamenes.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloExamenes.SelectionForeColor = Color.White;
            estiloExamenes.WrapMode = DataGridViewTriState.False;
            estiloExamenes.Padding = new Padding(4, 0, 4, 0);
            alternaExamenes.BackColor = Color.FromArgb(246, 249, 252);
            dgvExamenes.AllowUserToAddRows = false;
            dgvExamenes.AllowUserToDeleteRows = false;
            dgvExamenes.AllowUserToResizeRows = false;
            dgvExamenes.AlternatingRowsDefaultCellStyle = alternaExamenes;
            dgvExamenes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExamenes.BackgroundColor = Color.White;
            dgvExamenes.BorderStyle = BorderStyle.None;
            dgvExamenes.ColumnHeadersDefaultCellStyle = estiloExamenes;
            dgvExamenes.ColumnHeadersHeight = 34;
            dgvExamenes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvExamenes.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colExamen, colArea, colAyuno, colTarifa });
            dgvExamenes.Dock = DockStyle.Fill;
            dgvExamenes.EnableHeadersVisualStyles = false;
            dgvExamenes.Font = new Font("Segoe UI", 9.5F);
            dgvExamenes.ForeColor = Color.FromArgb(31, 35, 40);
            dgvExamenes.MultiSelect = false;
            dgvExamenes.Name = "dgvExamenes";
            dgvExamenes.ReadOnly = true;
            dgvExamenes.RowHeadersVisible = false;
            dgvExamenes.RowTemplate.Height = 30;
            dgvExamenes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExamenes.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpVisita
            // 
            grpVisita.Font = new Font("Segoe UI", 10F);
            grpVisita.ForeColor = Color.FromArgb(11, 61, 110);
            grpVisita.Location = new Point(20, 486);
            grpVisita.Name = "grpVisita";
            grpVisita.Text = "Visita domiciliaria";
            grpVisita.Padding = new Padding(10, 6, 10, 10);
            grpVisita.Size = new Size(435, 158);
            // 
            // lblDireccionEtiqueta
            // 
            lblDireccionEtiqueta.AutoSize = true;
            lblDireccionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDireccionEtiqueta.Location = new Point(15, 34);
            lblDireccionEtiqueta.Name = "lblDireccionEtiqueta";
            lblDireccionEtiqueta.Text = "Dirección";
            grpVisita.Controls.Add(lblDireccionEtiqueta);
            // 
            // txtDireccion
            // 
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Location = new Point(100, 30);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(310, 30);
            grpVisita.Controls.Add(txtDireccion);
            // 
            // lblReferenciaEtiqueta
            // 
            lblReferenciaEtiqueta.AutoSize = true;
            lblReferenciaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblReferenciaEtiqueta.Location = new Point(15, 74);
            lblReferenciaEtiqueta.Name = "lblReferenciaEtiqueta";
            lblReferenciaEtiqueta.Text = "Referencia";
            grpVisita.Controls.Add(lblReferenciaEtiqueta);
            // 
            // txtReferencia
            // 
            txtReferencia.BorderStyle = BorderStyle.FixedSingle;
            txtReferencia.Location = new Point(100, 70);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.Size = new Size(310, 30);
            grpVisita.Controls.Add(txtReferencia);
            // 
            // lblTelefonoEtiqueta
            // 
            lblTelefonoEtiqueta.AutoSize = true;
            lblTelefonoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTelefonoEtiqueta.Location = new Point(15, 114);
            lblTelefonoEtiqueta.Name = "lblTelefonoEtiqueta";
            lblTelefonoEtiqueta.Text = "Teléfono";
            grpVisita.Controls.Add(lblTelefonoEtiqueta);
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(100, 110);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(107, 30);
            grpVisita.Controls.Add(txtTelefono);
            // 
            // lblFechaVisitaEtiqueta
            // 
            lblFechaVisitaEtiqueta.AutoSize = true;
            lblFechaVisitaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblFechaVisitaEtiqueta.Location = new Point(217, 114);
            lblFechaVisitaEtiqueta.Name = "lblFechaVisitaEtiqueta";
            lblFechaVisitaEtiqueta.Text = "Fecha";
            grpVisita.Controls.Add(lblFechaVisitaEtiqueta);
            // 
            // dtpFechaVisita
            // 
            dtpFechaVisita.Location = new Point(272, 110);
            dtpFechaVisita.Name = "dtpFechaVisita";
            dtpFechaVisita.Size = new Size(137, 30);
            dtpFechaVisita.Format = DateTimePickerFormat.Short;
            grpVisita.Controls.Add(dtpFechaVisita);
            // 
            // grpImporte
            // 
            grpImporte.Font = new Font("Segoe UI", 10F);
            grpImporte.ForeColor = Color.FromArgb(11, 61, 110);
            grpImporte.Location = new Point(467, 486);
            grpImporte.Name = "grpImporte";
            grpImporte.Text = "Importe";
            grpImporte.Padding = new Padding(10, 6, 10, 10);
            grpImporte.Size = new Size(241, 158);
            // 
            // lblSubtotalEtiqueta
            // 
            lblSubtotalEtiqueta.AutoSize = true;
            lblSubtotalEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblSubtotalEtiqueta.Location = new Point(15, 34);
            lblSubtotalEtiqueta.Name = "lblSubtotalEtiqueta";
            lblSubtotalEtiqueta.Text = "Subtotal";
            grpImporte.Controls.Add(lblSubtotalEtiqueta);
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = false;
            lblSubtotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.FromArgb(11, 61, 110);
            lblSubtotal.Location = new Point(105, 30);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(111, 30);
            lblSubtotal.Text = "S/ 0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleLeft;
            grpImporte.Controls.Add(lblSubtotal);
            // 
            // lblDescuentoEtiqueta
            // 
            lblDescuentoEtiqueta.AutoSize = true;
            lblDescuentoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDescuentoEtiqueta.Location = new Point(15, 74);
            lblDescuentoEtiqueta.Name = "lblDescuentoEtiqueta";
            lblDescuentoEtiqueta.Text = "Descuento";
            grpImporte.Controls.Add(lblDescuentoEtiqueta);
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = false;
            lblDescuento.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDescuento.ForeColor = Color.FromArgb(11, 61, 110);
            lblDescuento.Location = new Point(105, 70);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(111, 30);
            lblDescuento.Text = "S/ 0.00";
            lblDescuento.TextAlign = ContentAlignment.MiddleLeft;
            grpImporte.Controls.Add(lblDescuento);
            // 
            // lblTotalEtiqueta
            // 
            lblTotalEtiqueta.AutoSize = true;
            lblTotalEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTotalEtiqueta.Location = new Point(15, 114);
            lblTotalEtiqueta.Name = "lblTotalEtiqueta";
            lblTotalEtiqueta.Text = "Total";
            grpImporte.Controls.Add(lblTotalEtiqueta);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = false;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(11, 61, 110);
            lblTotal.Location = new Point(105, 110);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(111, 30);
            lblTotal.Text = "S/ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            grpImporte.Controls.Add(lblTotal);
            // 
            // grpIndicaciones
            // 
            grpIndicaciones.Font = new Font("Segoe UI", 10F);
            grpIndicaciones.ForeColor = Color.FromArgb(11, 61, 110);
            grpIndicaciones.Location = new Point(720, 486);
            grpIndicaciones.Name = "grpIndicaciones";
            grpIndicaciones.Text = "Indicaciones para el paciente";
            grpIndicaciones.Padding = new Padding(10, 6, 10, 10);
            grpIndicaciones.Size = new Size(338, 158);
            grpIndicaciones.Controls.Add(txtIndicaciones);
            // 
            // txtIndicaciones
            // 
            txtIndicaciones.BackColor = Color.White;
            txtIndicaciones.BorderStyle = BorderStyle.None;
            txtIndicaciones.Dock = DockStyle.Fill;
            txtIndicaciones.Font = new Font("Consolas", 9.5F);
            txtIndicaciones.ForeColor = Color.FromArgb(31, 35, 40);
            txtIndicaciones.Multiline = true;
            txtIndicaciones.Name = "txtIndicaciones";
            txtIndicaciones.ReadOnly = true;
            txtIndicaciones.ScrollBars = ScrollBars.Both;
            txtIndicaciones.WordWrap = false;
            txtIndicaciones.TabStop = false;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(170, 36);
            btnRegistrar.Text = "Registrar atención";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Margin = new Padding(6, 0, 0, 0);
            btnRegistrar.BackColor = Color.FromArgb(11, 61, 110);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnQuitar
            // 
            btnQuitar.Cursor = Cursors.Hand;
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(140, 36);
            btnQuitar.Text = "Quitar examen";
            btnQuitar.UseVisualStyleBackColor = false;
            btnQuitar.Margin = new Padding(6, 0, 0, 0);
            btnQuitar.BackColor = Color.White;
            btnQuitar.ForeColor = Color.FromArgb(11, 61, 110);
            btnQuitar.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnQuitar.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnImprimir
            // 
            btnImprimir.Cursor = Cursors.Hand;
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(180, 36);
            btnImprimir.Text = "Imprimir indicaciones";
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Margin = new Padding(6, 0, 0, 0);
            btnImprimir.BackColor = Color.White;
            btnImprimir.ForeColor = Color.FromArgb(11, 61, 110);
            btnImprimir.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnImprimir.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnLimpiar
            // 
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 36);
            btnLimpiar.Text = "Nueva atención";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Margin = new Padding(6, 0, 0, 0);
            btnLimpiar.BackColor = Color.FromArgb(229, 231, 235);
            btnLimpiar.ForeColor = Color.FromArgb(31, 35, 40);
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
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
            flpBotones.Controls.Add(btnLimpiar);
            flpBotones.Controls.Add(btnImprimir);
            flpBotones.Controls.Add(btnQuitar);
            flpBotones.Controls.Add(btnRegistrar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1080, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmRegistrarAtencion
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1080, 720);
            Controls.Add(grpIndicaciones);
            Controls.Add(grpImporte);
            Controls.Add(grpVisita);
            Controls.Add(grpExamenes);
            Controls.Add(grpBuscarExamen);
            Controls.Add(grpPaciente);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRegistrarAtencion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar atención";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpPaciente.ResumeLayout(false);
            grpPaciente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAyuno).EndInit();
            grpBuscarExamen.ResumeLayout(false);
            grpBuscarExamen.PerformLayout();
            grpExamenes.ResumeLayout(false);
            grpExamenes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExamenes).EndInit();
            grpVisita.ResumeLayout(false);
            grpVisita.PerformLayout();
            grpImporte.ResumeLayout(false);
            grpImporte.PerformLayout();
            grpIndicaciones.ResumeLayout(false);
            grpIndicaciones.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpPaciente;
        private Label lblDniEtiqueta;
        private TextBox txtDni;
        private Button btnBuscar;
        private Button btnPaciente;
        private Label lblPacienteEtiqueta;
        private TextBox txtPaciente;
        private Label lblSexoEdadEtiqueta;
        private TextBox txtSexoEdad;
        private Label lblModalidadEtiqueta;
        private RadioButton rdbSede;
        private RadioButton rdbDomicilio;
        private Label lblConvenioEtiqueta;
        private ComboBox cboConvenio;
        private Label lblAyunoEtiqueta;
        private NumericUpDown nudAyuno;
        private Label lblMedicamentosEtiqueta;
        private TextBox txtMedicamentos;
        private GroupBox grpBuscarExamen;
        private Label lblExamenEtiqueta;
        private TextBox txtExamen;
        private Button btnBuscarExamen;
        private Label lblExamenCboEtiqueta;
        private ComboBox cboExamen;
        private Button btnAgregar;
        private GroupBox grpExamenes;
        private DataGridView dgvExamenes;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colExamen;
        private DataGridViewTextBoxColumn colArea;
        private DataGridViewTextBoxColumn colAyuno;
        private DataGridViewTextBoxColumn colTarifa;
        private GroupBox grpVisita;
        private Label lblDireccionEtiqueta;
        private TextBox txtDireccion;
        private Label lblReferenciaEtiqueta;
        private TextBox txtReferencia;
        private Label lblTelefonoEtiqueta;
        private TextBox txtTelefono;
        private Label lblFechaVisitaEtiqueta;
        private DateTimePicker dtpFechaVisita;
        private GroupBox grpImporte;
        private Label lblSubtotalEtiqueta;
        private Label lblSubtotal;
        private Label lblDescuentoEtiqueta;
        private Label lblDescuento;
        private Label lblTotalEtiqueta;
        private Label lblTotal;
        private GroupBox grpIndicaciones;
        private TextBox txtIndicaciones;
        private Button btnRegistrar;
        private Button btnQuitar;
        private Button btnImprimir;
        private Button btnLimpiar;
        private Button btnCerrar;
    }
}
