namespace CEIBIO.Presentacion.Admision
{
    partial class FrmEntregarResultado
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
            grpReportes = new GroupBox();
            dgvReportes = new DataGridView();
            DataGridViewCellStyle estiloReportes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaReportes = new DataGridViewCellStyle();
            colAtencion = new DataGridViewTextBoxColumn();
            colComprobante = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDni = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpReporte = new GroupBox();
            txtReporte = new TextBox();
            grpEntrega = new GroupBox();
            lblRelacionEtiqueta = new Label();
            cboRelacion = new ComboBox();
            lblNombreEtiqueta = new Label();
            txtNombre = new TextBox();
            lblDniRecibeEtiqueta = new Label();
            txtDniRecibe = new TextBox();
            btnEntregar = new Button();
            btnImprimir = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpReportes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            grpReporte.SuspendLayout();
            grpEntrega.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1000, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Entregar resultados";
            // 
            // grpBuscar
            // 
            grpBuscar.Font = new Font("Segoe UI", 10F);
            grpBuscar.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscar.Location = new Point(20, 64);
            grpBuscar.Name = "grpBuscar";
            grpBuscar.Text = "Buscar resultado";
            grpBuscar.Padding = new Padding(10, 6, 10, 10);
            grpBuscar.Size = new Size(960, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "DNI, boleta o N.° atención";
            grpBuscar.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(225, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(220, 30);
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
            btnBuscar.Location = new Point(453, 27);
            btnBuscar.Margin = new Padding(0);
            grpBuscar.Controls.Add(btnBuscar);
            // 
            // grpReportes
            // 
            grpReportes.Font = new Font("Segoe UI", 10F);
            grpReportes.ForeColor = Color.FromArgb(11, 61, 110);
            grpReportes.Location = new Point(20, 154);
            grpReportes.Name = "grpReportes";
            grpReportes.Text = "Resultados encontrados";
            grpReportes.Padding = new Padding(10, 6, 10, 10);
            grpReportes.Size = new Size(960, 150);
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
            // colExamenes
            // 
            colExamenes.HeaderText = "Exámenes";
            colExamenes.Name = "colExamenes";
            colExamenes.FillWeight = 150F;
            colExamenes.MinimumWidth = 91;
            colExamenes.ReadOnly = true;
            colExamenes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Aprobado";
            colFecha.Name = "colFecha";
            colFecha.FillWeight = 60F;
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
            dgvReportes.Columns.AddRange(new DataGridViewColumn[] { colAtencion, colComprobante, colPaciente, colDni, colExamenes, colFecha, colEstado });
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
            grpReporte.Location = new Point(20, 316);
            grpReporte.Name = "grpReporte";
            grpReporte.Text = "Vista del reporte";
            grpReporte.Padding = new Padding(10, 6, 10, 10);
            grpReporte.Size = new Size(960, 220);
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
            // grpEntrega
            // 
            grpEntrega.Font = new Font("Segoe UI", 10F);
            grpEntrega.ForeColor = Color.FromArgb(11, 61, 110);
            grpEntrega.Location = new Point(20, 548);
            grpEntrega.Name = "grpEntrega";
            grpEntrega.Text = "Quién recoge el resultado";
            grpEntrega.Padding = new Padding(10, 6, 10, 10);
            grpEntrega.Size = new Size(960, 78);
            // 
            // lblRelacionEtiqueta
            // 
            lblRelacionEtiqueta.AutoSize = true;
            lblRelacionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblRelacionEtiqueta.Location = new Point(15, 34);
            lblRelacionEtiqueta.Name = "lblRelacionEtiqueta";
            lblRelacionEtiqueta.Text = "Relación";
            grpEntrega.Controls.Add(lblRelacionEtiqueta);
            // 
            // cboRelacion
            // 
            cboRelacion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRelacion.FormattingEnabled = true;
            cboRelacion.Location = new Point(95, 30);
            cboRelacion.Name = "cboRelacion";
            cboRelacion.Size = new Size(220, 31);
            grpEntrega.Controls.Add(cboRelacion);
            // 
            // lblNombreEtiqueta
            // 
            lblNombreEtiqueta.AutoSize = true;
            lblNombreEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblNombreEtiqueta.Location = new Point(325, 34);
            lblNombreEtiqueta.Name = "lblNombreEtiqueta";
            lblNombreEtiqueta.Text = "Nombre";
            grpEntrega.Controls.Add(lblNombreEtiqueta);
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(395, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(230, 30);
            grpEntrega.Controls.Add(txtNombre);
            // 
            // lblDniRecibeEtiqueta
            // 
            lblDniRecibeEtiqueta.AutoSize = true;
            lblDniRecibeEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDniRecibeEtiqueta.Location = new Point(635, 34);
            lblDniRecibeEtiqueta.Name = "lblDniRecibeEtiqueta";
            lblDniRecibeEtiqueta.Text = "DNI";
            grpEntrega.Controls.Add(lblDniRecibeEtiqueta);
            // 
            // txtDniRecibe
            // 
            txtDniRecibe.BorderStyle = BorderStyle.FixedSingle;
            txtDniRecibe.Location = new Point(680, 30);
            txtDniRecibe.Name = "txtDniRecibe";
            txtDniRecibe.Size = new Size(255, 30);
            grpEntrega.Controls.Add(txtDniRecibe);
            // 
            // btnEntregar
            // 
            btnEntregar.Cursor = Cursors.Hand;
            btnEntregar.FlatStyle = FlatStyle.Flat;
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(160, 36);
            btnEntregar.Text = "Registrar entrega";
            btnEntregar.UseVisualStyleBackColor = false;
            btnEntregar.Margin = new Padding(6, 0, 0, 0);
            btnEntregar.BackColor = Color.FromArgb(11, 61, 110);
            btnEntregar.ForeColor = Color.White;
            btnEntregar.FlatAppearance.BorderSize = 0;
            btnEntregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnImprimir
            // 
            btnImprimir.Cursor = Cursors.Hand;
            btnImprimir.FlatStyle = FlatStyle.Flat;
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(150, 36);
            btnImprimir.Text = "Imprimir reporte";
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
            flpBotones.Controls.Add(btnEntregar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1000, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmEntregarResultado
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1000, 702);
            Controls.Add(grpEntrega);
            Controls.Add(grpReporte);
            Controls.Add(grpReportes);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmEntregarResultado";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Entregar resultados";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpReportes.ResumeLayout(false);
            grpReportes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            grpReporte.ResumeLayout(false);
            grpReporte.PerformLayout();
            grpEntrega.ResumeLayout(false);
            grpEntrega.PerformLayout();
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
        private GroupBox grpReportes;
        private DataGridView dgvReportes;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colComprobante;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colExamenes;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpReporte;
        private TextBox txtReporte;
        private GroupBox grpEntrega;
        private Label lblRelacionEtiqueta;
        private ComboBox cboRelacion;
        private Label lblNombreEtiqueta;
        private TextBox txtNombre;
        private Label lblDniRecibeEtiqueta;
        private TextBox txtDniRecibe;
        private Button btnEntregar;
        private Button btnImprimir;
        private Button btnCerrar;
    }
}
