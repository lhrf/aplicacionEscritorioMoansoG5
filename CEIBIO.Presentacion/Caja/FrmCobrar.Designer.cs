namespace CEIBIO.Presentacion.Caja
{
    partial class FrmCobrar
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
            grpPendientes = new GroupBox();
            dgvPendientes = new DataGridView();
            DataGridViewCellStyle estiloPendientes = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaPendientes = new DataGridViewCellStyle();
            colNumero = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDni = new DataGridViewTextBoxColumn();
            colModalidad = new DataGridViewTextBoxColumn();
            colConvenio = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            grpDetalle = new GroupBox();
            dgvDetalle = new DataGridView();
            DataGridViewCellStyle estiloDetalle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaDetalle = new DataGridViewCellStyle();
            colExamen = new DataGridViewTextBoxColumn();
            colTarifa = new DataGridViewTextBoxColumn();
            grpPago = new GroupBox();
            lblSubtotalEtiqueta = new Label();
            lblSubtotal = new Label();
            lblDescuentoEtiqueta = new Label();
            lblDescuento = new Label();
            lblTotalEtiqueta = new Label();
            lblTotal = new Label();
            lblMedioEtiqueta = new Label();
            cboMedio = new ComboBox();
            lblRecibidoEtiqueta = new Label();
            nudRecibido = new NumericUpDown();
            lblVueltoEtiqueta = new Label();
            lblVuelto = new Label();
            lblOperacionEtiqueta = new Label();
            txtOperacion = new TextBox();
            btnCobrar = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpPendientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendientes).BeginInit();
            grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            grpPago.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRecibido).BeginInit();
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
            lblTitulo.Text = "Cobrar atención";
            // 
            // grpBuscar
            // 
            grpBuscar.Font = new Font("Segoe UI", 10F);
            grpBuscar.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscar.Location = new Point(20, 64);
            grpBuscar.Name = "grpBuscar";
            grpBuscar.Text = "Buscar en la lista";
            grpBuscar.Padding = new Padding(10, 6, 10, 10);
            grpBuscar.Size = new Size(1020, 78);
            // 
            // lblBuscarEtiqueta
            // 
            lblBuscarEtiqueta.AutoSize = true;
            lblBuscarEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblBuscarEtiqueta.Location = new Point(15, 34);
            lblBuscarEtiqueta.Name = "lblBuscarEtiqueta";
            lblBuscarEtiqueta.Text = "DNI, paciente o N.° atención";
            grpBuscar.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(214, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(340, 30);
            txtBuscar.MaxLength = 60;
            grpBuscar.Controls.Add(txtBuscar);
            // 
            // grpPendientes
            // 
            grpPendientes.Font = new Font("Segoe UI", 10F);
            grpPendientes.ForeColor = Color.FromArgb(11, 61, 110);
            grpPendientes.Location = new Point(20, 154);
            grpPendientes.Name = "grpPendientes";
            grpPendientes.Text = "Atenciones pendientes de pago";
            grpPendientes.Padding = new Padding(10, 6, 10, 10);
            grpPendientes.Size = new Size(1020, 160);
            grpPendientes.Controls.Add(dgvPendientes);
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
            colFecha.HeaderText = "Registro";
            colFecha.Name = "colFecha";
            colFecha.FillWeight = 70F;
            colFecha.MinimumWidth = 77;
            colFecha.ReadOnly = true;
            colFecha.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colModalidad
            // 
            colModalidad.HeaderText = "Modalidad";
            colModalidad.Name = "colModalidad";
            colModalidad.FillWeight = 55F;
            colModalidad.MinimumWidth = 92;
            colModalidad.ReadOnly = true;
            colModalidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colConvenio
            // 
            colConvenio.HeaderText = "Convenio";
            colConvenio.Name = "colConvenio";
            colConvenio.FillWeight = 90F;
            colConvenio.MinimumWidth = 85;
            colConvenio.ReadOnly = true;
            colConvenio.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvPendientes
            // 
            estiloPendientes.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloPendientes.BackColor = Color.FromArgb(11, 61, 110);
            estiloPendientes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloPendientes.ForeColor = Color.White;
            estiloPendientes.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloPendientes.SelectionForeColor = Color.White;
            estiloPendientes.WrapMode = DataGridViewTriState.False;
            estiloPendientes.Padding = new Padding(4, 0, 4, 0);
            alternaPendientes.BackColor = Color.FromArgb(246, 249, 252);
            dgvPendientes.AllowUserToAddRows = false;
            dgvPendientes.AllowUserToDeleteRows = false;
            dgvPendientes.AllowUserToResizeRows = false;
            dgvPendientes.AlternatingRowsDefaultCellStyle = alternaPendientes;
            dgvPendientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPendientes.BackgroundColor = Color.White;
            dgvPendientes.BorderStyle = BorderStyle.None;
            dgvPendientes.ColumnHeadersDefaultCellStyle = estiloPendientes;
            dgvPendientes.ColumnHeadersHeight = 34;
            dgvPendientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPendientes.Columns.AddRange(new DataGridViewColumn[] { colNumero, colFecha, colPaciente, colDni, colModalidad, colConvenio, colTotal });
            dgvPendientes.Dock = DockStyle.Fill;
            dgvPendientes.EnableHeadersVisualStyles = false;
            dgvPendientes.Font = new Font("Segoe UI", 9.5F);
            dgvPendientes.ForeColor = Color.FromArgb(31, 35, 40);
            dgvPendientes.MultiSelect = false;
            dgvPendientes.Name = "dgvPendientes";
            dgvPendientes.ReadOnly = true;
            dgvPendientes.RowHeadersVisible = false;
            dgvPendientes.RowTemplate.Height = 30;
            dgvPendientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPendientes.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDetalle
            // 
            grpDetalle.Font = new Font("Segoe UI", 10F);
            grpDetalle.ForeColor = Color.FromArgb(11, 61, 110);
            grpDetalle.Location = new Point(20, 326);
            grpDetalle.Name = "grpDetalle";
            grpDetalle.Text = "Detalle de la atención";
            grpDetalle.Padding = new Padding(10, 6, 10, 10);
            grpDetalle.Size = new Size(504, 300);
            grpDetalle.Controls.Add(dgvDetalle);
            // 
            // colExamen
            // 
            colExamen.HeaderText = "Examen";
            colExamen.Name = "colExamen";
            colExamen.FillWeight = 160F;
            colExamen.MinimumWidth = 75;
            colExamen.ReadOnly = true;
            colExamen.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { colExamen, colTarifa });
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
            // grpPago
            // 
            grpPago.Font = new Font("Segoe UI", 10F);
            grpPago.ForeColor = Color.FromArgb(11, 61, 110);
            grpPago.Location = new Point(536, 326);
            grpPago.Name = "grpPago";
            grpPago.Text = "Pago";
            grpPago.Padding = new Padding(10, 6, 10, 10);
            grpPago.Size = new Size(504, 318);
            // 
            // lblSubtotalEtiqueta
            // 
            lblSubtotalEtiqueta.AutoSize = true;
            lblSubtotalEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblSubtotalEtiqueta.Location = new Point(15, 34);
            lblSubtotalEtiqueta.Name = "lblSubtotalEtiqueta";
            lblSubtotalEtiqueta.Text = "Subtotal";
            grpPago.Controls.Add(lblSubtotalEtiqueta);
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = false;
            lblSubtotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubtotal.ForeColor = Color.FromArgb(11, 61, 110);
            lblSubtotal.Location = new Point(141, 30);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(338, 30);
            lblSubtotal.Text = "S/ 0.00";
            lblSubtotal.TextAlign = ContentAlignment.MiddleLeft;
            grpPago.Controls.Add(lblSubtotal);
            // 
            // lblDescuentoEtiqueta
            // 
            lblDescuentoEtiqueta.AutoSize = true;
            lblDescuentoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblDescuentoEtiqueta.Location = new Point(15, 74);
            lblDescuentoEtiqueta.Name = "lblDescuentoEtiqueta";
            lblDescuentoEtiqueta.Text = "Descuento";
            grpPago.Controls.Add(lblDescuentoEtiqueta);
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = false;
            lblDescuento.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDescuento.ForeColor = Color.FromArgb(11, 61, 110);
            lblDescuento.Location = new Point(141, 70);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(338, 30);
            lblDescuento.Text = "S/ 0.00";
            lblDescuento.TextAlign = ContentAlignment.MiddleLeft;
            grpPago.Controls.Add(lblDescuento);
            // 
            // lblTotalEtiqueta
            // 
            lblTotalEtiqueta.AutoSize = true;
            lblTotalEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblTotalEtiqueta.Location = new Point(15, 114);
            lblTotalEtiqueta.Name = "lblTotalEtiqueta";
            lblTotalEtiqueta.Text = "Total a pagar";
            grpPago.Controls.Add(lblTotalEtiqueta);
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = false;
            lblTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(11, 61, 110);
            lblTotal.Location = new Point(141, 110);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(338, 30);
            lblTotal.Text = "S/ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            grpPago.Controls.Add(lblTotal);
            // 
            // lblMedioEtiqueta
            // 
            lblMedioEtiqueta.AutoSize = true;
            lblMedioEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMedioEtiqueta.Location = new Point(15, 154);
            lblMedioEtiqueta.Name = "lblMedioEtiqueta";
            lblMedioEtiqueta.Text = "Medio de pago";
            grpPago.Controls.Add(lblMedioEtiqueta);
            // 
            // cboMedio
            // 
            cboMedio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMedio.FormattingEnabled = true;
            cboMedio.Location = new Point(141, 150);
            cboMedio.Name = "cboMedio";
            cboMedio.Size = new Size(338, 31);
            grpPago.Controls.Add(cboMedio);
            // 
            // lblRecibidoEtiqueta
            // 
            lblRecibidoEtiqueta.AutoSize = true;
            lblRecibidoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblRecibidoEtiqueta.Location = new Point(15, 194);
            lblRecibidoEtiqueta.Name = "lblRecibidoEtiqueta";
            lblRecibidoEtiqueta.Text = "Monto recibido";
            grpPago.Controls.Add(lblRecibidoEtiqueta);
            // 
            // nudRecibido
            // 
            nudRecibido.Location = new Point(141, 190);
            nudRecibido.Name = "nudRecibido";
            nudRecibido.Size = new Size(130, 30);
            nudRecibido.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudRecibido.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            nudRecibido.DecimalPlaces = 2;
            nudRecibido.TextAlign = HorizontalAlignment.Right;
            nudRecibido.ThousandsSeparator = false;
            grpPago.Controls.Add(nudRecibido);
            // 
            // lblVueltoEtiqueta
            // 
            lblVueltoEtiqueta.AutoSize = true;
            lblVueltoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblVueltoEtiqueta.Location = new Point(15, 234);
            lblVueltoEtiqueta.Name = "lblVueltoEtiqueta";
            lblVueltoEtiqueta.Text = "Vuelto";
            grpPago.Controls.Add(lblVueltoEtiqueta);
            // 
            // lblVuelto
            // 
            lblVuelto.AutoSize = false;
            lblVuelto.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblVuelto.ForeColor = Color.FromArgb(11, 61, 110);
            lblVuelto.Location = new Point(141, 230);
            lblVuelto.Name = "lblVuelto";
            lblVuelto.Size = new Size(338, 30);
            lblVuelto.Text = "S/ 0.00";
            lblVuelto.TextAlign = ContentAlignment.MiddleLeft;
            grpPago.Controls.Add(lblVuelto);
            // 
            // lblOperacionEtiqueta
            // 
            lblOperacionEtiqueta.AutoSize = true;
            lblOperacionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblOperacionEtiqueta.Location = new Point(15, 274);
            lblOperacionEtiqueta.Name = "lblOperacionEtiqueta";
            lblOperacionEtiqueta.Text = "N.° de operación";
            grpPago.Controls.Add(lblOperacionEtiqueta);
            // 
            // txtOperacion
            // 
            txtOperacion.BorderStyle = BorderStyle.FixedSingle;
            txtOperacion.Location = new Point(141, 270);
            txtOperacion.Name = "txtOperacion";
            txtOperacion.Size = new Size(338, 30);
            txtOperacion.MaxLength = 30;
            grpPago.Controls.Add(txtOperacion);
            grpDetalle.Size = new Size(504, 318);
            // 
            // btnCobrar
            // 
            btnCobrar.Cursor = Cursors.Hand;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(190, 36);
            btnCobrar.Text = "Cobrar y emitir boleta";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Margin = new Padding(6, 0, 0, 0);
            btnCobrar.BackColor = Color.FromArgb(11, 61, 110);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnActualizar
            // 
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(120, 36);
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Margin = new Padding(6, 0, 0, 0);
            btnActualizar.BackColor = Color.White;
            btnActualizar.ForeColor = Color.FromArgb(11, 61, 110);
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnActualizar.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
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
            flpBotones.Controls.Add(btnActualizar);
            flpBotones.Controls.Add(btnCobrar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1060, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmCobrar
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1060, 720);
            Controls.Add(grpPago);
            Controls.Add(grpDetalle);
            Controls.Add(grpPendientes);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCobrar";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Cobrar atención";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpPendientes.ResumeLayout(false);
            grpPendientes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendientes).EndInit();
            grpDetalle.ResumeLayout(false);
            grpDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRecibido).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpBuscar;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private GroupBox grpPendientes;
        private DataGridView dgvPendientes;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colModalidad;
        private DataGridViewTextBoxColumn colConvenio;
        private DataGridViewTextBoxColumn colTotal;
        private GroupBox grpDetalle;
        private DataGridView dgvDetalle;
        private DataGridViewTextBoxColumn colExamen;
        private DataGridViewTextBoxColumn colTarifa;
        private GroupBox grpPago;
        private Label lblSubtotalEtiqueta;
        private Label lblSubtotal;
        private Label lblDescuentoEtiqueta;
        private Label lblDescuento;
        private Label lblTotalEtiqueta;
        private Label lblTotal;
        private Label lblMedioEtiqueta;
        private ComboBox cboMedio;
        private Label lblRecibidoEtiqueta;
        private NumericUpDown nudRecibido;
        private Label lblVueltoEtiqueta;
        private Label lblVuelto;
        private Label lblOperacionEtiqueta;
        private TextBox txtOperacion;
        private Button btnCobrar;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}
