namespace CEIBIO.Presentacion.Caja
{
    partial class FrmRecaudacion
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
            lblFechaEtiqueta = new Label();
            dtpFecha = new DateTimePicker();
            btnConsultar = new Button();
            grpComprobantes = new GroupBox();
            dgvComprobantes = new DataGridView();
            DataGridViewCellStyle estiloComprobantes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaComprobantes = new DataGridViewCellStyle();
            colNumero = new DataGridViewTextBoxColumn();
            colHora = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colMedio = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpResumen = new GroupBox();
            dgvResumen = new DataGridView();
            DataGridViewCellStyle estiloResumen = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaResumen = new DataGridViewCellStyle();
            colResumenMedio = new DataGridViewTextBoxColumn();
            colResumenCantidad = new DataGridViewTextBoxColumn();
            colResumenImporte = new DataGridViewTextBoxColumn();
            grpTotal = new GroupBox();
            lblCantidadEtiqueta = new Label();
            lblCantidad = new Label();
            lblAnuladosEtiqueta = new Label();
            lblAnulados = new Label();
            lblTotalEtiqueta = new Label();
            lblTotal = new Label();
            btnImprimir = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpComprobantes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComprobantes).BeginInit();
            grpResumen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResumen).BeginInit();
            grpTotal.SuspendLayout();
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
            lblTitulo.Text = "Recaudación del día";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Día";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(920, 78);
            // 
            // lblFechaEtiqueta
            // 
            lblFechaEtiqueta.AutoSize = true;
            lblFechaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblFechaEtiqueta.Location = new Point(15, 34);
            lblFechaEtiqueta.Name = "lblFechaEtiqueta";
            lblFechaEtiqueta.Text = "Fecha";
            grpFiltro.Controls.Add(lblFechaEtiqueta);
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(85, 30);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(150, 30);
            dtpFecha.Format = DateTimePickerFormat.Short;
            grpFiltro.Controls.Add(dtpFecha);
            // 
            // btnConsultar
            // 
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(110, 36);
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Margin = new Padding(6, 0, 0, 0);
            btnConsultar.BackColor = Color.FromArgb(11, 61, 110);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.FlatAppearance.BorderSize = 0;
            btnConsultar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            btnConsultar.Location = new Point(777, 27);
            btnConsultar.Margin = new Padding(0);
            grpFiltro.Controls.Add(btnConsultar);
            // 
            // grpComprobantes
            // 
            grpComprobantes.Font = new Font("Segoe UI", 10F);
            grpComprobantes.ForeColor = Color.FromArgb(11, 61, 110);
            grpComprobantes.Location = new Point(20, 154);
            grpComprobantes.Name = "grpComprobantes";
            grpComprobantes.Text = "Comprobantes del día";
            grpComprobantes.Padding = new Padding(10, 6, 10, 10);
            grpComprobantes.Size = new Size(920, 250);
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
            // colHora
            // 
            colHora.HeaderText = "Hora";
            colHora.Name = "colHora";
            colHora.FillWeight = 40F;
            colHora.MinimumWidth = 54;
            colHora.ReadOnly = true;
            colHora.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colMedio
            // 
            colMedio.HeaderText = "Medio";
            colMedio.Name = "colMedio";
            colMedio.FillWeight = 60F;
            colMedio.MinimumWidth = 64;
            colMedio.ReadOnly = true;
            colMedio.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotal
            // 
            colTotal.HeaderText = "Importe";
            colTotal.Name = "colTotal";
            colTotal.FillWeight = 45F;
            colTotal.MinimumWidth = 74;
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
            dgvComprobantes.Columns.AddRange(new DataGridViewColumn[] { colNumero, colHora, colPaciente, colMedio, colTotal, colEstado });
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
            // grpResumen
            // 
            grpResumen.Font = new Font("Segoe UI", 10F);
            grpResumen.ForeColor = Color.FromArgb(11, 61, 110);
            grpResumen.Location = new Point(20, 416);
            grpResumen.Name = "grpResumen";
            grpResumen.Text = "Resumen por medio de pago";
            grpResumen.Padding = new Padding(10, 6, 10, 10);
            grpResumen.Size = new Size(544, 160);
            grpResumen.Controls.Add(dgvResumen);
            // 
            // colResumenMedio
            // 
            colResumenMedio.HeaderText = "Medio de pago";
            colResumenMedio.Name = "colResumenMedio";
            colResumenMedio.FillWeight = 100F;
            colResumenMedio.MinimumWidth = 120;
            colResumenMedio.ReadOnly = true;
            colResumenMedio.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colResumenCantidad
            // 
            colResumenCantidad.HeaderText = "Cantidad";
            colResumenCantidad.Name = "colResumenCantidad";
            colResumenCantidad.FillWeight = 50F;
            colResumenCantidad.MinimumWidth = 82;
            colResumenCantidad.ReadOnly = true;
            colResumenCantidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colResumenImporte
            // 
            colResumenImporte.HeaderText = "Importe";
            colResumenImporte.Name = "colResumenImporte";
            colResumenImporte.FillWeight = 60F;
            colResumenImporte.MinimumWidth = 74;
            colResumenImporte.ReadOnly = true;
            colResumenImporte.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvResumen
            // 
            estiloResumen.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloResumen.BackColor = Color.FromArgb(11, 61, 110);
            estiloResumen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloResumen.ForeColor = Color.White;
            estiloResumen.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloResumen.SelectionForeColor = Color.White;
            estiloResumen.WrapMode = DataGridViewTriState.False;
            estiloResumen.Padding = new Padding(4, 0, 4, 0);
            alternaResumen.BackColor = Color.FromArgb(246, 249, 252);
            dgvResumen.AllowUserToAddRows = false;
            dgvResumen.AllowUserToDeleteRows = false;
            dgvResumen.AllowUserToResizeRows = false;
            dgvResumen.AlternatingRowsDefaultCellStyle = alternaResumen;
            dgvResumen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResumen.BackgroundColor = Color.White;
            dgvResumen.BorderStyle = BorderStyle.None;
            dgvResumen.ColumnHeadersDefaultCellStyle = estiloResumen;
            dgvResumen.ColumnHeadersHeight = 34;
            dgvResumen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResumen.Columns.AddRange(new DataGridViewColumn[] { colResumenMedio, colResumenCantidad, colResumenImporte });
            dgvResumen.Dock = DockStyle.Fill;
            dgvResumen.EnableHeadersVisualStyles = false;
            dgvResumen.Font = new Font("Segoe UI", 9.5F);
            dgvResumen.ForeColor = Color.FromArgb(31, 35, 40);
            dgvResumen.MultiSelect = false;
            dgvResumen.Name = "dgvResumen";
            dgvResumen.ReadOnly = true;
            dgvResumen.RowHeadersVisible = false;
            dgvResumen.RowTemplate.Height = 30;
            dgvResumen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResumen.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpTotal
            // 
            grpTotal.Font = new Font("Segoe UI", 10F);
            grpTotal.ForeColor = Color.FromArgb(11, 61, 110);
            grpTotal.Location = new Point(576, 416);
            grpTotal.Name = "grpTotal";
            grpTotal.Text = "Total";
            grpTotal.Padding = new Padding(10, 6, 10, 10);
            grpTotal.Size = new Size(363, 158);
            // 
            // lblCantidadEtiqueta
            // 
            lblCantidadEtiqueta.AutoSize = true;
            lblCantidadEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblCantidadEtiqueta.Location = new Point(15, 34);
            lblCantidadEtiqueta.Name = "lblCantidadEtiqueta";
            lblCantidadEtiqueta.Text = "Comprobantes";
            grpTotal.Controls.Add(lblCantidadEtiqueta);
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = false;
            lblCantidad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCantidad.ForeColor = Color.FromArgb(11, 61, 110);
            lblCantidad.Location = new Point(127, 30);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(211, 30);
            lblCantidad.Text = "0";
            lblCantidad.TextAlign = ContentAlignment.MiddleLeft;
            grpTotal.Controls.Add(lblCantidad);
            // 
            // lblAnuladosEtiqueta
            // 
            lblAnuladosEtiqueta.AutoSize = true;
            lblAnuladosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblAnuladosEtiqueta.Location = new Point(15, 74);
            lblAnuladosEtiqueta.Name = "lblAnuladosEtiqueta";
            lblAnuladosEtiqueta.Text = "Anulados";
            grpTotal.Controls.Add(lblAnuladosEtiqueta);
            // 
            // lblAnulados
            // 
            lblAnulados.AutoSize = false;
            lblAnulados.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAnulados.ForeColor = Color.FromArgb(11, 61, 110);
            lblAnulados.Location = new Point(127, 70);
            lblAnulados.Name = "lblAnulados";
            lblAnulados.Size = new Size(211, 30);
            lblAnulados.Text = "0";
            lblAnulados.TextAlign = ContentAlignment.MiddleLeft;
            grpTotal.Controls.Add(lblAnulados);
            // 
            // lblTotalEtiqueta
            // 
            lblTotalEtiqueta.AutoSize = true;
            lblTotalEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTotalEtiqueta.Location = new Point(15, 114);
            lblTotalEtiqueta.Name = "lblTotalEtiqueta";
            lblTotalEtiqueta.Text = "Total del día";
            grpTotal.Controls.Add(lblTotalEtiqueta);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = false;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(11, 61, 110);
            lblTotal.Location = new Point(127, 110);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(211, 30);
            lblTotal.Text = "S/ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            grpTotal.Controls.Add(lblTotal);
            grpTotal.Size = new Size(363, 160);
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
            flpBotones.Size = new Size(960, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmRecaudacion
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(960, 652);
            Controls.Add(grpTotal);
            Controls.Add(grpResumen);
            Controls.Add(grpComprobantes);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRecaudacion";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Recaudación del día";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpComprobantes.ResumeLayout(false);
            grpComprobantes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComprobantes).EndInit();
            grpResumen.ResumeLayout(false);
            grpResumen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResumen).EndInit();
            grpTotal.ResumeLayout(false);
            grpTotal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpFiltro;
        private Label lblFechaEtiqueta;
        private DateTimePicker dtpFecha;
        private Button btnConsultar;
        private GroupBox grpComprobantes;
        private DataGridView dgvComprobantes;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colHora;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colMedio;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpResumen;
        private DataGridView dgvResumen;
        private DataGridViewTextBoxColumn colResumenMedio;
        private DataGridViewTextBoxColumn colResumenCantidad;
        private DataGridViewTextBoxColumn colResumenImporte;
        private GroupBox grpTotal;
        private Label lblCantidadEtiqueta;
        private Label lblCantidad;
        private Label lblAnuladosEtiqueta;
        private Label lblAnulados;
        private Label lblTotalEtiqueta;
        private Label lblTotal;
        private Button btnImprimir;
        private Button btnCerrar;
    }
}
