namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantPacientes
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
            grpPacientes = new GroupBox();
            dgvPacientes = new DataGridView();
            DataGridViewCellStyle estiloPacientes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaPacientes = new DataGridViewCellStyle();
            colDni = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colSexo = new DataGridViewTextBoxColumn();
            colEdad = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colDireccion = new DataGridViewTextBoxColumn();
            colRegistro = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblDniEtiqueta = new Label();
            txtDni = new TextBox();
            lblSexoEtiqueta = new Label();
            cboSexo = new ComboBox();
            lblNombresEtiqueta = new Label();
            txtNombres = new TextBox();
            lblApellidosEtiqueta = new Label();
            txtApellidos = new TextBox();
            lblNacimientoEtiqueta = new Label();
            dtpNacimiento = new DateTimePicker();
            lblEdadEtiqueta = new Label();
            txtEdad = new TextBox();
            lblTelefonoEtiqueta = new Label();
            txtTelefono = new TextBox();
            lblRegistroEtiqueta = new Label();
            txtRegistro = new TextBox();
            lblDireccionEtiqueta = new Label();
            txtDireccion = new TextBox();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnUsar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpPacientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).BeginInit();
            grpDatos.SuspendLayout();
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
            lblTitulo.Text = "Pacientes";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Buscar";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(1020, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "DNI, nombre o apellido";
            grpFiltro.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(179, 30);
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
            btnBuscar.Location = new Point(487, 27);
            btnBuscar.Margin = new Padding(0);
            grpFiltro.Controls.Add(btnBuscar);
            // 
            // grpPacientes
            // 
            grpPacientes.Font = new Font("Segoe UI", 10F);
            grpPacientes.ForeColor = Color.FromArgb(11, 61, 110);
            grpPacientes.Location = new Point(20, 154);
            grpPacientes.Name = "grpPacientes";
            grpPacientes.Text = "Pacientes registrados";
            grpPacientes.Padding = new Padding(10, 6, 10, 10);
            grpPacientes.Size = new Size(1020, 220);
            grpPacientes.Controls.Add(dgvPacientes);
            // 
            // colDni
            // 
            colDni.HeaderText = "DNI";
            colDni.Name = "colDni";
            colDni.FillWeight = 45F;
            colDni.MinimumWidth = 47;
            colDni.ReadOnly = true;
            colDni.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colPaciente
            // 
            colPaciente.HeaderText = "Paciente";
            colPaciente.Name = "colPaciente";
            colPaciente.FillWeight = 140F;
            colPaciente.MinimumWidth = 80;
            colPaciente.ReadOnly = true;
            colPaciente.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSexo
            // 
            colSexo.HeaderText = "Sexo";
            colSexo.Name = "colSexo";
            colSexo.FillWeight = 50F;
            colSexo.MinimumWidth = 55;
            colSexo.ReadOnly = true;
            colSexo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEdad
            // 
            colEdad.HeaderText = "Edad";
            colEdad.Name = "colEdad";
            colEdad.FillWeight = 30F;
            colEdad.MinimumWidth = 56;
            colEdad.ReadOnly = true;
            colEdad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTelefono
            // 
            colTelefono.HeaderText = "Teléfono";
            colTelefono.Name = "colTelefono";
            colTelefono.FillWeight = 50F;
            colTelefono.MinimumWidth = 80;
            colTelefono.ReadOnly = true;
            colTelefono.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDireccion
            // 
            colDireccion.HeaderText = "Dirección";
            colDireccion.Name = "colDireccion";
            colDireccion.FillWeight = 120F;
            colDireccion.MinimumWidth = 85;
            colDireccion.ReadOnly = true;
            colDireccion.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colRegistro
            // 
            colRegistro.HeaderText = "Registrado";
            colRegistro.Name = "colRegistro";
            colRegistro.FillWeight = 55F;
            colRegistro.MinimumWidth = 94;
            colRegistro.ReadOnly = true;
            colRegistro.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.FillWeight = 55F;
            colEstado.MinimumWidth = 68;
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvPacientes
            // 
            estiloPacientes.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloPacientes.BackColor = Color.FromArgb(11, 61, 110);
            estiloPacientes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloPacientes.ForeColor = Color.White;
            estiloPacientes.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloPacientes.SelectionForeColor = Color.White;
            estiloPacientes.WrapMode = DataGridViewTriState.False;
            estiloPacientes.Padding = new Padding(4, 0, 4, 0);
            alternaPacientes.BackColor = Color.FromArgb(246, 249, 252);
            dgvPacientes.AllowUserToAddRows = false;
            dgvPacientes.AllowUserToDeleteRows = false;
            dgvPacientes.AllowUserToResizeRows = false;
            dgvPacientes.AlternatingRowsDefaultCellStyle = alternaPacientes;
            dgvPacientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPacientes.BackgroundColor = Color.White;
            dgvPacientes.BorderStyle = BorderStyle.None;
            dgvPacientes.ColumnHeadersDefaultCellStyle = estiloPacientes;
            dgvPacientes.ColumnHeadersHeight = 34;
            dgvPacientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPacientes.Columns.AddRange(new DataGridViewColumn[] { colDni, colPaciente, colSexo, colEdad, colTelefono, colDireccion, colRegistro, colEstado });
            dgvPacientes.Dock = DockStyle.Fill;
            dgvPacientes.EnableHeadersVisualStyles = false;
            dgvPacientes.Font = new Font("Segoe UI", 9.5F);
            dgvPacientes.ForeColor = Color.FromArgb(31, 35, 40);
            dgvPacientes.MultiSelect = false;
            dgvPacientes.Name = "dgvPacientes";
            dgvPacientes.ReadOnly = true;
            dgvPacientes.RowHeadersVisible = false;
            dgvPacientes.RowTemplate.Height = 30;
            dgvPacientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPacientes.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 386);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del paciente";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(1020, 238);
            // 
            // lblDniEtiqueta
            // 
            lblDniEtiqueta.AutoSize = true;
            lblDniEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDniEtiqueta.Location = new Point(15, 34);
            lblDniEtiqueta.Name = "lblDniEtiqueta";
            lblDniEtiqueta.Text = "DNI";
            grpDatos.Controls.Add(lblDniEtiqueta);
            // 
            // txtDni
            // 
            txtDni.BorderStyle = BorderStyle.FixedSingle;
            txtDni.Location = new Point(165, 30);
            txtDni.Name = "txtDni";
            txtDni.Size = new Size(140, 30);
            txtDni.MaxLength = 8;
            grpDatos.Controls.Add(txtDni);
            // 
            // lblSexoEtiqueta
            // 
            lblSexoEtiqueta.AutoSize = true;
            lblSexoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblSexoEtiqueta.Location = new Point(510, 34);
            lblSexoEtiqueta.Name = "lblSexoEtiqueta";
            lblSexoEtiqueta.Text = "Sexo";
            grpDatos.Controls.Add(lblSexoEtiqueta);
            // 
            // cboSexo
            // 
            cboSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSexo.FormattingEnabled = true;
            cboSexo.Location = new Point(611, 30);
            cboSexo.Name = "cboSexo";
            cboSexo.Size = new Size(180, 31);
            grpDatos.Controls.Add(cboSexo);
            // 
            // lblNombresEtiqueta
            // 
            lblNombresEtiqueta.AutoSize = true;
            lblNombresEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblNombresEtiqueta.Location = new Point(15, 74);
            lblNombresEtiqueta.Name = "lblNombresEtiqueta";
            lblNombresEtiqueta.Text = "Nombres";
            grpDatos.Controls.Add(lblNombresEtiqueta);
            // 
            // txtNombres
            // 
            txtNombres.BorderStyle = BorderStyle.FixedSingle;
            txtNombres.Location = new Point(165, 70);
            txtNombres.Name = "txtNombres";
            txtNombres.Size = new Size(335, 30);
            txtNombres.MaxLength = 80;
            grpDatos.Controls.Add(txtNombres);
            // 
            // lblApellidosEtiqueta
            // 
            lblApellidosEtiqueta.AutoSize = true;
            lblApellidosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblApellidosEtiqueta.Location = new Point(510, 74);
            lblApellidosEtiqueta.Name = "lblApellidosEtiqueta";
            lblApellidosEtiqueta.Text = "Apellidos";
            grpDatos.Controls.Add(lblApellidosEtiqueta);
            // 
            // txtApellidos
            // 
            txtApellidos.BorderStyle = BorderStyle.FixedSingle;
            txtApellidos.Location = new Point(611, 70);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(384, 30);
            txtApellidos.MaxLength = 80;
            grpDatos.Controls.Add(txtApellidos);
            // 
            // lblNacimientoEtiqueta
            // 
            lblNacimientoEtiqueta.AutoSize = true;
            lblNacimientoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblNacimientoEtiqueta.Location = new Point(15, 114);
            lblNacimientoEtiqueta.Name = "lblNacimientoEtiqueta";
            lblNacimientoEtiqueta.Text = "Fecha de nacimiento";
            grpDatos.Controls.Add(lblNacimientoEtiqueta);
            // 
            // dtpNacimiento
            // 
            dtpNacimiento.Location = new Point(165, 110);
            dtpNacimiento.Name = "dtpNacimiento";
            dtpNacimiento.Size = new Size(150, 30);
            dtpNacimiento.Format = DateTimePickerFormat.Short;
            grpDatos.Controls.Add(dtpNacimiento);
            // 
            // lblEdadEtiqueta
            // 
            lblEdadEtiqueta.AutoSize = true;
            lblEdadEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblEdadEtiqueta.Location = new Point(510, 114);
            lblEdadEtiqueta.Name = "lblEdadEtiqueta";
            lblEdadEtiqueta.Text = "Edad";
            grpDatos.Controls.Add(lblEdadEtiqueta);
            // 
            // txtEdad
            // 
            txtEdad.BorderStyle = BorderStyle.FixedSingle;
            txtEdad.Location = new Point(611, 110);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(120, 30);
            txtEdad.ReadOnly = true;
            txtEdad.BackColor = Color.FromArgb(243, 244, 246);
            txtEdad.TabStop = false;
            grpDatos.Controls.Add(txtEdad);
            // 
            // lblTelefonoEtiqueta
            // 
            lblTelefonoEtiqueta.AutoSize = true;
            lblTelefonoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTelefonoEtiqueta.Location = new Point(15, 154);
            lblTelefonoEtiqueta.Name = "lblTelefonoEtiqueta";
            lblTelefonoEtiqueta.Text = "Teléfono";
            grpDatos.Controls.Add(lblTelefonoEtiqueta);
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(165, 150);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(140, 30);
            txtTelefono.MaxLength = 9;
            grpDatos.Controls.Add(txtTelefono);
            // 
            // lblRegistroEtiqueta
            // 
            lblRegistroEtiqueta.AutoSize = true;
            lblRegistroEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblRegistroEtiqueta.Location = new Point(510, 154);
            lblRegistroEtiqueta.Name = "lblRegistroEtiqueta";
            lblRegistroEtiqueta.Text = "Registrado el";
            grpDatos.Controls.Add(lblRegistroEtiqueta);
            // 
            // txtRegistro
            // 
            txtRegistro.BorderStyle = BorderStyle.FixedSingle;
            txtRegistro.Location = new Point(611, 150);
            txtRegistro.Name = "txtRegistro";
            txtRegistro.Size = new Size(160, 30);
            txtRegistro.ReadOnly = true;
            txtRegistro.BackColor = Color.FromArgb(243, 244, 246);
            txtRegistro.TabStop = false;
            grpDatos.Controls.Add(txtRegistro);
            // 
            // lblDireccionEtiqueta
            // 
            lblDireccionEtiqueta.AutoSize = true;
            lblDireccionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDireccionEtiqueta.Location = new Point(15, 194);
            lblDireccionEtiqueta.Name = "lblDireccionEtiqueta";
            lblDireccionEtiqueta.Text = "Dirección";
            grpDatos.Controls.Add(lblDireccionEtiqueta);
            // 
            // txtDireccion
            // 
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Location = new Point(165, 190);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(830, 30);
            txtDireccion.MaxLength = 150;
            grpDatos.Controls.Add(txtDireccion);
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
            // btnUsar
            // 
            btnUsar.Cursor = Cursors.Hand;
            btnUsar.FlatStyle = FlatStyle.Flat;
            btnUsar.Name = "btnUsar";
            btnUsar.Size = new Size(170, 36);
            btnUsar.Text = "Usar este paciente";
            btnUsar.UseVisualStyleBackColor = false;
            btnUsar.Margin = new Padding(6, 0, 0, 0);
            btnUsar.BackColor = Color.FromArgb(11, 61, 110);
            btnUsar.ForeColor = Color.White;
            btnUsar.FlatAppearance.BorderSize = 0;
            btnUsar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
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
            flpBotones.Controls.Add(btnUsar);
            flpBotones.Controls.Add(btnInhabilitar);
            flpBotones.Controls.Add(btnCancelar);
            flpBotones.Controls.Add(btnGuardar);
            flpBotones.Controls.Add(btnEditar);
            flpBotones.Controls.Add(btnNuevo);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1060, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmMantPacientes
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1060, 700);
            Controls.Add(grpDatos);
            Controls.Add(grpPacientes);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantPacientes";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Pacientes";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpPacientes.ResumeLayout(false);
            grpPacientes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPacientes).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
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
        private GroupBox grpPacientes;
        private DataGridView dgvPacientes;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colSexo;
        private DataGridViewTextBoxColumn colEdad;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colDireccion;
        private DataGridViewTextBoxColumn colRegistro;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblDniEtiqueta;
        private TextBox txtDni;
        private Label lblSexoEtiqueta;
        private ComboBox cboSexo;
        private Label lblNombresEtiqueta;
        private TextBox txtNombres;
        private Label lblApellidosEtiqueta;
        private TextBox txtApellidos;
        private Label lblNacimientoEtiqueta;
        private DateTimePicker dtpNacimiento;
        private Label lblEdadEtiqueta;
        private TextBox txtEdad;
        private Label lblTelefonoEtiqueta;
        private TextBox txtTelefono;
        private Label lblRegistroEtiqueta;
        private TextBox txtRegistro;
        private Label lblDireccionEtiqueta;
        private TextBox txtDireccion;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnUsar;
        private Button btnCerrar;
    }
}
