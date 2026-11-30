namespace CEIBIO.Presentacion.Caja
{
    partial class FrmComprobantes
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
            lblBuscarEtiqueta = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            grpComprobantes = new GroupBox();
            dgvComprobantes = new DataGridView();
            DataGridViewCellStyle estiloComprobantes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaComprobantes = new DataGridViewCellStyle();
            colNumero = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colAtencion = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colMedio = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colEstadoAtencion = new DataGridViewTextBoxColumn();
            grpComprobante = new GroupBox();
            txtComprobante = new TextBox();
            btnAnular = new Button();
            btnReimprimir = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpComprobantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComprobantes).BeginInit();
            grpComprobante.SuspendLayout();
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
            lblTitulo.Text = "Comprobantes";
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
            // grpComprobantes
            // 
            grpComprobantes.Font = new Font("Segoe UI", 10F);
            grpComprobantes.ForeColor = Color.FromArgb(11, 61, 110);
            grpComprobantes.Location = new Point(20, 194);
            grpComprobantes.Name = "grpComprobantes";
            grpComprobantes.Text = "Comprobantes emitidos";
            grpComprobantes.Padding = new Padding(10, 6, 10, 10);
            grpComprobantes.Size = new Size(1020, 200);
            grpComprobantes.Controls.Add(dgvComprobantes);
            // 
            // colNumero
            // 
            colNumero.HeaderText = "Boleta";
            colNumero.Name = "colNumero";
            colNumero.FillWeight = 60F;
            colNumero.MinimumWidth = 64;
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
            // colMedio
            // 
            colMedio.HeaderText = "Medio";
            colMedio.Name = "colMedio";
            colMedio.FillWeight = 55F;
            colMedio.MinimumWidth = 64;
            colMedio.ReadOnly = true;
            colMedio.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            colEstado.FillWeight = 50F;
            colEstado.MinimumWidth = 68;
            colEstado.ReadOnly = true;
            colEstado.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEstadoAtencion
            // 
            colEstadoAtencion.HeaderText = "Estado de la atención";
            colEstadoAtencion.Name = "colEstadoAtencion";
            colEstadoAtencion.FillWeight = 80F;
            colEstadoAtencion.MinimumWidth = 150;
            colEstadoAtencion.ReadOnly = true;
            colEstadoAtencion.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvComprobantes
            // 
            estiloComprobantes.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloComprobantes.BackColor = Color.FromArgb(11, 61, 110);
            estiloComprobantes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloComprobantes.ForeColor = Color.White;
            estiloComprobantes.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloComprobantes.SelectionForeColor = Color.White;
            estiloComprobantes.WrapMode = DataGridViewTriState.False;
            estiloComprobantes.Padding = new Padding(4, 0, 4, 0);
            alternaComprobantes.BackColor = Color.FromArgb(246, 249, 252);
            dgvComprobantes.AllowUserToAddRows = false;
            dgvComprobantes.AllowUserToDeleteRows = false;
            dgvComprobantes.AllowUserToResizeRows = false;
            dgvComprobantes.AlternatingRowsDefaultCellStyle = alternaComprobantes;
            dgvComprobantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComprobantes.BackgroundColor = Color.White;
            dgvComprobantes.BorderStyle = BorderStyle.None;
            dgvComprobantes.ColumnHeadersDefaultCellStyle = estiloComprobantes;
            dgvComprobantes.ColumnHeadersHeight = 34;
            dgvComprobantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvComprobantes.Columns.AddRange(new DataGridViewColumn[] { colNumero, colFecha, colAtencion, colPaciente, colMedio, colTotal, colEstado, colEstadoAtencion });
            dgvComprobantes.Dock = DockStyle.Fill;
            dgvComprobantes.EnableHeadersVisualStyles = false;
            dgvComprobantes.Font = new Font("Segoe UI", 9.5F);
            dgvComprobantes.ForeColor = Color.FromArgb(31, 35, 40);
            dgvComprobantes.MultiSelect = false;
            dgvComprobantes.Name = "dgvComprobantes";
            dgvComprobantes.ReadOnly = true;
            dgvComprobantes.RowHeadersVisible = false;
            dgvComprobantes.RowTemplate.Height = 30;
            dgvComprobantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComprobantes.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpComprobante
            // 
            grpComprobante.Font = new Font("Segoe UI", 10F);
            grpComprobante.ForeColor = Color.FromArgb(11, 61, 110);
            grpComprobante.Location = new Point(20, 406);
            grpComprobante.Name = "grpComprobante";
            grpComprobante.Text = "Vista del comprobante";
            grpComprobante.Padding = new Padding(10, 6, 10, 10);
            grpComprobante.Size = new Size(1020, 238);
            grpComprobante.Controls.Add(txtComprobante);
            // 
            // txtComprobante
            // 
            txtComprobante.BackColor = Color.White;
            txtComprobante.BorderStyle = BorderStyle.None;
            txtComprobante.Dock = DockStyle.Fill;
            txtComprobante.Font = new Font("Consolas", 9.5F);
            txtComprobante.ForeColor = Color.FromArgb(31, 35, 40);
            txtComprobante.Multiline = true;
            txtComprobante.Name = "txtComprobante";
            txtComprobante.ReadOnly = true;
            txtComprobante.ScrollBars = ScrollBars.Both;
            txtComprobante.WordWrap = false;
            txtComprobante.TabStop = false;
            // 
            // btnAnular
            // 
            btnAnular.Cursor = Cursors.Hand;
            btnAnular.FlatStyle = FlatStyle.Flat;
            btnAnular.Name = "btnAnular";
            btnAnular.Size = new Size(170, 36);
            btnAnular.Text = "Anular boleta";
            btnAnular.UseVisualStyleBackColor = false;
            btnAnular.Margin = new Padding(6, 0, 0, 0);
            btnAnular.BackColor = Color.FromArgb(180, 35, 24);
            btnAnular.ForeColor = Color.White;
            btnAnular.FlatAppearance.BorderSize = 0;
            btnAnular.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
            // 
            // btnReimprimir
            // 
            btnReimprimir.Cursor = Cursors.Hand;
            btnReimprimir.FlatStyle = FlatStyle.Flat;
            btnReimprimir.Name = "btnReimprimir";
            btnReimprimir.Size = new Size(120, 36);
            btnReimprimir.Text = "Reimprimir";
            btnReimprimir.UseVisualStyleBackColor = false;
            btnReimprimir.Margin = new Padding(6, 0, 0, 0);
            btnReimprimir.BackColor = Color.White;
            btnReimprimir.ForeColor = Color.FromArgb(11, 61, 110);
            btnReimprimir.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnReimprimir.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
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
            flpBotones.Controls.Add(btnReimprimir);
            flpBotones.Controls.Add(btnAnular);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1060, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmComprobantes
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1060, 720);
            Controls.Add(grpComprobante);
            Controls.Add(grpComprobantes);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmComprobantes";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comprobantes";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpComprobantes.ResumeLayout(false);
            grpComprobantes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComprobantes).EndInit();
            grpComprobante.ResumeLayout(false);
            grpComprobante.PerformLayout();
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
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private GroupBox grpComprobantes;
        private DataGridView dgvComprobantes;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colMedio;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colEstado;
        private DataGridViewTextBoxColumn colEstadoAtencion;
        private GroupBox grpComprobante;
        private TextBox txtComprobante;
        private Button btnAnular;
        private Button btnReimprimir;
        private Button btnCerrar;
    }
}
