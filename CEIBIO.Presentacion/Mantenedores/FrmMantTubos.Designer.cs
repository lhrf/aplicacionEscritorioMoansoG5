namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantTubos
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
            grpTubos = new GroupBox();
            dgvTubos = new DataGridView();
            DataGridViewCellStyle estiloTubos = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaTubos = new DataGridViewCellStyle();
            colNombre = new DataGridViewTextBoxColumn();
            colColor = new DataGridViewTextBoxColumn();
            colAditivo = new DataGridViewTextBoxColumn();
            colMinutos = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblNombreEtiqueta = new Label();
            txtNombre = new TextBox();
            lblColorEtiqueta = new Label();
            txtColor = new TextBox();
            lblAditivoEtiqueta = new Label();
            txtAditivo = new TextBox();
            lblMinutosEtiqueta = new Label();
            nudMinutos = new NumericUpDown();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpTubos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTubos).BeginInit();
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutos).BeginInit();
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
            lblTitulo.Text = "Tubos y recipientes";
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
            // grpTubos
            // 
            grpTubos.Font = new Font("Segoe UI", 10F);
            grpTubos.ForeColor = Color.FromArgb(11, 61, 110);
            grpTubos.Location = new Point(20, 154);
            grpTubos.Name = "grpTubos";
            grpTubos.Text = "Tubos y recipientes";
            grpTubos.Padding = new Padding(10, 6, 10, 10);
            grpTubos.Size = new Size(920, 230);
            grpTubos.Controls.Add(dgvTubos);
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.FillWeight = 120F;
            colNombre.MinimumWidth = 75;
            colNombre.ReadOnly = true;
            colNombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colColor
            // 
            colColor.HeaderText = "Color de tapa";
            colColor.Name = "colColor";
            colColor.FillWeight = 60F;
            colColor.MinimumWidth = 111;
            colColor.ReadOnly = true;
            colColor.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAditivo
            // 
            colAditivo.HeaderText = "Aditivo";
            colAditivo.Name = "colAditivo";
            colAditivo.FillWeight = 90F;
            colAditivo.MinimumWidth = 69;
            colAditivo.ReadOnly = true;
            colAditivo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMinutos
            // 
            colMinutos.HeaderText = "Centrifugación (min)";
            colMinutos.Name = "colMinutos";
            colMinutos.FillWeight = 50F;
            colMinutos.MinimumWidth = 159;
            colMinutos.ReadOnly = true;
            colMinutos.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvTubos
            // 
            estiloTubos.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloTubos.BackColor = Color.FromArgb(11, 61, 110);
            estiloTubos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloTubos.ForeColor = Color.White;
            estiloTubos.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloTubos.SelectionForeColor = Color.White;
            estiloTubos.WrapMode = DataGridViewTriState.False;
            estiloTubos.Padding = new Padding(4, 0, 4, 0);
            alternaTubos.BackColor = Color.FromArgb(246, 249, 252);
            dgvTubos.AllowUserToAddRows = false;
            dgvTubos.AllowUserToDeleteRows = false;
            dgvTubos.AllowUserToResizeRows = false;
            dgvTubos.AlternatingRowsDefaultCellStyle = alternaTubos;
            dgvTubos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTubos.BackgroundColor = Color.White;
            dgvTubos.BorderStyle = BorderStyle.None;
            dgvTubos.ColumnHeadersDefaultCellStyle = estiloTubos;
            dgvTubos.ColumnHeadersHeight = 34;
            dgvTubos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTubos.Columns.AddRange(new DataGridViewColumn[] { colNombre, colColor, colAditivo, colMinutos, colEstado });
            dgvTubos.Dock = DockStyle.Fill;
            dgvTubos.EnableHeadersVisualStyles = false;
            dgvTubos.Font = new Font("Segoe UI", 9.5F);
            dgvTubos.ForeColor = Color.FromArgb(31, 35, 40);
            dgvTubos.MultiSelect = false;
            dgvTubos.Name = "dgvTubos";
            dgvTubos.ReadOnly = true;
            dgvTubos.RowHeadersVisible = false;
            dgvTubos.RowTemplate.Height = 30;
            dgvTubos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTubos.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 396);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del tubo";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(920, 118);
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
            txtNombre.Location = new Point(83, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(367, 30);
            txtNombre.MaxLength = 60;
            grpDatos.Controls.Add(txtNombre);
            // 
            // lblColorEtiqueta
            // 
            lblColorEtiqueta.AutoSize = true;
            lblColorEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblColorEtiqueta.Location = new Point(460, 34);
            lblColorEtiqueta.Name = "lblColorEtiqueta";
            lblColorEtiqueta.Text = "Color de tapa";
            grpDatos.Controls.Add(lblColorEtiqueta);
            // 
            // txtColor
            // 
            txtColor.BorderStyle = BorderStyle.FixedSingle;
            txtColor.Location = new Point(609, 30);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(286, 30);
            txtColor.MaxLength = 30;
            grpDatos.Controls.Add(txtColor);
            // 
            // lblAditivoEtiqueta
            // 
            lblAditivoEtiqueta.AutoSize = true;
            lblAditivoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblAditivoEtiqueta.Location = new Point(15, 74);
            lblAditivoEtiqueta.Name = "lblAditivoEtiqueta";
            lblAditivoEtiqueta.Text = "Aditivo";
            grpDatos.Controls.Add(lblAditivoEtiqueta);
            // 
            // txtAditivo
            // 
            txtAditivo.BorderStyle = BorderStyle.FixedSingle;
            txtAditivo.Location = new Point(83, 70);
            txtAditivo.Name = "txtAditivo";
            txtAditivo.Size = new Size(367, 30);
            txtAditivo.MaxLength = 60;
            grpDatos.Controls.Add(txtAditivo);
            // 
            // lblMinutosEtiqueta
            // 
            lblMinutosEtiqueta.AutoSize = true;
            lblMinutosEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMinutosEtiqueta.Location = new Point(460, 74);
            lblMinutosEtiqueta.Name = "lblMinutosEtiqueta";
            lblMinutosEtiqueta.Text = "Centrifugación (min)";
            grpDatos.Controls.Add(lblMinutosEtiqueta);
            // 
            // nudMinutos
            // 
            nudMinutos.Location = new Point(609, 70);
            nudMinutos.Name = "nudMinutos";
            nudMinutos.Size = new Size(130, 30);
            nudMinutos.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudMinutos.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            nudMinutos.DecimalPlaces = 0;
            nudMinutos.TextAlign = HorizontalAlignment.Right;
            nudMinutos.ThousandsSeparator = false;
            grpDatos.Controls.Add(nudMinutos);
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
            // FrmMantTubos
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(960, 590);
            Controls.Add(grpDatos);
            Controls.Add(grpTubos);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantTubos";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tubos y recipientes";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpTubos.ResumeLayout(false);
            grpTubos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTubos).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinutos).EndInit();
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
        private GroupBox grpTubos;
        private DataGridView dgvTubos;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colColor;
        private DataGridViewTextBoxColumn colAditivo;
        private DataGridViewTextBoxColumn colMinutos;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblNombreEtiqueta;
        private TextBox txtNombre;
        private Label lblColorEtiqueta;
        private TextBox txtColor;
        private Label lblAditivoEtiqueta;
        private TextBox txtAditivo;
        private Label lblMinutosEtiqueta;
        private NumericUpDown nudMinutos;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnCerrar;
    }
}
