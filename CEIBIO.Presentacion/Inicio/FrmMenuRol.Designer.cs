namespace CEIBIO.Presentacion.Inicio
{
    partial class FrmMenuRol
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
            lblSubtitulo = new Label();
            pnlFranja = new Panel();
            pnlContenido = new Panel();
            lblIndicacion = new Label();
            flpOpciones = new FlowLayoutPanel();
            pnlLineaPie = new Panel();
            pnlPie = new Panel();
            btnVolver = new Button();
            pnlEncabezado.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlPie.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(11, 61, 110);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(760, 86);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 16F);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(28, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "Rol";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.ForeColor = Color.FromArgb(196, 216, 236);
            lblSubtitulo.Location = new Point(31, 52);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Laboratorio Clínico CEIBIO S.A.C.";
            // 
            // pnlFranja
            // 
            pnlFranja.BackColor = Color.FromArgb(0, 150, 136);
            pnlFranja.Dock = DockStyle.Top;
            pnlFranja.Location = new Point(0, 86);
            pnlFranja.Name = "pnlFranja";
            pnlFranja.Size = new Size(760, 4);
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(243, 246, 249);
            pnlContenido.Controls.Add(flpOpciones);
            pnlContenido.Controls.Add(lblIndicacion);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 90);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(22, 16, 22, 14);
            pnlContenido.Size = new Size(760, 273);
            // 
            // lblIndicacion
            // 
            lblIndicacion.Dock = DockStyle.Top;
            lblIndicacion.Font = new Font("Segoe UI Semibold", 11F);
            lblIndicacion.ForeColor = Color.FromArgb(17, 37, 58);
            lblIndicacion.Location = new Point(22, 16);
            lblIndicacion.Name = "lblIndicacion";
            lblIndicacion.Padding = new Padding(6, 0, 0, 0);
            lblIndicacion.Size = new Size(716, 32);
            lblIndicacion.Text = "Elija la opción con la que va a trabajar";
            // 
            // flpOpciones
            // 
            flpOpciones.BackColor = Color.Transparent;
            flpOpciones.Dock = DockStyle.Fill;
            flpOpciones.Location = new Point(22, 48);
            flpOpciones.Name = "flpOpciones";
            flpOpciones.Size = new Size(716, 211);
            // 
            // pnlLineaPie
            // 
            pnlLineaPie.BackColor = Color.FromArgb(214, 220, 226);
            pnlLineaPie.Dock = DockStyle.Bottom;
            pnlLineaPie.Name = "pnlLineaPie";
            pnlLineaPie.Size = new Size(760, 1);
            // 
            // pnlPie
            // 
            pnlPie.BackColor = Color.White;
            pnlPie.Controls.Add(btnVolver);
            pnlPie.Dock = DockStyle.Bottom;
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(760, 56);
            // 
            // btnVolver
            // 
            btnVolver.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnVolver.BackColor = Color.FromArgb(229, 231, 235);
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.ForeColor = Color.FromArgb(17, 37, 58);
            btnVolver.Location = new Point(562, 10);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(170, 36);
            btnVolver.TabIndex = 50;
            btnVolver.Text = "Volver a elegir rol";
            btnVolver.UseVisualStyleBackColor = false;
            // 
            // FrmMenuRol
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 249);
            ClientSize = new Size(760, 420);
            Controls.Add(pnlContenido);
            Controls.Add(pnlLineaPie);
            Controls.Add(pnlPie);
            Controls.Add(pnlFranja);
            Controls.Add(pnlEncabezado);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMenuRol";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CEIBIO";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            pnlContenido.ResumeLayout(false);
            pnlPie.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Panel pnlFranja;
        private Panel pnlContenido;
        private Label lblIndicacion;
        private FlowLayoutPanel flpOpciones;
        private Panel pnlLineaPie;
        private Panel pnlPie;
        private Button btnVolver;
    }
}
