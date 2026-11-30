namespace CEIBIO.Presentacion.Admision
{
    partial class FrmVisitas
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
            grpVisitas = new GroupBox();
            dgvVisitas = new DataGridView();
            DataGridViewCellStyle estiloVisitas = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaVisitas = new DataGridViewCellStyle();
            colAtencion = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDireccion = new DataGridViewTextBoxColumn();
            colTelefono = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colMotivo = new DataGridViewTextBoxColumn();
            grpReprogramar = new GroupBox();
            lblDireccionEtiqueta = new Label();
            txtDireccion = new TextBox();
            lblReferenciaEtiqueta = new Label();
            txtReferencia = new TextBox();
            lblTelefonoEtiqueta = new Label();
            txtTelefono = new TextBox();
            lblFechaEtiqueta = new Label();
            dtpFecha = new DateTimePicker();
            lblMotivoEtiqueta = new Label();
            txtMotivo = new TextBox();
            btnReprogramar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpVisitas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).BeginInit();
            grpReprogramar.SuspendLayout();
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
            lblTitulo.Text = "Visitas domiciliarias";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Filtro";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(1020, 118);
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
            dtpDesde.Location = new Point(127, 30);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(150, 30);
            dtpDesde.Format = DateTimePickerFormat.Short;
            grpFiltro.Controls.Add(dtpDesde);
            // 
            // lblHastaEtiqueta
            // 
            lblHastaEtiqueta.AutoSize = true;
            lblHastaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblHastaEtiqueta.Location = new Point(345, 34);
            lblHastaEtiqueta.Name = "lblHastaEtiqueta";
            lblHastaEtiqueta.Text = "Hasta";
            grpFiltro.Controls.Add(lblHastaEtiqueta);
            // 
            // dtpHasta
            // 
            dtpHasta.Location = new Point(415, 30);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(150, 30);
            dtpHasta.Format = DateTimePickerFormat.Short;
            grpFiltro.Controls.Add(dtpHasta);
            // 
            // lblEstadoEtiqueta
            // 
            lblEstadoEtiqueta.AutoSize = true;
            lblEstadoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblEstadoEtiqueta.Location = new Point(675, 34);
            lblEstadoEtiqueta.Name = "lblEstadoEtiqueta";
            lblEstadoEtiqueta.Text = "Estado";
            grpFiltro.Controls.Add(lblEstadoEtiqueta);
            // 
            // cboEstado
            // 
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.FormattingEnabled = true;
            cboEstado.Location = new Point(745, 30);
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
            lblBuscarEtiqueta.Text = "Paciente o DNI";
            grpFiltro.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(127, 70);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(340, 30);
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
            btnBuscar.Location = new Point(475, 67);
            btnBuscar.Margin = new Padding(0);
            grpFiltro.Controls.Add(btnBuscar);
            // 
            // grpVisitas
            // 
            grpVisitas.Font = new Font("Segoe UI", 10F);
            grpVisitas.ForeColor = Color.FromArgb(11, 61, 110);
            grpVisitas.Location = new Point(20, 194);
            grpVisitas.Name = "grpVisitas";
            grpVisitas.Text = "Visitas";
            grpVisitas.Padding = new Padding(10, 6, 10, 10);
            grpVisitas.Size = new Size(1020, 250);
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
            colPaciente.FillWeight = 110F;
            colPaciente.MinimumWidth = 80;
            colPaciente.ReadOnly = true;
            colPaciente.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.FillWeight = 65F;
            colEstado.MinimumWidth = 68;
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMotivo
            // 
            colMotivo.HeaderText = "Motivo";
            colMotivo.Name = "colMotivo";
            colMotivo.FillWeight = 110F;
            colMotivo.MinimumWidth = 68;
            colMotivo.ReadOnly = true;
            colMotivo.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            dgvVisitas.Columns.AddRange(new DataGridViewColumn[] { colAtencion, colPaciente, colDireccion, colTelefono, colFecha, colEstado, colMotivo });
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
            // grpReprogramar
            // 
            grpReprogramar.Font = new Font("Segoe UI", 10F);
            grpReprogramar.ForeColor = Color.FromArgb(11, 61, 110);
            grpReprogramar.Location = new Point(20, 456);
            grpReprogramar.Name = "grpReprogramar";
            grpReprogramar.Text = "Reprogramar visita";
            grpReprogramar.Padding = new Padding(10, 6, 10, 10);
            grpReprogramar.Size = new Size(1020, 158);
            // 
            // lblDireccionEtiqueta
            // 
            lblDireccionEtiqueta.AutoSize = true;
            lblDireccionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDireccionEtiqueta.Location = new Point(15, 34);
            lblDireccionEtiqueta.Name = "lblDireccionEtiqueta";
            lblDireccionEtiqueta.Text = "Dirección";
            grpReprogramar.Controls.Add(lblDireccionEtiqueta);
            // 
            // txtDireccion
            // 
            txtDireccion.BorderStyle = BorderStyle.FixedSingle;
            txtDireccion.Location = new Point(150, 30);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(350, 30);
            grpReprogramar.Controls.Add(txtDireccion);
            // 
            // lblReferenciaEtiqueta
            // 
            lblReferenciaEtiqueta.AutoSize = true;
            lblReferenciaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblReferenciaEtiqueta.Location = new Point(510, 34);
            lblReferenciaEtiqueta.Name = "lblReferenciaEtiqueta";
            lblReferenciaEtiqueta.Text = "Referencia";
            grpReprogramar.Controls.Add(lblReferenciaEtiqueta);
            // 
            // txtReferencia
            // 
            txtReferencia.BorderStyle = BorderStyle.FixedSingle;
            txtReferencia.Location = new Point(608, 30);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.Size = new Size(387, 30);
            grpReprogramar.Controls.Add(txtReferencia);
            // 
            // lblTelefonoEtiqueta
            // 
            lblTelefonoEtiqueta.AutoSize = true;
            lblTelefonoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTelefonoEtiqueta.Location = new Point(15, 74);
            lblTelefonoEtiqueta.Name = "lblTelefonoEtiqueta";
            lblTelefonoEtiqueta.Text = "Teléfono";
            grpReprogramar.Controls.Add(lblTelefonoEtiqueta);
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.Location = new Point(150, 70);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(160, 30);
            grpReprogramar.Controls.Add(txtTelefono);
            // 
            // lblFechaEtiqueta
            // 
            lblFechaEtiqueta.AutoSize = true;
            lblFechaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblFechaEtiqueta.Location = new Point(510, 74);
            lblFechaEtiqueta.Name = "lblFechaEtiqueta";
            lblFechaEtiqueta.Text = "Nueva fecha";
            grpReprogramar.Controls.Add(lblFechaEtiqueta);
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(608, 70);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 30);
            dtpFecha.Format = DateTimePickerFormat.Short;
            grpReprogramar.Controls.Add(dtpFecha);
            // 
            // lblMotivoEtiqueta
            // 
            lblMotivoEtiqueta.AutoSize = true;
            lblMotivoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMotivoEtiqueta.Location = new Point(15, 114);
            lblMotivoEtiqueta.Name = "lblMotivoEtiqueta";
            lblMotivoEtiqueta.Text = "Motivo del cambio";
            grpReprogramar.Controls.Add(lblMotivoEtiqueta);
            // 
            // txtMotivo
            // 
            txtMotivo.BorderStyle = BorderStyle.FixedSingle;
            txtMotivo.Location = new Point(150, 110);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(845, 30);
            grpReprogramar.Controls.Add(txtMotivo);
            // 
            // btnReprogramar
            // 
            btnReprogramar.Cursor = Cursors.Hand;
            btnReprogramar.FlatStyle = FlatStyle.Flat;
            btnReprogramar.Name = "btnReprogramar";
            btnReprogramar.Size = new Size(170, 36);
            btnReprogramar.Text = "Reprogramar visita";
            btnReprogramar.UseVisualStyleBackColor = false;
            btnReprogramar.Margin = new Padding(6, 0, 0, 0);
            btnReprogramar.BackColor = Color.FromArgb(11, 61, 110);
            btnReprogramar.ForeColor = Color.White;
            btnReprogramar.FlatAppearance.BorderSize = 0;
            btnReprogramar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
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
            flpBotones.Controls.Add(btnReprogramar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1060, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmVisitas
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1060, 690);
            Controls.Add(grpReprogramar);
            Controls.Add(grpVisitas);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmVisitas";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Visitas domiciliarias";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpVisitas.ResumeLayout(false);
            grpVisitas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVisitas).EndInit();
            grpReprogramar.ResumeLayout(false);
            grpReprogramar.PerformLayout();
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
        private GroupBox grpVisitas;
        private DataGridView dgvVisitas;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDireccion;
        private DataGridViewTextBoxColumn colTelefono;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewTextBoxColumn colMotivo;
        private GroupBox grpReprogramar;
        private Label lblDireccionEtiqueta;
        private TextBox txtDireccion;
        private Label lblReferenciaEtiqueta;
        private TextBox txtReferencia;
        private Label lblTelefonoEtiqueta;
        private TextBox txtTelefono;
        private Label lblFechaEtiqueta;
        private DateTimePicker dtpFecha;
        private Label lblMotivoEtiqueta;
        private TextBox txtMotivo;
        private Button btnReprogramar;
        private Button btnCerrar;
    }
}
