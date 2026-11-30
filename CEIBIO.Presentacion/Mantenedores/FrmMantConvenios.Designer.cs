namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantConvenios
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
            grpConvenios = new GroupBox();
            dgvConvenios = new DataGridView();
            DataGridViewCellStyle estiloConvenios = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaConvenios = new DataGridViewCellStyle();
            colInstitucion = new DataGridViewTextBoxColumn();
            colDescuento = new DataGridViewTextBoxColumn();
            colInicio = new DataGridViewTextBoxColumn();
            colFin = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblInstitucionEtiqueta = new Label();
            txtInstitucion = new TextBox();
            lblDescuentoEtiqueta = new Label();
            nudDescuento = new NumericUpDown();
            lblInicioEtiqueta = new Label();
            dtpInicio = new DateTimePicker();
            lblFinEtiqueta = new Label();
            dtpFin = new DateTimePicker();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpConvenios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConvenios).BeginInit();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudDescuento).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(960, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Convenios";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Buscar";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(920, 78);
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
            // grpConvenios
            // 
            grpConvenios.Font = new Font("Segoe UI", 10F);
            grpConvenios.ForeColor = Color.FromArgb(11, 61, 110);
            grpConvenios.Location = new Point(20, 154);
            grpConvenios.Name = "grpConvenios";
            grpConvenios.Text = "Convenios";
            grpConvenios.Padding = new Padding(10, 6, 10, 10);
            grpConvenios.Size = new Size(920, 230);
            grpConvenios.Controls.Add(dgvConvenios);
            // 
            // colInstitucion
            // 
            colInstitucion.HeaderText = "Institución";
            colInstitucion.Name = "colInstitucion";
            colInstitucion.FillWeight = 150F;
            colInstitucion.MinimumWidth = 92;
            colInstitucion.ReadOnly = true;
            colInstitucion.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colDescuento
            // 
            colDescuento.HeaderText = "Descuento";
            colDescuento.Name = "colDescuento";
            colDescuento.FillWeight = 40F;
            colDescuento.MinimumWidth = 94;
            colDescuento.ReadOnly = true;
            colDescuento.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colInicio
            // 
            colInicio.HeaderText = "Inicio";
            colInicio.Name = "colInicio";
            colInicio.FillWeight = 50F;
            colInicio.MinimumWidth = 58;
            colInicio.ReadOnly = true;
            colInicio.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFin
            // 
            colFin.HeaderText = "Fin";
            colFin.Name = "colFin";
            colFin.FillWeight = 50F;
            colFin.MinimumWidth = 42;
            colFin.ReadOnly = true;
            colFin.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvConvenios
            // 
            estiloConvenios.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloConvenios.BackColor = Color.FromArgb(11, 61, 110);
            estiloConvenios.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloConvenios.ForeColor = Color.White;
            estiloConvenios.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloConvenios.SelectionForeColor = Color.White;
            estiloConvenios.WrapMode = DataGridViewTriState.False;
            estiloConvenios.Padding = new Padding(4, 0, 4, 0);
            alternaConvenios.BackColor = Color.FromArgb(246, 249, 252);
            dgvConvenios.AllowUserToAddRows = false;
            dgvConvenios.AllowUserToDeleteRows = false;
            dgvConvenios.AllowUserToResizeRows = false;
            dgvConvenios.AlternatingRowsDefaultCellStyle = alternaConvenios;
            dgvConvenios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvConvenios.BackgroundColor = Color.White;
            dgvConvenios.BorderStyle = BorderStyle.None;
            dgvConvenios.ColumnHeadersDefaultCellStyle = estiloConvenios;
            dgvConvenios.ColumnHeadersHeight = 34;
            dgvConvenios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvConvenios.Columns.AddRange(new DataGridViewColumn[] { colInstitucion, colDescuento, colInicio, colFin, colEstado });
            dgvConvenios.Dock = DockStyle.Fill;
            dgvConvenios.EnableHeadersVisualStyles = false;
            dgvConvenios.Font = new Font("Segoe UI", 9.5F);
            dgvConvenios.ForeColor = Color.FromArgb(31, 35, 40);
            dgvConvenios.MultiSelect = false;
            dgvConvenios.Name = "dgvConvenios";
            dgvConvenios.ReadOnly = true;
            dgvConvenios.RowHeadersVisible = false;
            dgvConvenios.RowTemplate.Height = 30;
            dgvConvenios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvConvenios.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 396);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del convenio";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(920, 118);
            // 
            // lblInstitucionEtiqueta
            // 
            lblInstitucionEtiqueta.AutoSize = true;
            lblInstitucionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblInstitucionEtiqueta.Location = new Point(15, 34);
            lblInstitucionEtiqueta.Name = "lblInstitucionEtiqueta";
            lblInstitucionEtiqueta.Text = "Institución";
            grpDatos.Controls.Add(lblInstitucionEtiqueta);
            // 
            // txtInstitucion
            // 
            txtInstitucion.BorderStyle = BorderStyle.FixedSingle;
            txtInstitucion.Location = new Point(98, 30);
            txtInstitucion.Name = "txtInstitucion";
            txtInstitucion.Size = new Size(352, 30);
            txtInstitucion.MaxLength = 120;
            grpDatos.Controls.Add(txtInstitucion);
            // 
            // lblDescuentoEtiqueta
            // 
            lblDescuentoEtiqueta.AutoSize = true;
            lblDescuentoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDescuentoEtiqueta.Location = new Point(460, 34);
            lblDescuentoEtiqueta.Name = "lblDescuentoEtiqueta";
            lblDescuentoEtiqueta.Text = "Descuento (%)";
            grpDatos.Controls.Add(lblDescuentoEtiqueta);
            // 
            // nudDescuento
            // 
            nudDescuento.Location = new Point(573, 30);
            nudDescuento.Name = "nudDescuento";
            nudDescuento.Size = new Size(130, 30);
            nudDescuento.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudDescuento.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudDescuento.DecimalPlaces = 2;
            nudDescuento.TextAlign = HorizontalAlignment.Right;
            nudDescuento.ThousandsSeparator = false;
            grpDatos.Controls.Add(nudDescuento);
            // 
            // lblInicioEtiqueta
            // 
            lblInicioEtiqueta.AutoSize = true;
            lblInicioEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblInicioEtiqueta.Location = new Point(15, 74);
            lblInicioEtiqueta.Name = "lblInicioEtiqueta";
            lblInicioEtiqueta.Text = "Inicio";
            grpDatos.Controls.Add(lblInicioEtiqueta);
            // 
            // dtpInicio
            // 
            dtpInicio.Location = new Point(98, 70);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(150, 30);
            dtpInicio.Format = DateTimePickerFormat.Short;
            grpDatos.Controls.Add(dtpInicio);
            // 
            // lblFinEtiqueta
            // 
            lblFinEtiqueta.AutoSize = true;
            lblFinEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblFinEtiqueta.Location = new Point(460, 74);
            lblFinEtiqueta.Name = "lblFinEtiqueta";
            lblFinEtiqueta.Text = "Fin";
            grpDatos.Controls.Add(lblFinEtiqueta);
            // 
            // dtpFin
            // 
            dtpFin.Location = new Point(573, 70);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(150, 30);
            dtpFin.Format = DateTimePickerFormat.Short;
            grpDatos.Controls.Add(dtpFin);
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
            flpBotones.Size = new Size(960, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmMantConvenios
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(960, 590);
            Controls.Add(grpDatos);
            Controls.Add(grpConvenios);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantConvenios";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Convenios";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpConvenios.ResumeLayout(false);
            grpConvenios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvConvenios).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudDescuento).EndInit();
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
        private GroupBox grpConvenios;
        private DataGridView dgvConvenios;
        private DataGridViewTextBoxColumn colInstitucion;
        private DataGridViewTextBoxColumn colDescuento;
        private DataGridViewTextBoxColumn colInicio;
        private DataGridViewTextBoxColumn colFin;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblInstitucionEtiqueta;
        private TextBox txtInstitucion;
        private Label lblDescuentoEtiqueta;
        private NumericUpDown nudDescuento;
        private Label lblInicioEtiqueta;
        private DateTimePicker dtpInicio;
        private Label lblFinEtiqueta;
        private DateTimePicker dtpFin;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnCerrar;
    }
}
