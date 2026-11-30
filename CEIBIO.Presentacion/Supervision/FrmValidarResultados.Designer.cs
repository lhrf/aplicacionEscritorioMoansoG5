namespace CEIBIO.Presentacion.Supervision
{
    partial class FrmValidarResultados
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
            grpAtenciones = new GroupBox();
            dgvAtenciones = new DataGridView();
            DataGridViewCellStyle estiloAtenciones = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaAtenciones = new DataGridViewCellStyle();
            colNumero = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colDni = new DataGridViewTextBoxColumn();
            colSexo = new DataGridViewTextBoxColumn();
            colEdad = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            grpResultados = new GroupBox();
            dgvResultados = new DataGridView();
            DataGridViewCellStyle estiloResultados = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaResultados = new DataGridViewCellStyle();
            colExamen = new DataGridViewTextBoxColumn();
            colParametro = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
            colUnidad = new DataGridViewTextBoxColumn();
            colReferencia = new DataGridViewTextBoxColumn();
            colFuera = new DataGridViewTextBoxColumn();
            grpRepetir = new GroupBox();
            lblExamenEtiqueta = new Label();
            cboExamen = new ComboBox();
            lblMotivoEtiqueta = new Label();
            txtMotivo = new TextBox();
            btnAprobar = new Button();
            btnRepetir = new Button();
            btnVistaPrevia = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpAtenciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtenciones).BeginInit();
            grpResultados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            grpRepetir.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1120, 50);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Validar resultados";
            // 
            // grpBuscar
            // 
            grpBuscar.Font = new Font("Segoe UI", 10F);
            grpBuscar.ForeColor = Color.FromArgb(11, 61, 110);
            grpBuscar.Location = new Point(20, 64);
            grpBuscar.Name = "grpBuscar";
            grpBuscar.Text = "Buscar en la lista";
            grpBuscar.Padding = new Padding(10, 6, 10, 10);
            grpBuscar.Size = new Size(1080, 78);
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
            // grpAtenciones
            // 
            grpAtenciones.Font = new Font("Segoe UI", 10F);
            grpAtenciones.ForeColor = Color.FromArgb(11, 61, 110);
            grpAtenciones.Location = new Point(20, 154);
            grpAtenciones.Name = "grpAtenciones";
            grpAtenciones.Text = "Atenciones pendientes de validación";
            grpAtenciones.Padding = new Padding(10, 6, 10, 10);
            grpAtenciones.Size = new Size(1080, 160);
            grpAtenciones.Controls.Add(dgvAtenciones);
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
            // colSexo
            // 
            colSexo.HeaderText = "Sexo";
            colSexo.Name = "colSexo";
            colSexo.FillWeight = 50F;
            colSexo.MinimumWidth = 55;
            colSexo.ReadOnly = true;
            colSexo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colEdad
            // 
            colEdad.HeaderText = "Edad";
            colEdad.Name = "colEdad";
            colEdad.FillWeight = 30F;
            colEdad.MinimumWidth = 56;
            colEdad.ReadOnly = true;
            colEdad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colExamenes
            // 
            colExamenes.HeaderText = "Exámenes";
            colExamenes.Name = "colExamenes";
            colExamenes.FillWeight = 200F;
            colExamenes.MinimumWidth = 91;
            colExamenes.ReadOnly = true;
            colExamenes.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvAtenciones
            // 
            estiloAtenciones.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloAtenciones.BackColor = Color.FromArgb(11, 61, 110);
            estiloAtenciones.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloAtenciones.ForeColor = Color.White;
            estiloAtenciones.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloAtenciones.SelectionForeColor = Color.White;
            estiloAtenciones.WrapMode = DataGridViewTriState.False;
            estiloAtenciones.Padding = new Padding(4, 0, 4, 0);
            alternaAtenciones.BackColor = Color.FromArgb(246, 249, 252);
            dgvAtenciones.AllowUserToAddRows = false;
            dgvAtenciones.AllowUserToDeleteRows = false;
            dgvAtenciones.AllowUserToResizeRows = false;
            dgvAtenciones.AlternatingRowsDefaultCellStyle = alternaAtenciones;
            dgvAtenciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAtenciones.BackgroundColor = Color.White;
            dgvAtenciones.BorderStyle = BorderStyle.None;
            dgvAtenciones.ColumnHeadersDefaultCellStyle = estiloAtenciones;
            dgvAtenciones.ColumnHeadersHeight = 34;
            dgvAtenciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAtenciones.Columns.AddRange(new DataGridViewColumn[] { colNumero, colPaciente, colDni, colSexo, colEdad, colExamenes });
            dgvAtenciones.Dock = DockStyle.Fill;
            dgvAtenciones.EnableHeadersVisualStyles = false;
            dgvAtenciones.Font = new Font("Segoe UI", 9.5F);
            dgvAtenciones.ForeColor = Color.FromArgb(31, 35, 40);
            dgvAtenciones.MultiSelect = false;
            dgvAtenciones.Name = "dgvAtenciones";
            dgvAtenciones.ReadOnly = true;
            dgvAtenciones.RowHeadersVisible = false;
            dgvAtenciones.RowTemplate.Height = 30;
            dgvAtenciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAtenciones.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpResultados
            // 
            grpResultados.Font = new Font("Segoe UI", 10F);
            grpResultados.ForeColor = Color.FromArgb(11, 61, 110);
            grpResultados.Location = new Point(20, 326);
            grpResultados.Name = "grpResultados";
            grpResultados.Text = "Resultados registrados";
            grpResultados.Padding = new Padding(10, 6, 10, 10);
            grpResultados.Size = new Size(1080, 220);
            grpResultados.Controls.Add(dgvResultados);
            // 
            // colExamen
            // 
            colExamen.HeaderText = "Examen";
            colExamen.Name = "colExamen";
            colExamen.FillWeight = 110F;
            colExamen.MinimumWidth = 75;
            colExamen.ReadOnly = true;
            colExamen.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colParametro
            // 
            colParametro.HeaderText = "Parámetro";
            colParametro.Name = "colParametro";
            colParametro.FillWeight = 110F;
            colParametro.MinimumWidth = 91;
            colParametro.ReadOnly = true;
            colParametro.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colValor
            // 
            colValor.HeaderText = "Resultado";
            colValor.Name = "colValor";
            colValor.FillWeight = 50F;
            colValor.MinimumWidth = 88;
            colValor.ReadOnly = true;
            colValor.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colUnidad
            // 
            colUnidad.HeaderText = "Unidad";
            colUnidad.Name = "colUnidad";
            colUnidad.FillWeight = 45F;
            colUnidad.MinimumWidth = 69;
            colUnidad.ReadOnly = true;
            colUnidad.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colReferencia
            // 
            colReferencia.HeaderText = "Referencia";
            colReferencia.Name = "colReferencia";
            colReferencia.FillWeight = 80F;
            colReferencia.MinimumWidth = 93;
            colReferencia.ReadOnly = true;
            colReferencia.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFuera
            // 
            colFuera.HeaderText = "Fuera de rango";
            colFuera.Name = "colFuera";
            colFuera.FillWeight = 40F;
            colFuera.MinimumWidth = 121;
            colFuera.ReadOnly = true;
            colFuera.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvResultados
            // 
            estiloResultados.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloResultados.BackColor = Color.FromArgb(11, 61, 110);
            estiloResultados.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloResultados.ForeColor = Color.White;
            estiloResultados.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloResultados.SelectionForeColor = Color.White;
            estiloResultados.WrapMode = DataGridViewTriState.False;
            estiloResultados.Padding = new Padding(4, 0, 4, 0);
            alternaResultados.BackColor = Color.FromArgb(246, 249, 252);
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AllowUserToResizeRows = false;
            dgvResultados.AlternatingRowsDefaultCellStyle = alternaResultados;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = Color.White;
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.ColumnHeadersDefaultCellStyle = estiloResultados;
            dgvResultados.ColumnHeadersHeight = 34;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colExamen, colParametro, colValor, colUnidad, colReferencia, colFuera });
            dgvResultados.Dock = DockStyle.Fill;
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.Font = new Font("Segoe UI", 9.5F);
            dgvResultados.ForeColor = Color.FromArgb(31, 35, 40);
            dgvResultados.MultiSelect = false;
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.RowTemplate.Height = 30;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpRepetir
            // 
            grpRepetir.Font = new Font("Segoe UI", 10F);
            grpRepetir.ForeColor = Color.FromArgb(11, 61, 110);
            grpRepetir.Location = new Point(20, 558);
            grpRepetir.Name = "grpRepetir";
            grpRepetir.Text = "Pedir repetición de un análisis";
            grpRepetir.Padding = new Padding(10, 6, 10, 10);
            grpRepetir.Size = new Size(1080, 78);
            // 
            // lblExamenEtiqueta
            // 
            lblExamenEtiqueta.AutoSize = true;
            lblExamenEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblExamenEtiqueta.Location = new Point(15, 34);
            lblExamenEtiqueta.Name = "lblExamenEtiqueta";
            lblExamenEtiqueta.Text = "Examen";
            grpRepetir.Controls.Add(lblExamenEtiqueta);
            // 
            // cboExamen
            // 
            cboExamen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExamen.FormattingEnabled = true;
            cboExamen.Location = new Point(95, 30);
            cboExamen.Name = "cboExamen";
            cboExamen.Size = new Size(435, 31);
            grpRepetir.Controls.Add(cboExamen);
            // 
            // lblMotivoEtiqueta
            // 
            lblMotivoEtiqueta.AutoSize = true;
            lblMotivoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblMotivoEtiqueta.Location = new Point(540, 34);
            lblMotivoEtiqueta.Name = "lblMotivoEtiqueta";
            lblMotivoEtiqueta.Text = "Motivo";
            grpRepetir.Controls.Add(lblMotivoEtiqueta);
            // 
            // txtMotivo
            // 
            txtMotivo.BorderStyle = BorderStyle.FixedSingle;
            txtMotivo.Location = new Point(610, 30);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(445, 30);
            grpRepetir.Controls.Add(txtMotivo);
            // 
            // btnAprobar
            // 
            btnAprobar.Cursor = Cursors.Hand;
            btnAprobar.FlatStyle = FlatStyle.Flat;
            btnAprobar.Name = "btnAprobar";
            btnAprobar.Size = new Size(220, 36);
            btnAprobar.Text = "Aprobar y generar reporte";
            btnAprobar.UseVisualStyleBackColor = false;
            btnAprobar.Margin = new Padding(6, 0, 0, 0);
            btnAprobar.BackColor = Color.FromArgb(11, 61, 110);
            btnAprobar.ForeColor = Color.White;
            btnAprobar.FlatAppearance.BorderSize = 0;
            btnAprobar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnRepetir
            // 
            btnRepetir.Cursor = Cursors.Hand;
            btnRepetir.FlatStyle = FlatStyle.Flat;
            btnRepetir.Name = "btnRepetir";
            btnRepetir.Size = new Size(150, 36);
            btnRepetir.Text = "Pedir repetición";
            btnRepetir.UseVisualStyleBackColor = false;
            btnRepetir.Margin = new Padding(6, 0, 0, 0);
            btnRepetir.BackColor = Color.FromArgb(180, 35, 24);
            btnRepetir.ForeColor = Color.White;
            btnRepetir.FlatAppearance.BorderSize = 0;
            btnRepetir.FlatAppearance.MouseOverBackColor = Color.FromArgb(143, 28, 19);
            // 
            // btnVistaPrevia
            // 
            btnVistaPrevia.Cursor = Cursors.Hand;
            btnVistaPrevia.FlatStyle = FlatStyle.Flat;
            btnVistaPrevia.Name = "btnVistaPrevia";
            btnVistaPrevia.Size = new Size(130, 36);
            btnVistaPrevia.Text = "Vista previa";
            btnVistaPrevia.UseVisualStyleBackColor = false;
            btnVistaPrevia.Margin = new Padding(6, 0, 0, 0);
            btnVistaPrevia.BackColor = Color.White;
            btnVistaPrevia.ForeColor = Color.FromArgb(11, 61, 110);
            btnVistaPrevia.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            btnVistaPrevia.FlatAppearance.MouseOverBackColor = Color.FromArgb(238, 244, 251);
            // 
            // btnActualizar
            // 
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(110, 36);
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
            flpBotones.Controls.Add(btnVistaPrevia);
            flpBotones.Controls.Add(btnRepetir);
            flpBotones.Controls.Add(btnAprobar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1120, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmValidarResultados
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1120, 712);
            Controls.Add(grpRepetir);
            Controls.Add(grpResultados);
            Controls.Add(grpAtenciones);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmValidarResultados";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Validar resultados";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpAtenciones.ResumeLayout(false);
            grpAtenciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAtenciones).EndInit();
            grpResultados.ResumeLayout(false);
            grpResultados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            grpRepetir.ResumeLayout(false);
            grpRepetir.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpBuscar;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private GroupBox grpAtenciones;
        private DataGridView dgvAtenciones;
        private DataGridViewTextBoxColumn colNumero;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colDni;
        private DataGridViewTextBoxColumn colSexo;
        private DataGridViewTextBoxColumn colEdad;
        private DataGridViewTextBoxColumn colExamenes;
        private GroupBox grpResultados;
        private DataGridView dgvResultados;
        private DataGridViewTextBoxColumn colExamen;
        private DataGridViewTextBoxColumn colParametro;
        private DataGridViewTextBoxColumn colValor;
        private DataGridViewTextBoxColumn colUnidad;
        private DataGridViewTextBoxColumn colReferencia;
        private DataGridViewTextBoxColumn colFuera;
        private GroupBox grpRepetir;
        private Label lblExamenEtiqueta;
        private ComboBox cboExamen;
        private Label lblMotivoEtiqueta;
        private TextBox txtMotivo;
        private Button btnAprobar;
        private Button btnRepetir;
        private Button btnVistaPrevia;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}
