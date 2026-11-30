namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantExamenes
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
            lblBuscarEtiqueta = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            grpExamenes = new GroupBox();
            dgvExamenes = new DataGridView();
            DataGridViewCellStyle estiloExamenes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaExamenes = new DataGridViewCellStyle();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colArea = new DataGridViewTextBoxColumn();
            colMuestra = new DataGridViewTextBoxColumn();
            colTarifa = new DataGridViewTextBoxColumn();
            colAyuno = new DataGridViewTextBoxColumn();
            colTubos = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblCodigoEtiqueta = new Label();
            txtCodigo = new TextBox();
            lblNombreEtiqueta = new Label();
            txtNombre = new TextBox();
            lblAreaEtiqueta = new Label();
            cboArea = new ComboBox();
            lblTipoMuestraEtiqueta = new Label();
            cboTipoMuestra = new ComboBox();
            lblTarifaEtiqueta = new Label();
            nudTarifa = new NumericUpDown();
            lblAyunoEtiqueta = new Label();
            nudAyuno = new NumericUpDown();
            lblIndicacionesEtiqueta = new Label();
            txtIndicaciones = new TextBox();
            lblTubosEtiqueta = new Label();
            clbTubos = new CheckedListBox();
            lblEquiposEtiqueta = new Label();
            clbEquipos = new CheckedListBox();
            colEquipos = new DataGridViewTextBoxColumn();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpExamenes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExamenes).BeginInit();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTarifa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAyuno).BeginInit();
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
            lblTitulo.Text = "Exámenes";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Buscar";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(1060, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "Texto";
            grpFiltro.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(85, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(300, 30);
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
            btnBuscar.Location = new Point(393, 27);
            btnBuscar.Margin = new Padding(0);
            grpFiltro.Controls.Add(btnBuscar);
            // 
            // grpExamenes
            // 
            grpExamenes.Font = new Font("Segoe UI", 10F);
            grpExamenes.ForeColor = Color.FromArgb(11, 61, 110);
            grpExamenes.Location = new Point(20, 154);
            grpExamenes.Name = "grpExamenes";
            grpExamenes.Text = "Catálogo de exámenes";
            grpExamenes.Padding = new Padding(10, 6, 10, 10);
            grpExamenes.Size = new Size(1060, 180);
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
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.FillWeight = 150F;
            colNombre.MinimumWidth = 75;
            colNombre.ReadOnly = true;
            colNombre.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colMuestra
            // 
            colMuestra.HeaderText = "Muestra";
            colMuestra.Name = "colMuestra";
            colMuestra.FillWeight = 50F;
            colMuestra.MinimumWidth = 77;
            colMuestra.ReadOnly = true;
            colMuestra.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTarifa
            // 
            colTarifa.HeaderText = "Tarifa";
            colTarifa.Name = "colTarifa";
            colTarifa.FillWeight = 40F;
            colTarifa.MinimumWidth = 60;
            colTarifa.ReadOnly = true;
            colTarifa.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAyuno
            // 
            colAyuno.HeaderText = "Ayuno";
            colAyuno.Name = "colAyuno";
            colAyuno.FillWeight = 45F;
            colAyuno.MinimumWidth = 65;
            colAyuno.ReadOnly = true;
            colAyuno.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTubos
            // 
            colTubos.HeaderText = "Tubos";
            colTubos.Name = "colTubos";
            colTubos.FillWeight = 110F;
            colTubos.MinimumWidth = 63;
            colTubos.ReadOnly = true;
            colTubos.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEquipos
            // 
            colEquipos.HeaderText = "Equipos";
            colEquipos.Name = "colEquipos";
            colEquipos.FillWeight = 110F;
            colEquipos.MinimumWidth = 75;
            colEquipos.ReadOnly = true;
            colEquipos.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.FillWeight = 50F;
            colEstado.MinimumWidth = 68;
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            dgvExamenes.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colArea, colMuestra, colTarifa, colAyuno, colTubos, colEquipos, colEstado });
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
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 346);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del examen";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(1060, 288);
            // 
            // lblCodigoEtiqueta
            // 
            lblCodigoEtiqueta.AutoSize = true;
            lblCodigoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblCodigoEtiqueta.Location = new Point(15, 34);
            lblCodigoEtiqueta.Name = "lblCodigoEtiqueta";
            lblCodigoEtiqueta.Text = "Código";
            grpDatos.Controls.Add(lblCodigoEtiqueta);
            // 
            // txtCodigo
            // 
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Location = new Point(113, 30);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(140, 30);
            txtCodigo.MaxLength = 10;
            grpDatos.Controls.Add(txtCodigo);
            // 
            // lblNombreEtiqueta
            // 
            lblNombreEtiqueta.AutoSize = true;
            lblNombreEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblNombreEtiqueta.Location = new Point(530, 34);
            lblNombreEtiqueta.Name = "lblNombreEtiqueta";
            lblNombreEtiqueta.Text = "Nombre";
            grpDatos.Controls.Add(lblNombreEtiqueta);
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(652, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(383, 30);
            txtNombre.MaxLength = 100;
            grpDatos.Controls.Add(txtNombre);
            // 
            // lblAreaEtiqueta
            // 
            lblAreaEtiqueta.AutoSize = true;
            lblAreaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblAreaEtiqueta.Location = new Point(15, 74);
            lblAreaEtiqueta.Name = "lblAreaEtiqueta";
            lblAreaEtiqueta.Text = "Área";
            grpDatos.Controls.Add(lblAreaEtiqueta);
            // 
            // cboArea
            // 
            cboArea.DropDownStyle = ComboBoxStyle.DropDownList;
            cboArea.FormattingEnabled = true;
            cboArea.Location = new Point(113, 70);
            cboArea.Name = "cboArea";
            cboArea.Size = new Size(407, 31);
            grpDatos.Controls.Add(cboArea);
            // 
            // lblTipoMuestraEtiqueta
            // 
            lblTipoMuestraEtiqueta.AutoSize = true;
            lblTipoMuestraEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTipoMuestraEtiqueta.Location = new Point(530, 74);
            lblTipoMuestraEtiqueta.Name = "lblTipoMuestraEtiqueta";
            lblTipoMuestraEtiqueta.Text = "Tipo de muestra";
            grpDatos.Controls.Add(lblTipoMuestraEtiqueta);
            // 
            // cboTipoMuestra
            // 
            cboTipoMuestra.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoMuestra.FormattingEnabled = true;
            cboTipoMuestra.Location = new Point(652, 70);
            cboTipoMuestra.Name = "cboTipoMuestra";
            cboTipoMuestra.Size = new Size(383, 31);
            grpDatos.Controls.Add(cboTipoMuestra);
            // 
            // lblTarifaEtiqueta
            // 
            lblTarifaEtiqueta.AutoSize = true;
            lblTarifaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTarifaEtiqueta.Location = new Point(15, 114);
            lblTarifaEtiqueta.Name = "lblTarifaEtiqueta";
            lblTarifaEtiqueta.Text = "Tarifa (S/)";
            grpDatos.Controls.Add(lblTarifaEtiqueta);
            // 
            // nudTarifa
            // 
            nudTarifa.Location = new Point(113, 110);
            nudTarifa.Name = "nudTarifa";
            nudTarifa.Size = new Size(130, 30);
            nudTarifa.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudTarifa.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            nudTarifa.DecimalPlaces = 2;
            nudTarifa.TextAlign = HorizontalAlignment.Right;
            nudTarifa.ThousandsSeparator = false;
            grpDatos.Controls.Add(nudTarifa);
            // 
            // lblAyunoEtiqueta
            // 
            lblAyunoEtiqueta.AutoSize = true;
            lblAyunoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblAyunoEtiqueta.Location = new Point(530, 114);
            lblAyunoEtiqueta.Name = "lblAyunoEtiqueta";
            lblAyunoEtiqueta.Text = "Horas de ayuno";
            grpDatos.Controls.Add(lblAyunoEtiqueta);
            // 
            // nudAyuno
            // 
            nudAyuno.Location = new Point(652, 110);
            nudAyuno.Name = "nudAyuno";
            nudAyuno.Size = new Size(130, 30);
            nudAyuno.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudAyuno.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
            nudAyuno.DecimalPlaces = 0;
            nudAyuno.TextAlign = HorizontalAlignment.Right;
            nudAyuno.ThousandsSeparator = false;
            grpDatos.Controls.Add(nudAyuno);
            // 
            // lblIndicacionesEtiqueta
            // 
            lblIndicacionesEtiqueta.AutoSize = true;
            lblIndicacionesEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblIndicacionesEtiqueta.Location = new Point(15, 154);
            lblIndicacionesEtiqueta.Name = "lblIndicacionesEtiqueta";
            lblIndicacionesEtiqueta.Text = "Indicaciones";
            grpDatos.Controls.Add(lblIndicacionesEtiqueta);
            // 
            // txtIndicaciones
            // 
            txtIndicaciones.BorderStyle = BorderStyle.FixedSingle;
            txtIndicaciones.Location = new Point(113, 150);
            txtIndicaciones.Name = "txtIndicaciones";
            txtIndicaciones.Multiline = true;
            txtIndicaciones.ScrollBars = ScrollBars.Vertical;
            txtIndicaciones.Size = new Size(922, 40);
            txtIndicaciones.MaxLength = 200;
            grpDatos.Controls.Add(txtIndicaciones);
            // 
            // lblTubosEtiqueta
            // 
            lblTubosEtiqueta.AutoSize = true;
            lblTubosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTubosEtiqueta.Location = new Point(15, 204);
            lblTubosEtiqueta.Name = "lblTubosEtiqueta";
            lblTubosEtiqueta.Text = "Tubos";
            grpDatos.Controls.Add(lblTubosEtiqueta);
            // 
            // clbTubos
            // 
            clbTubos.CheckOnClick = true;
            clbTubos.FormattingEnabled = true;
            clbTubos.Location = new Point(113, 200);
            clbTubos.Name = "clbTubos";
            clbTubos.Size = new Size(407, 70);
            clbTubos.BorderStyle = BorderStyle.FixedSingle;
            grpDatos.Controls.Add(clbTubos);
            // 
            // lblEquiposEtiqueta
            // 
            lblEquiposEtiqueta.AutoSize = true;
            lblEquiposEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblEquiposEtiqueta.Location = new Point(530, 204);
            lblEquiposEtiqueta.Name = "lblEquiposEtiqueta";
            lblEquiposEtiqueta.Text = "Equipos";
            grpDatos.Controls.Add(lblEquiposEtiqueta);
            // 
            // clbEquipos
            // 
            clbEquipos.CheckOnClick = true;
            clbEquipos.FormattingEnabled = true;
            clbEquipos.Location = new Point(652, 200);
            clbEquipos.Name = "clbEquipos";
            clbEquipos.Size = new Size(383, 70);
            clbEquipos.BorderStyle = BorderStyle.FixedSingle;
            grpDatos.Controls.Add(clbEquipos);
            // 
            // btnNuevo
            // 
            btnNuevo.Cursor = Cursors.Hand;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(110, 36);
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Margin = new Padding(6, 0, 0, 0);
            btnNuevo.BackColor = Color.White;
            btnNuevo.ForeColor = Color.FromArgb(11, 61, 110);
            btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnEditar
            // 
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 36);
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Margin = new Padding(6, 0, 0, 0);
            btnEditar.BackColor = Color.White;
            btnEditar.ForeColor = Color.FromArgb(11, 61, 110);
            btnEditar.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnEditar.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnGuardar
            // 
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 36);
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Margin = new Padding(6, 0, 0, 0);
            btnGuardar.BackColor = Color.FromArgb(11, 61, 110);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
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
            // btnInhabilitar
            // 
            btnInhabilitar.Cursor = Cursors.Hand;
            btnInhabilitar.FlatStyle = FlatStyle.Flat;
            btnInhabilitar.Name = "btnInhabilitar";
            btnInhabilitar.Size = new Size(120, 36);
            btnInhabilitar.Text = "Inhabilitar";
            btnInhabilitar.UseVisualStyleBackColor = false;
            btnInhabilitar.Margin = new Padding(6, 0, 0, 0);
            btnInhabilitar.BackColor = Color.FromArgb(180, 35, 24);
            btnInhabilitar.ForeColor = Color.White;
            btnInhabilitar.FlatAppearance.BorderSize = 0;
            btnInhabilitar.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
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
            flpBotones.Controls.Add(btnInhabilitar);
            flpBotones.Controls.Add(btnCancelar);
            flpBotones.Controls.Add(btnGuardar);
            flpBotones.Controls.Add(btnEditar);
            flpBotones.Controls.Add(btnNuevo);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1100, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmMantExamenes
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1100, 710);
            Controls.Add(grpDatos);
            Controls.Add(grpExamenes);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantExamenes";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Exámenes";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpExamenes.ResumeLayout(false);
            grpExamenes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExamenes).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTarifa).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAyuno).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpFiltro;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private GroupBox grpExamenes;
        private DataGridView dgvExamenes;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colArea;
        private DataGridViewTextBoxColumn colMuestra;
        private DataGridViewTextBoxColumn colTarifa;
        private DataGridViewTextBoxColumn colAyuno;
        private DataGridViewTextBoxColumn colTubos;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblCodigoEtiqueta;
        private TextBox txtCodigo;
        private Label lblNombreEtiqueta;
        private TextBox txtNombre;
        private Label lblAreaEtiqueta;
        private ComboBox cboArea;
        private Label lblTipoMuestraEtiqueta;
        private ComboBox cboTipoMuestra;
        private Label lblTarifaEtiqueta;
        private NumericUpDown nudTarifa;
        private Label lblAyunoEtiqueta;
        private NumericUpDown nudAyuno;
        private Label lblIndicacionesEtiqueta;
        private TextBox txtIndicaciones;
        private Label lblTubosEtiqueta;
        private CheckedListBox clbTubos;
        private Label lblEquiposEtiqueta;
        private CheckedListBox clbEquipos;
        private DataGridViewTextBoxColumn colEquipos;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnCerrar;
    }
}
