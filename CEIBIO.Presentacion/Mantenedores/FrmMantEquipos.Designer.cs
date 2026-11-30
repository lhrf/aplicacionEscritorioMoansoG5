namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantEquipos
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
            grpEquipos = new GroupBox();
            dgvEquipos = new DataGridView();
            DataGridViewCellStyle estiloEquipos = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaEquipos = new DataGridViewCellStyle();
            colCodigo = new DataGridViewTextBoxColumn();
            colNombre = new DataGridViewTextBoxColumn();
            colMarca = new DataGridViewTextBoxColumn();
            colModelo = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblCodigoEtiqueta = new Label();
            txtCodigo = new TextBox();
            lblNombreEtiqueta = new Label();
            txtNombre = new TextBox();
            lblMarcaEtiqueta = new Label();
            txtMarca = new TextBox();
            lblModeloEtiqueta = new Label();
            txtModelo = new TextBox();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpEquipos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).BeginInit();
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
            lblTitulo.Text = "Equipos de laboratorio";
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
            // grpEquipos
            // 
            grpEquipos.Font = new Font("Segoe UI", 10F);
            grpEquipos.ForeColor = Color.FromArgb(11, 61, 110);
            grpEquipos.Location = new Point(20, 154);
            grpEquipos.Name = "grpEquipos";
            grpEquipos.Text = "Equipos";
            grpEquipos.Padding = new Padding(10, 6, 10, 10);
            grpEquipos.Size = new Size(920, 230);
            grpEquipos.Controls.Add(dgvEquipos);
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Código";
            colCodigo.Name = "colCodigo";
            colCodigo.FillWeight = 40F;
            colCodigo.MinimumWidth = 70;
            colCodigo.ReadOnly = true;
            colCodigo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colNombre
            // 
            colNombre.HeaderText = "Nombre";
            colNombre.Name = "colNombre";
            colNombre.FillWeight = 130F;
            colNombre.MinimumWidth = 75;
            colNombre.ReadOnly = true;
            colNombre.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colMarca
            // 
            colMarca.HeaderText = "Marca";
            colMarca.Name = "colMarca";
            colMarca.FillWeight = 70F;
            colMarca.MinimumWidth = 64;
            colMarca.ReadOnly = true;
            colMarca.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colModelo
            // 
            colModelo.HeaderText = "Modelo";
            colModelo.Name = "colModelo";
            colModelo.FillWeight = 70F;
            colModelo.MinimumWidth = 72;
            colModelo.ReadOnly = true;
            colModelo.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvEquipos
            // 
            estiloEquipos.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloEquipos.BackColor = Color.FromArgb(11, 61, 110);
            estiloEquipos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloEquipos.ForeColor = Color.White;
            estiloEquipos.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloEquipos.SelectionForeColor = Color.White;
            estiloEquipos.WrapMode = DataGridViewTriState.False;
            estiloEquipos.Padding = new Padding(4, 0, 4, 0);
            alternaEquipos.BackColor = Color.FromArgb(246, 249, 252);
            dgvEquipos.AllowUserToAddRows = false;
            dgvEquipos.AllowUserToDeleteRows = false;
            dgvEquipos.AllowUserToResizeRows = false;
            dgvEquipos.AlternatingRowsDefaultCellStyle = alternaEquipos;
            dgvEquipos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipos.BackgroundColor = Color.White;
            dgvEquipos.BorderStyle = BorderStyle.None;
            dgvEquipos.ColumnHeadersDefaultCellStyle = estiloEquipos;
            dgvEquipos.ColumnHeadersHeight = 34;
            dgvEquipos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipos.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colNombre, colMarca, colModelo, colEstado });
            dgvEquipos.Dock = DockStyle.Fill;
            dgvEquipos.EnableHeadersVisualStyles = false;
            dgvEquipos.Font = new Font("Segoe UI", 9.5F);
            dgvEquipos.ForeColor = Color.FromArgb(31, 35, 40);
            dgvEquipos.MultiSelect = false;
            dgvEquipos.Name = "dgvEquipos";
            dgvEquipos.ReadOnly = true;
            dgvEquipos.RowHeadersVisible = false;
            dgvEquipos.RowTemplate.Height = 30;
            dgvEquipos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipos.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 396);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del equipo";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(920, 118);
            // 
            // lblCodigoEtiqueta
            // 
            lblCodigoEtiqueta.AutoSize = true;
            lblCodigoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblCodigoEtiqueta.Location = new Point(15, 34);
            lblCodigoEtiqueta.Name = "lblCodigoEtiqueta";
            lblCodigoEtiqueta.Text = "Código";
            grpDatos.Controls.Add(lblCodigoEtiqueta);
            // 
            // txtCodigo
            // 
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Location = new Point(78, 30);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(140, 30);
            txtCodigo.MaxLength = 10;
            grpDatos.Controls.Add(txtCodigo);
            // 
            // lblNombreEtiqueta
            // 
            lblNombreEtiqueta.AutoSize = true;
            lblNombreEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblNombreEtiqueta.Location = new Point(460, 34);
            lblNombreEtiqueta.Name = "lblNombreEtiqueta";
            lblNombreEtiqueta.Text = "Nombre";
            grpDatos.Controls.Add(lblNombreEtiqueta);
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Location = new Point(528, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(367, 30);
            txtNombre.MaxLength = 100;
            grpDatos.Controls.Add(txtNombre);
            // 
            // lblMarcaEtiqueta
            // 
            lblMarcaEtiqueta.AutoSize = true;
            lblMarcaEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMarcaEtiqueta.Location = new Point(15, 74);
            lblMarcaEtiqueta.Name = "lblMarcaEtiqueta";
            lblMarcaEtiqueta.Text = "Marca";
            grpDatos.Controls.Add(lblMarcaEtiqueta);
            // 
            // txtMarca
            // 
            txtMarca.BorderStyle = BorderStyle.FixedSingle;
            txtMarca.Location = new Point(78, 70);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(372, 30);
            txtMarca.MaxLength = 60;
            grpDatos.Controls.Add(txtMarca);
            // 
            // lblModeloEtiqueta
            // 
            lblModeloEtiqueta.AutoSize = true;
            lblModeloEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblModeloEtiqueta.Location = new Point(460, 74);
            lblModeloEtiqueta.Name = "lblModeloEtiqueta";
            lblModeloEtiqueta.Text = "Modelo";
            grpDatos.Controls.Add(lblModeloEtiqueta);
            // 
            // txtModelo
            // 
            txtModelo.BorderStyle = BorderStyle.FixedSingle;
            txtModelo.Location = new Point(528, 70);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new Size(367, 30);
            txtModelo.MaxLength = 60;
            grpDatos.Controls.Add(txtModelo);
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
            // FrmMantEquipos
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(960, 590);
            Controls.Add(grpDatos);
            Controls.Add(grpEquipos);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantEquipos";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Equipos de laboratorio";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpEquipos.ResumeLayout(false);
            grpEquipos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipos).EndInit();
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
        private GroupBox grpEquipos;
        private DataGridView dgvEquipos;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colMarca;
        private DataGridViewTextBoxColumn colModelo;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblCodigoEtiqueta;
        private TextBox txtCodigo;
        private Label lblNombreEtiqueta;
        private TextBox txtNombre;
        private Label lblMarcaEtiqueta;
        private TextBox txtMarca;
        private Label lblModeloEtiqueta;
        private TextBox txtModelo;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnCerrar;
    }
}
