namespace CEIBIO.Presentacion.Mantenedores
{
    partial class FrmMantMediosPago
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
            grpMedios = new GroupBox();
            dgvMedios = new DataGridView();
            DataGridViewCellStyle estiloMedios = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaMedios = new DataGridViewCellStyle();
            colNombre = new DataGridViewTextBoxColumn();
            colRequiere = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatos = new GroupBox();
            lblNombreEtiqueta = new Label();
            txtNombre = new TextBox();
            chkRequiere = new CheckBox();
            btnNuevo = new Button();
            btnEditar = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnInhabilitar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpFiltro.SuspendLayout();
            grpMedios.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedios).BeginInit();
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
            pnlEncabezado.Size = new Size(900, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Medios de pago";
            // 
            // grpFiltro
            // 
            grpFiltro.Font = new Font("Segoe UI", 10F);
            grpFiltro.ForeColor = Color.FromArgb(11, 61, 110);
            grpFiltro.Location = new Point(20, 64);
            grpFiltro.Name = "grpFiltro";
            grpFiltro.Text = "Buscar";
            grpFiltro.Padding = new Padding(10, 6, 10, 10);
            grpFiltro.Size = new Size(860, 78);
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
            // grpMedios
            // 
            grpMedios.Font = new Font("Segoe UI", 10F);
            grpMedios.ForeColor = Color.FromArgb(11, 61, 110);
            grpMedios.Location = new Point(20, 154);
            grpMedios.Name = "grpMedios";
            grpMedios.Text = "Medios de pago";
            grpMedios.Padding = new Padding(10, 6, 10, 10);
            grpMedios.Size = new Size(860, 220);
            grpMedios.Controls.Add(dgvMedios);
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
            // colRequiere
            // 
            colRequiere.HeaderText = "Pide N.° de operación";
            colRequiere.Name = "colRequiere";
            colRequiere.FillWeight = 70F;
            colRequiere.MinimumWidth = 166;
            colRequiere.ReadOnly = true;
            colRequiere.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // dgvMedios
            // 
            estiloMedios.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloMedios.BackColor = Color.FromArgb(11, 61, 110);
            estiloMedios.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloMedios.ForeColor = Color.White;
            estiloMedios.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloMedios.SelectionForeColor = Color.White;
            estiloMedios.WrapMode = DataGridViewTriState.False;
            estiloMedios.Padding = new Padding(4, 0, 4, 0);
            alternaMedios.BackColor = Color.FromArgb(246, 249, 252);
            dgvMedios.AllowUserToAddRows = false;
            dgvMedios.AllowUserToDeleteRows = false;
            dgvMedios.AllowUserToResizeRows = false;
            dgvMedios.AlternatingRowsDefaultCellStyle = alternaMedios;
            dgvMedios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMedios.BackgroundColor = Color.White;
            dgvMedios.BorderStyle = BorderStyle.None;
            dgvMedios.ColumnHeadersDefaultCellStyle = estiloMedios;
            dgvMedios.ColumnHeadersHeight = 34;
            dgvMedios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMedios.Columns.AddRange(new DataGridViewColumn[] { colNombre, colRequiere, colEstado });
            dgvMedios.Dock = DockStyle.Fill;
            dgvMedios.EnableHeadersVisualStyles = false;
            dgvMedios.Font = new Font("Segoe UI", 9.5F);
            dgvMedios.ForeColor = Color.FromArgb(31, 35, 40);
            dgvMedios.MultiSelect = false;
            dgvMedios.Name = "dgvMedios";
            dgvMedios.ReadOnly = true;
            dgvMedios.RowHeadersVisible = false;
            dgvMedios.RowTemplate.Height = 30;
            dgvMedios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMedios.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpDatos
            // 
            grpDatos.Font = new Font("Segoe UI", 10F);
            grpDatos.ForeColor = Color.FromArgb(11, 61, 110);
            grpDatos.Location = new Point(20, 386);
            grpDatos.Name = "grpDatos";
            grpDatos.Text = "Datos del medio de pago";
            grpDatos.Padding = new Padding(10, 6, 10, 10);
            grpDatos.Size = new Size(860, 78);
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
            txtNombre.Size = new Size(337, 30);
            txtNombre.MaxLength = 40;
            grpDatos.Controls.Add(txtNombre);
            // 
            // chkRequiere
            // 
            chkRequiere.AutoSize = true;
            chkRequiere.ForeColor = Color.FromArgb(31, 35, 40);
            chkRequiere.Location = new Point(430, 34);
            chkRequiere.Name = "chkRequiere";
            chkRequiere.Text = "Pide número de operación";
            chkRequiere.UseVisualStyleBackColor = true;
            grpDatos.Controls.Add(chkRequiere);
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
            flpBotones.Size = new Size(900, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmMantMediosPago
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(900, 540);
            Controls.Add(grpDatos);
            Controls.Add(grpMedios);
            Controls.Add(grpFiltro);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmMantMediosPago";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Medios de pago";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpFiltro.ResumeLayout(false);
            grpFiltro.PerformLayout();
            grpMedios.ResumeLayout(false);
            grpMedios.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedios).EndInit();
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
        private GroupBox grpMedios;
        private DataGridView dgvMedios;
        private DataGridViewTextBoxColumn colNombre;
        private DataGridViewTextBoxColumn colRequiere;
        private DataGridViewTextBoxColumn colEstado;
        private GroupBox grpDatos;
        private Label lblNombreEtiqueta;
        private TextBox txtNombre;
        private CheckBox chkRequiere;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnInhabilitar;
        private Button btnCerrar;
    }
}
