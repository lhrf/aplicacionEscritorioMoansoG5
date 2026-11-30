namespace CEIBIO.Presentacion.Supervision
{
    partial class FrmConsultarReportes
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
            grpReportes = new GroupBox();
            dgvReportes = new DataGridView();
            DataGridViewCellStyle estiloReportes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaReportes = new DataGridViewCellStyle();
            colAtencion = new DataGridViewTextBoxColumn();
            colComprobante = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDni = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colEntrega = new DataGridViewTextBoxColumn();
            colRecibe = new DataGridViewTextBoxColumn();
            grpReporte = new GroupBox();
            txtReporte = new TextBox();
            btnImprimir = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            grpReporte.SuspendLayout();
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
            lblTitulo.Text = "Consultar reportes";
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
            cboEstado.Size = new Size(180, 31);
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
            // grpReportes
            // 
            grpReportes.Font = new Font("Segoe UI", 10F);
            grpReportes.ForeColor = Color.FromArgb(11, 61, 110);
            grpReportes.Location = new Point(20, 194);
            grpReportes.Name = "grpReportes";
            grpReportes.Text = "Reportes";
            grpReportes.Padding = new Padding(10, 6, 10, 10);
            grpReportes.Size = new Size(1060, 200);
            grpReportes.Controls.Add(dgvReportes);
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
            // colComprobante
            // 
            colComprobante.HeaderText = "Boleta";
            colComprobante.Name = "colComprobante";
            colComprobante.FillWeight = 60F;
            colComprobante.MinimumWidth = 64;
            colComprobante.ReadOnly = true;
            colComprobante.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colFecha
            // 
            colFecha.HeaderText = "Aprobado";
            colFecha.Name = "colFecha";
            colFecha.FillWeight = 65F;
            colFecha.MinimumWidth = 88;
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
            // colEntrega
            // 
            colEntrega.HeaderText = "Entregado";
            colEntrega.Name = "colEntrega";
            colEntrega.FillWeight = 65F;
            colEntrega.MinimumWidth = 90;
            colEntrega.ReadOnly = true;
            colEntrega.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colRecibe
            // 
            colRecibe.HeaderText = "Recogió";
            colRecibe.Name = "colRecibe";
            colRecibe.FillWeight = 100F;
            colRecibe.MinimumWidth = 76;
            colRecibe.ReadOnly = true;
            colRecibe.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvReportes
            // 
            estiloReportes.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloReportes.BackColor = Color.FromArgb(11, 61, 110);
            estiloReportes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloReportes.ForeColor = Color.White;
            estiloReportes.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloReportes.SelectionForeColor = Color.White;
            estiloReportes.WrapMode = DataGridViewTriState.False;
            estiloReportes.Padding = new Padding(4, 0, 4, 0);
            alternaReportes.BackColor = Color.FromArgb(246, 249, 252);
            dgvReportes.AllowUserToAddRows = false;
            dgvReportes.AllowUserToDeleteRows = false;
            dgvReportes.AllowUserToResizeRows = false;
            dgvReportes.AlternatingRowsDefaultCellStyle = alternaReportes;
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportes.BackgroundColor = Color.White;
            dgvReportes.BorderStyle = BorderStyle.None;
            dgvReportes.ColumnHeadersDefaultCellStyle = estiloReportes;
            dgvReportes.ColumnHeadersHeight = 34;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReportes.Columns.AddRange(new DataGridViewColumn[] { colAtencion, colComprobante, colPaciente, colDni, colFecha, colEstado, colEntrega, colRecibe });
            dgvReportes.Dock = DockStyle.Fill;
            dgvReportes.EnableHeadersVisualStyles = false;
            dgvReportes.Font = new Font("Segoe UI", 9.5F);
            dgvReportes.ForeColor = Color.FromArgb(31, 35, 40);
            dgvReportes.MultiSelect = false;
            dgvReportes.Name = "dgvReportes";
            dgvReportes.ReadOnly = true;
            dgvReportes.RowHeadersVisible = false;
            dgvReportes.RowTemplate.Height = 30;
            dgvReportes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportes.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpReporte
            // 
            grpReporte.Font = new Font("Segoe UI", 10F);
            grpReporte.ForeColor = Color.FromArgb(11, 61, 110);
            grpReporte.Location = new Point(20, 406);
            grpReporte.Name = "grpReporte";
            grpReporte.Text = "Contenido del reporte";
            grpReporte.Padding = new Padding(10, 6, 10, 10);
            grpReporte.Size = new Size(1060, 230);
            grpReporte.Controls.Add(txtReporte);
            // 
            // txtReporte
            // 
            txtReporte.BackColor = Color.White;
            txtReporte.BorderStyle = BorderStyle.None;
            txtReporte.Dock = DockStyle.Fill;
            txtReporte.Font = new Font("Consolas", 9.5F);
            txtReporte.ForeColor = Color.FromArgb(31, 35, 40);
            txtReporte.Multiline = true;
            txtReporte.Name = "txtReporte";
            txtReporte.ReadOnly = true;
            txtReporte.ScrollBars = ScrollBars.Both;
            txtReporte.WordWrap = false;
            txtReporte.TabStop = false;
            // 
            // btnImprimir
            // 
            btnImprimir.Cursor = Cursors.Hand;
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(120, 36);
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Margin = new Padding(6, 0, 0, 0);
            btnImprimir.BackColor = Color.White;
            btnImprimir.ForeColor = Color.FromArgb(11, 61, 110);
            btnImprimir.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnImprimir.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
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
            flpBotones.Controls.Add(btnImprimir);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1100, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmConsultarReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1100, 712);
            Controls.Add(grpReporte);
            Controls.Add(grpReportes);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmConsultarReportes";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Consultar reportes";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpReportes.ResumeLayout(false);
            grpReportes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            grpReporte.ResumeLayout(false);
            grpReporte.PerformLayout();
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
        private GroupBox grpReportes;
        private DataGridView dgvReportes;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colComprobante;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewTextBoxColumn colEntrega;
        private DataGridViewTextBoxColumn colRecibe;
        private GroupBox grpReporte;
        private TextBox txtReporte;
        private Button btnImprimir;
        private Button btnCerrar;
    }
}
