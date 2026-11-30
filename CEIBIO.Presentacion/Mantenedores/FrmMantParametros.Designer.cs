namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantParametros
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
            lblFiltroExamenEtiqueta = new Label();
            cboFiltroExamen = new ComboBox();
            grpParametros = new GroupBox();
            dgvParametros = new DataGridView();
            DataGridViewCellStyle estiloParametros = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaParametros = new DataGridViewCellStyle();
            colOrden = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colUnidad = new DataGridViewTextBoxColumn();
            colHombre = new DataGridViewTextBoxColumn();
            colMujer = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblNombreEtiqueta = new Label();
            txtNombre = new TextBox();
            lblOrdenEtiqueta = new Label();
            nudOrden = new NumericUpDown();
            lblUnidadEtiqueta = new Label();
            txtUnidad = new TextBox();
            lblReferenciaEtiqueta = new Label();
            txtReferencia = new TextBox();
            lblMinHombreEtiqueta = new Label();
            txtMinHombre = new TextBox();
            lblMaxHombreEtiqueta = new Label();
            txtMaxHombre = new TextBox();
            lblMinMujerEtiqueta = new Label();
            txtMinMujer = new TextBox();
            lblMaxMujerEtiqueta = new Label();
            txtMaxMujer = new TextBox();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpParametros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParametros).BeginInit();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudOrden).BeginInit();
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
            lblTitulo.Text = "Parámetros de resultados";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Examen";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(1060, 78);
            // 
            // lblFiltroExamenEtiqueta
            // 
            lblFiltroExamenEtiqueta.AutoSize = true;
            lblFiltroExamenEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblFiltroExamenEtiqueta.Location = new Point(15, 34);
            lblFiltroExamenEtiqueta.Name = "lblFiltroExamenEtiqueta";
            lblFiltroExamenEtiqueta.Text = "Examen";
            grpFiltro.Controls.Add(lblFiltroExamenEtiqueta);
            // 
            // cboFiltroExamen
            // 
            cboFiltroExamen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroExamen.FormattingEnabled = true;
            cboFiltroExamen.Location = new Point(85, 30);
            cboFiltroExamen.Name = "cboFiltroExamen";
            cboFiltroExamen.Size = new Size(520, 31);
            grpFiltro.Controls.Add(cboFiltroExamen);
            // 
            // grpParametros
            // 
            grpParametros.Font = new Font("Segoe UI", 10F);
            grpParametros.ForeColor = Color.FromArgb(11, 61, 110);
            grpParametros.Location = new Point(20, 154);
            grpParametros.Name = "grpParametros";
            grpParametros.Text = "Parámetros del examen";
            grpParametros.Padding = new Padding(10, 6, 10, 10);
            grpParametros.Size = new Size(1060, 220);
            grpParametros.Controls.Add(dgvParametros);
            // 
            // colOrden
            // 
            colOrden.HeaderText = "Orden";
            colOrden.Name = "colOrden";
            colOrden.FillWeight = 25F;
            colOrden.MinimumWidth = 63;
            colOrden.ReadOnly = true;
            colOrden.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Parámetro";
            colNombre.Name = "colNombre";
            colNombre.FillWeight = 140F;
            colNombre.MinimumWidth = 91;
            colNombre.ReadOnly = true;
            colNombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colUnidad
            // 
            colUnidad.HeaderText = "Unidad";
            colUnidad.Name = "colUnidad";
            colUnidad.FillWeight = 50F;
            colUnidad.MinimumWidth = 69;
            colUnidad.ReadOnly = true;
            colUnidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colHombre
            // 
            colHombre.HeaderText = "Referencia hombre";
            colHombre.Name = "colHombre";
            colHombre.FillWeight = 80F;
            colHombre.MinimumWidth = 147;
            colHombre.ReadOnly = true;
            colHombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMujer
            // 
            colMujer.HeaderText = "Referencia mujer";
            colMujer.Name = "colMujer";
            colMujer.FillWeight = 80F;
            colMujer.MinimumWidth = 134;
            colMujer.ReadOnly = true;
            colMujer.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvParametros
            // 
            estiloParametros.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloParametros.BackColor = Color.FromArgb(11, 61, 110);
            estiloParametros.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloParametros.ForeColor = Color.White;
            estiloParametros.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloParametros.SelectionForeColor = Color.White;
            estiloParametros.WrapMode = DataGridViewTriState.False;
            estiloParametros.Padding = new Padding(4, 0, 4, 0);
            alternaParametros.BackColor = Color.FromArgb(246, 249, 252);
            dgvParametros.AllowUserToAddRows = false;
            dgvParametros.AllowUserToDeleteRows = false;
            dgvParametros.AllowUserToResizeRows = false;
            dgvParametros.AlternatingRowsDefaultCellStyle = alternaParametros;
            dgvParametros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParametros.BackgroundColor = Color.White;
            dgvParametros.BorderStyle = BorderStyle.None;
            dgvParametros.ColumnHeadersDefaultCellStyle = estiloParametros;
            dgvParametros.ColumnHeadersHeight = 34;
            dgvParametros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvParametros.Columns.AddRange(new DataGridViewColumn[] { colOrden, colNombre, colUnidad, colHombre, colMujer, colEstado });
            dgvParametros.Dock = DockStyle.Fill;
            dgvParametros.EnableHeadersVisualStyles = false;
            dgvParametros.Font = new Font("Segoe UI", 9.5F);
            dgvParametros.ForeColor = Color.FromArgb(31, 35, 40);
            dgvParametros.MultiSelect = false;
            dgvParametros.Name = "dgvParametros";
            dgvParametros.ReadOnly = true;
            dgvParametros.RowHeadersVisible = false;
            dgvParametros.RowTemplate.Height = 30;
            dgvParametros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvParametros.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 386);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del parámetro";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(1060, 198);
            // 
            // lblNombreEtiqueta
            // 
            lblNombreEtiqueta.AutoSize = true;
            lblNombreEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblNombreEtiqueta.Location = new Point(15, 34);
            lblNombreEtiqueta.Name = "lblNombreEtiqueta";
            lblNombreEtiqueta.Text = "Nombre";
            grpDatos.Controls.Add(lblNombreEtiqueta);
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(132, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(388, 30);
            txtNombre.MaxLength = 100;
            grpDatos.Controls.Add(txtNombre);
            // 
            // lblOrdenEtiqueta
            // 
            lblOrdenEtiqueta.AutoSize = true;
            lblOrdenEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblOrdenEtiqueta.Location = new Point(530, 34);
            lblOrdenEtiqueta.Name = "lblOrdenEtiqueta";
            lblOrdenEtiqueta.Text = "Orden";
            grpDatos.Controls.Add(lblOrdenEtiqueta);
            // 
            // nudOrden
            // 
            nudOrden.Location = new Point(661, 30);
            nudOrden.Name = "nudOrden";
            nudOrden.Size = new Size(130, 30);
            nudOrden.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudOrden.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            nudOrden.DecimalPlaces = 0;
            nudOrden.TextAlign = HorizontalAlignment.Right;
            nudOrden.ThousandsSeparator = false;
            grpDatos.Controls.Add(nudOrden);
            // 
            // lblUnidadEtiqueta
            // 
            lblUnidadEtiqueta.AutoSize = true;
            lblUnidadEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblUnidadEtiqueta.Location = new Point(15, 74);
            lblUnidadEtiqueta.Name = "lblUnidadEtiqueta";
            lblUnidadEtiqueta.Text = "Unidad";
            grpDatos.Controls.Add(lblUnidadEtiqueta);
            // 
            // txtUnidad
            // 
            txtUnidad.BorderStyle = BorderStyle.FixedSingle;
            txtUnidad.Location = new Point(132, 70);
            txtUnidad.Name = "txtUnidad";
            txtUnidad.Size = new Size(160, 30);
            txtUnidad.MaxLength = 20;
            grpDatos.Controls.Add(txtUnidad);
            // 
            // lblReferenciaEtiqueta
            // 
            lblReferenciaEtiqueta.AutoSize = true;
            lblReferenciaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblReferenciaEtiqueta.Location = new Point(530, 74);
            lblReferenciaEtiqueta.Name = "lblReferenciaEtiqueta";
            lblReferenciaEtiqueta.Text = "Referencia (texto)";
            grpDatos.Controls.Add(lblReferenciaEtiqueta);
            // 
            // txtReferencia
            // 
            txtReferencia.BorderStyle = BorderStyle.FixedSingle;
            txtReferencia.Location = new Point(661, 70);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.Size = new Size(374, 30);
            txtReferencia.MaxLength = 100;
            grpDatos.Controls.Add(txtReferencia);
            // 
            // lblMinHombreEtiqueta
            // 
            lblMinHombreEtiqueta.AutoSize = true;
            lblMinHombreEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMinHombreEtiqueta.Location = new Point(15, 114);
            lblMinHombreEtiqueta.Name = "lblMinHombreEtiqueta";
            lblMinHombreEtiqueta.Text = "Mínimo hombre";
            grpDatos.Controls.Add(lblMinHombreEtiqueta);
            // 
            // txtMinHombre
            // 
            txtMinHombre.BorderStyle = BorderStyle.FixedSingle;
            txtMinHombre.Location = new Point(132, 110);
            txtMinHombre.Name = "txtMinHombre";
            txtMinHombre.Size = new Size(140, 30);
            txtMinHombre.MaxLength = 12;
            grpDatos.Controls.Add(txtMinHombre);
            // 
            // lblMaxHombreEtiqueta
            // 
            lblMaxHombreEtiqueta.AutoSize = true;
            lblMaxHombreEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMaxHombreEtiqueta.Location = new Point(530, 114);
            lblMaxHombreEtiqueta.Name = "lblMaxHombreEtiqueta";
            lblMaxHombreEtiqueta.Text = "Máximo hombre";
            grpDatos.Controls.Add(lblMaxHombreEtiqueta);
            // 
            // txtMaxHombre
            // 
            txtMaxHombre.BorderStyle = BorderStyle.FixedSingle;
            txtMaxHombre.Location = new Point(661, 110);
            txtMaxHombre.Name = "txtMaxHombre";
            txtMaxHombre.Size = new Size(140, 30);
            txtMaxHombre.MaxLength = 12;
            grpDatos.Controls.Add(txtMaxHombre);
            // 
            // lblMinMujerEtiqueta
            // 
            lblMinMujerEtiqueta.AutoSize = true;
            lblMinMujerEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMinMujerEtiqueta.Location = new Point(15, 154);
            lblMinMujerEtiqueta.Name = "lblMinMujerEtiqueta";
            lblMinMujerEtiqueta.Text = "Mínimo mujer";
            grpDatos.Controls.Add(lblMinMujerEtiqueta);
            // 
            // txtMinMujer
            // 
            txtMinMujer.BorderStyle = BorderStyle.FixedSingle;
            txtMinMujer.Location = new Point(132, 150);
            txtMinMujer.Name = "txtMinMujer";
            txtMinMujer.Size = new Size(140, 30);
            txtMinMujer.MaxLength = 12;
            grpDatos.Controls.Add(txtMinMujer);
            // 
            // lblMaxMujerEtiqueta
            // 
            lblMaxMujerEtiqueta.AutoSize = true;
            lblMaxMujerEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMaxMujerEtiqueta.Location = new Point(530, 154);
            lblMaxMujerEtiqueta.Name = "lblMaxMujerEtiqueta";
            lblMaxMujerEtiqueta.Text = "Máximo mujer";
            grpDatos.Controls.Add(lblMaxMujerEtiqueta);
            // 
            // txtMaxMujer
            // 
            txtMaxMujer.BorderStyle = BorderStyle.FixedSingle;
            txtMaxMujer.Location = new Point(661, 150);
            txtMaxMujer.Name = "txtMaxMujer";
            txtMaxMujer.Size = new Size(140, 30);
            txtMaxMujer.MaxLength = 12;
            grpDatos.Controls.Add(txtMaxMujer);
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
            // FrmMantParametros
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1100, 660);
            Controls.Add(grpDatos);
            Controls.Add(grpParametros);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantParametros";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Parámetros de resultados";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpParametros.ResumeLayout(false);
            grpParametros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvParametros).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudOrden).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpFiltro;
        private Label lblFiltroExamenEtiqueta;
        private ComboBox cboFiltroExamen;
        private GroupBox grpParametros;
        private DataGridView dgvParametros;
        private DataGridViewTextBoxColumn colOrden;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colUnidad;
        private DataGridViewTextBoxColumn colHombre;
        private DataGridViewTextBoxColumn colMujer;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblNombreEtiqueta;
        private TextBox txtNombre;
        private Label lblOrdenEtiqueta;
        private NumericUpDown nudOrden;
        private Label lblUnidadEtiqueta;
        private TextBox txtUnidad;
        private Label lblReferenciaEtiqueta;
        private TextBox txtReferencia;
        private Label lblMinHombreEtiqueta;
        private TextBox txtMinHombre;
        private Label lblMaxHombreEtiqueta;
        private TextBox txtMaxHombre;
        private Label lblMinMujerEtiqueta;
        private TextBox txtMinMujer;
        private Label lblMaxMujerEtiqueta;
        private TextBox txtMaxMujer;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnCerrar;
    }
}
