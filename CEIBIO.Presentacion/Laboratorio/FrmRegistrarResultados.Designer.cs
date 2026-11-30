namespace CEIBIO.Presentacion.Laboratorio
{
    partial class FrmRegistrarResultados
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
            grpMuestras = new GroupBox();
            dgvMuestras = new DataGridView();
            DataGridViewCellStyle estiloMuestras = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaMuestras = new DataGridViewCellStyle();
            colCodigo = new DataGridViewTextBoxColumn();
            colAtencion = new DataGridViewTextBoxColumn();
            colPaciente = new DataGridViewTextBoxColumn();
            colRecepcion = new DataGridViewTextBoxColumn();
            colExamenes = new DataGridViewTextBoxColumn();
            colAvance = new DataGridViewTextBoxColumn();
            grpExamen = new GroupBox();
            lblPacienteEtiqueta = new Label();
            txtPaciente = new TextBox();
            lblSexoEdadEtiqueta = new Label();
            txtSexoEdad = new TextBox();
            lblExamenEtiqueta = new Label();
            cboExamen = new ComboBox();
            lblEquipoEtiqueta = new Label();
            cboEquipo = new ComboBox();
            lblObservacionEtiqueta = new Label();
            txtObservacion = new TextBox();
            lblRepetirEtiqueta = new Label();
            txtRepetir = new TextBox();
            grpResultados = new GroupBox();
            dgvResultados = new DataGridView();
            DataGridViewCellStyle estiloResultados = new DataGridViewCellStyle();
            DataGridViewCellStyle alternaResultados = new DataGridViewCellStyle();
            colParametro = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
            colUnidad = new DataGridViewTextBoxColumn();
            colReferencia = new DataGridViewTextBoxColumn();
            colFuera = new DataGridViewTextBoxColumn();
            btnGuardar = new Button();
            btnEnviar = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            pnlEncabezado.SuspendLayout();
            flpBotones.SuspendLayout();
            grpBuscar.SuspendLayout();
            grpMuestras.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMuestras).BeginInit();
            grpExamen.SuspendLayout();
            grpResultados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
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
            lblTitulo.Text = "Registrar resultados";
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
            lblBuscarEtiqueta.Text = "Muestra, DNI o paciente";
            grpBuscar.Controls.Add(lblBuscarEtiqueta);
            // 
            // txtBuscar
            // 
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Location = new Point(187, 30);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(340, 30);
            txtBuscar.MaxLength = 60;
            grpBuscar.Controls.Add(txtBuscar);
            // 
            // grpMuestras
            // 
            grpMuestras.Font = new Font("Segoe UI", 10F);
            grpMuestras.ForeColor = Color.FromArgb(11, 61, 110);
            grpMuestras.Location = new Point(20, 154);
            grpMuestras.Name = "grpMuestras";
            grpMuestras.Text = "Muestras en análisis";
            grpMuestras.Padding = new Padding(10, 6, 10, 10);
            grpMuestras.Size = new Size(1080, 120);
            grpMuestras.Controls.Add(dgvMuestras);
            // 
            // colCodigo
            // 
            colCodigo.HeaderText = "Muestra";
            colCodigo.Name = "colCodigo";
            colCodigo.FillWeight = 50F;
            colCodigo.MinimumWidth = 77;
            colCodigo.ReadOnly = true;
            colCodigo.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colRecepcion
            // 
            colRecepcion.HeaderText = "Recibida";
            colRecepcion.Name = "colRecepcion";
            colRecepcion.FillWeight = 65F;
            colRecepcion.MinimumWidth = 79;
            colRecepcion.ReadOnly = true;
            colRecepcion.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colAvance
            // 
            colAvance.HeaderText = "Enviados";
            colAvance.Name = "colAvance";
            colAvance.FillWeight = 45F;
            colAvance.MinimumWidth = 82;
            colAvance.ReadOnly = true;
            colAvance.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dgvMuestras
            // 
            estiloMuestras.Alignment = DataGridViewContentAlignment.MiddleLeft;
            estiloMuestras.BackColor = Color.FromArgb(11, 61, 110);
            estiloMuestras.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            estiloMuestras.ForeColor = Color.White;
            estiloMuestras.SelectionBackColor = Color.FromArgb(11, 61, 110);
            estiloMuestras.SelectionForeColor = Color.White;
            estiloMuestras.WrapMode = DataGridViewTriState.False;
            estiloMuestras.Padding = new Padding(4, 0, 4, 0);
            alternaMuestras.BackColor = Color.FromArgb(246, 249, 252);
            dgvMuestras.AllowUserToAddRows = false;
            dgvMuestras.AllowUserToDeleteRows = false;
            dgvMuestras.AllowUserToResizeRows = false;
            dgvMuestras.AlternatingRowsDefaultCellStyle = alternaMuestras;
            dgvMuestras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMuestras.BackgroundColor = Color.White;
            dgvMuestras.BorderStyle = BorderStyle.None;
            dgvMuestras.ColumnHeadersDefaultCellStyle = estiloMuestras;
            dgvMuestras.ColumnHeadersHeight = 34;
            dgvMuestras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMuestras.Columns.AddRange(new DataGridViewColumn[] { colCodigo, colAtencion, colPaciente, colRecepcion, colExamenes, colAvance });
            dgvMuestras.Dock = DockStyle.Fill;
            dgvMuestras.EnableHeadersVisualStyles = false;
            dgvMuestras.Font = new Font("Segoe UI", 9.5F);
            dgvMuestras.ForeColor = Color.FromArgb(31, 35, 40);
            dgvMuestras.MultiSelect = false;
            dgvMuestras.Name = "dgvMuestras";
            dgvMuestras.ReadOnly = true;
            dgvMuestras.RowHeadersVisible = false;
            dgvMuestras.RowTemplate.Height = 30;
            dgvMuestras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMuestras.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // grpExamen
            // 
            grpExamen.Font = new Font("Segoe UI", 10F);
            grpExamen.ForeColor = Color.FromArgb(11, 61, 110);
            grpExamen.Location = new Point(20, 286);
            grpExamen.Name = "grpExamen";
            grpExamen.Text = "Examen";
            grpExamen.Padding = new Padding(10, 6, 10, 10);
            grpExamen.Size = new Size(1080, 158);
            // 
            // lblPacienteEtiqueta
            // 
            lblPacienteEtiqueta.AutoSize = true;
            lblPacienteEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblPacienteEtiqueta.Location = new Point(15, 34);
            lblPacienteEtiqueta.Name = "lblPacienteEtiqueta";
            lblPacienteEtiqueta.Text = "Paciente";
            grpExamen.Controls.Add(lblPacienteEtiqueta);
            // 
            // txtPaciente
            // 
            txtPaciente.BorderStyle = BorderStyle.FixedSingle;
            txtPaciente.Location = new Point(113, 30);
            txtPaciente.Name = "txtPaciente";
            txtPaciente.Size = new Size(417, 30);
            txtPaciente.ReadOnly = true;
            txtPaciente.BackColor = Color.FromArgb(243, 244, 246);
            txtPaciente.TabStop = false;
            grpExamen.Controls.Add(txtPaciente);
            // 
            // lblSexoEdadEtiqueta
            // 
            lblSexoEdadEtiqueta.AutoSize = true;
            lblSexoEdadEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblSexoEdadEtiqueta.Location = new Point(540, 34);
            lblSexoEdadEtiqueta.Name = "lblSexoEdadEtiqueta";
            lblSexoEdadEtiqueta.Text = "Sexo y edad";
            grpExamen.Controls.Add(lblSexoEdadEtiqueta);
            // 
            // txtSexoEdad
            // 
            txtSexoEdad.BorderStyle = BorderStyle.FixedSingle;
            txtSexoEdad.Location = new Point(690, 30);
            txtSexoEdad.Name = "txtSexoEdad";
            txtSexoEdad.Size = new Size(365, 30);
            txtSexoEdad.ReadOnly = true;
            txtSexoEdad.BackColor = Color.FromArgb(243, 244, 246);
            txtSexoEdad.TabStop = false;
            grpExamen.Controls.Add(txtSexoEdad);
            // 
            // lblExamenEtiqueta
            // 
            lblExamenEtiqueta.AutoSize = true;
            lblExamenEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblExamenEtiqueta.Location = new Point(15, 74);
            lblExamenEtiqueta.Name = "lblExamenEtiqueta";
            lblExamenEtiqueta.Text = "Examen";
            grpExamen.Controls.Add(lblExamenEtiqueta);
            // 
            // cboExamen
            // 
            cboExamen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboExamen.FormattingEnabled = true;
            cboExamen.Location = new Point(113, 70);
            cboExamen.Name = "cboExamen";
            cboExamen.Size = new Size(417, 31);
            grpExamen.Controls.Add(cboExamen);
            // 
            // lblEquipoEtiqueta
            // 
            lblEquipoEtiqueta.AutoSize = true;
            lblEquipoEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblEquipoEtiqueta.Location = new Point(540, 74);
            lblEquipoEtiqueta.Name = "lblEquipoEtiqueta";
            lblEquipoEtiqueta.Text = "Equipo";
            grpExamen.Controls.Add(lblEquipoEtiqueta);
            // 
            // cboEquipo
            // 
            cboEquipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEquipo.FormattingEnabled = true;
            cboEquipo.Location = new Point(690, 70);
            cboEquipo.Name = "cboEquipo";
            cboEquipo.Size = new Size(365, 31);
            grpExamen.Controls.Add(cboEquipo);
            // 
            // lblObservacionEtiqueta
            // 
            lblObservacionEtiqueta.AutoSize = true;
            lblObservacionEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblObservacionEtiqueta.Location = new Point(15, 114);
            lblObservacionEtiqueta.Name = "lblObservacionEtiqueta";
            lblObservacionEtiqueta.Text = "Observación";
            grpExamen.Controls.Add(lblObservacionEtiqueta);
            // 
            // txtObservacion
            // 
            txtObservacion.BorderStyle = BorderStyle.FixedSingle;
            txtObservacion.Location = new Point(113, 110);
            txtObservacion.Name = "txtObservacion";
            txtObservacion.Size = new Size(417, 30);
            grpExamen.Controls.Add(txtObservacion);
            // 
            // lblRepetirEtiqueta
            // 
            lblRepetirEtiqueta.AutoSize = true;
            lblRepetirEtiqueta.ForeColor = Color.FromArgb(31, 35, 40);
            lblRepetirEtiqueta.Location = new Point(540, 114);
            lblRepetirEtiqueta.Name = "lblRepetirEtiqueta";
            lblRepetirEtiqueta.Text = "Pedido de repetición";
            grpExamen.Controls.Add(lblRepetirEtiqueta);
            // 
            // txtRepetir
            // 
            txtRepetir.BorderStyle = BorderStyle.FixedSingle;
            txtRepetir.Location = new Point(690, 110);
            txtRepetir.Name = "txtRepetir";
            txtRepetir.Size = new Size(365, 30);
            txtRepetir.ReadOnly = true;
            txtRepetir.BackColor = Color.FromArgb(243, 244, 246);
            txtRepetir.TabStop = false;
            grpExamen.Controls.Add(txtRepetir);
            // 
            // grpResultados
            // 
            grpResultados.Font = new Font("Segoe UI", 10F);
            grpResultados.ForeColor = Color.FromArgb(11, 61, 110);
            grpResultados.Location = new Point(20, 456);
            grpResultados.Name = "grpResultados";
            grpResultados.Text = "Resultados (escriba en la columna Resultado)";
            grpResultados.Padding = new Padding(10, 6, 10, 10);
            grpResultados.Size = new Size(1080, 180);
            grpResultados.Controls.Add(dgvResultados);
            // 
            // colParametro
            // 
            colParametro.HeaderText = "Parámetro";
            colParametro.Name = "colParametro";
            colParametro.FillWeight = 120F;
            colParametro.MinimumWidth = 91;
            colParametro.ReadOnly = true;
            colParametro.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colValor
            // 
            colValor.HeaderText = "Resultado";
            colValor.Name = "colValor";
            colValor.FillWeight = 60F;
            colValor.MinimumWidth = 88;
            colValor.ReadOnly = false;
            colValor.SortMode = DataGridViewColumnSortMode.NotSortable;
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
            // colReferencia
            // 
            colReferencia.HeaderText = "Referencia";
            colReferencia.Name = "colReferencia";
            colReferencia.FillWeight = 90F;
            colReferencia.MinimumWidth = 93;
            colReferencia.ReadOnly = true;
            colReferencia.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colFuera
            // 
            colFuera.HeaderText = "Fuera de rango";
            colFuera.Name = "colFuera";
            colFuera.FillWeight = 45F;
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
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colParametro, colValor, colUnidad, colReferencia, colFuera });
            dgvResultados.Dock = DockStyle.Fill;
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.Font = new Font("Segoe UI", 9.5F);
            dgvResultados.ForeColor = Color.FromArgb(31, 35, 40);
            dgvResultados.MultiSelect = false;
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = false;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.RowTemplate.Height = 30;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.GridColor = Color.FromArgb(229, 231, 235);
            // 
            // btnGuardar
            // 
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(170, 36);
            btnGuardar.Text = "Guardar resultados";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Margin = new Padding(6, 0, 0, 0);
            btnGuardar.BackColor = Color.FromArgb(11, 61, 110);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
            // 
            // btnEnviar
            // 
            btnEnviar.Cursor = Cursors.Hand;
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(170, 36);
            btnEnviar.Text = "Enviar a validación";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Margin = new Padding(6, 0, 0, 0);
            btnEnviar.BackColor = Color.FromArgb(11, 61, 110);
            btnEnviar.ForeColor = Color.White;
            btnEnviar.FlatAppearance.BorderSize = 0;
            btnEnviar.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 90, 158);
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
            flpBotones.Controls.Add(btnEnviar);
            flpBotones.Controls.Add(btnGuardar);
            flpBotones.Dock = DockStyle.Bottom;
            flpBotones.FlowDirection = FlowDirection.RightToLeft;
            flpBotones.Name = "flpBotones";
            flpBotones.Padding = new Padding(10, 12, 14, 12);
            flpBotones.Size = new Size(1120, 62);
            flpBotones.WrapContents = false;
            // 
            // FrmRegistrarResultados
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(249, 250, 251);
            ClientSize = new Size(1120, 712);
            Controls.Add(grpResultados);
            Controls.Add(grpExamen);
            Controls.Add(grpMuestras);
            Controls.Add(grpBuscar);
            Controls.Add(flpBotones);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmRegistrarResultados";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar resultados";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            flpBotones.ResumeLayout(false);
            grpBuscar.ResumeLayout(false);
            grpBuscar.PerformLayout();
            grpMuestras.ResumeLayout(false);
            grpMuestras.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMuestras).EndInit();
            grpExamen.ResumeLayout(false);
            grpExamen.PerformLayout();
            grpResultados.ResumeLayout(false);
            grpResultados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private FlowLayoutPanel flpBotones;
        private GroupBox grpBuscar;
        private Label lblBuscarEtiqueta;
        private TextBox txtBuscar;
        private GroupBox grpMuestras;
        private DataGridView dgvMuestras;
        private DataGridViewTextBoxColumn colCodigo;
        private DataGridViewTextBoxColumn colAtencion;
        private DataGridViewTextBoxColumn colPaciente;
        private DataGridViewTextBoxColumn colRecepcion;
        private DataGridViewTextBoxColumn colExamenes;
        private DataGridViewTextBoxColumn colAvance;
        private GroupBox grpExamen;
        private Label lblPacienteEtiqueta;
        private TextBox txtPaciente;
        private Label lblSexoEdadEtiqueta;
        private TextBox txtSexoEdad;
        private Label lblExamenEtiqueta;
        private ComboBox cboExamen;
        private Label lblEquipoEtiqueta;
        private ComboBox cboEquipo;
        private Label lblObservacionEtiqueta;
        private TextBox txtObservacion;
        private Label lblRepetirEtiqueta;
        private TextBox txtRepetir;
        private GroupBox grpResultados;
        private DataGridView dgvResultados;
        private DataGridViewTextBoxColumn colParametro;
        private DataGridViewTextBoxColumn colValor;
        private DataGridViewTextBoxColumn colUnidad;
        private DataGridViewTextBoxColumn colReferencia;
        private DataGridViewTextBoxColumn colFuera;
        private Button btnGuardar;
        private Button btnEnviar;
        private Button btnActualizar;
        private Button btnCerrar;
    }
}
