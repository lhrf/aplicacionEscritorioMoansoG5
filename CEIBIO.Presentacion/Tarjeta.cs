namespace CEIBIO.Presentacion
{
    internal static class Tarjeta
    {
        private static readonly Color Normal = Color.White;
        private static readonly Color Encima = Color.FromArgb(236, 242, 248);

        public static Panel Crear(string titulo, string texto, Color acento, Size tamano)
        {
            var panel = new Panel
            {
                BackColor = Normal,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand,
                Margin = new Padding(8),
                Size = tamano
            };
            var barra = new Panel { BackColor = acento, Dock = DockStyle.Left, Width = 6 };
            var lblTitulo = new Label
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI Semibold", 11.5F),
                ForeColor = Color.FromArgb(17, 37, 58),
                Height = 40,
                Padding = new Padding(12, 12, 8, 0),
                Text = titulo
            };
            var lblTexto = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(90, 100, 112),
                Padding = new Padding(13, 2, 10, 8),
                Text = texto
            };
            panel.Controls.Add(lblTexto);
            panel.Controls.Add(lblTitulo);
            panel.Controls.Add(barra);
            return panel;
        }

        public static void Activar(Panel tarjeta, Action accion)
        {
            void Entrar(object? s, EventArgs e) => Pintar(tarjeta, true);
            void Salir(object? s, EventArgs e)
            {
                if (!tarjeta.ClientRectangle.Contains(tarjeta.PointToClient(Cursor.Position))) Pintar(tarjeta, false);
            }
            void Clic(object? s, EventArgs e) => Ui.Intentar(accion);

            tarjeta.MouseEnter += Entrar;
            tarjeta.MouseLeave += Salir;
            tarjeta.Click += Clic;
            foreach (Control c in tarjeta.Controls)
            {
                c.Cursor = Cursors.Hand;
                c.MouseEnter += Entrar;
                c.MouseLeave += Salir;
                c.Click += Clic;
            }
        }

        private static void Pintar(Panel tarjeta, bool encima)
        {
            var color = encima ? Encima : Normal;
            tarjeta.BackColor = color;
            foreach (Control c in tarjeta.Controls)
                if (c is Label) c.BackColor = color;
        }
    }
}
