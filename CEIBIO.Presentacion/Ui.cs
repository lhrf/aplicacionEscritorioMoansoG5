using System.Drawing.Printing;
using System.Globalization;
using System.Text;
using CEIBIO.Negocio;

namespace CEIBIO.Presentacion
{
    internal static class Ui
    {
        public static bool Mostrar(Respuesta r)
        {
            MessageBox.Show(r.Mensaje, r.Exito ? "CEIBIO" : "Atención", MessageBoxButtons.OK,
                r.Exito ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            return r.Exito;
        }

        public static bool Correcto(Respuesta r)
        {
            if (!r.Exito) MessageBox.Show(r.Mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return r.Exito;
        }

        public static void Aviso(string mensaje) =>
            MessageBox.Show(mensaje, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Info(string mensaje) =>
            MessageBox.Show(mensaje, "CEIBIO", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Error(Exception ex) =>
            MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirmar(string mensaje) =>
            MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static void Intentar(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex)
            {
                Error(ex);
            }
        }

        private static readonly Dictionary<Button, (Color Fondo, Color Texto, Color Borde)> colores = new();

        public static void Preparar(Control raiz)
        {
            foreach (Control c in raiz.Controls)
            {
                if (c is Button b && b.FlatStyle == FlatStyle.Flat && !colores.ContainsKey(b))
                {
                    colores[b] = (b.BackColor, b.ForeColor, b.FlatAppearance.BorderColor);
                    b.EnabledChanged += (s, e) => PintarBoton(b);
                    b.Disposed += (s, e) => colores.Remove(b);
                    PintarBoton(b);
                }
                if (c.HasChildren) Preparar(c);
            }
        }

        private static void PintarBoton(Button b)
        {
            if (!colores.TryGetValue(b, out var original)) return;
            if (b.Enabled)
            {
                b.BackColor = original.Fondo;
                b.ForeColor = original.Texto;
                b.FlatAppearance.BorderColor = original.Borde;
            }
            else
            {
                b.BackColor = Color.FromArgb(236, 238, 241);
                b.ForeColor = Color.FromArgb(120, 128, 138);
                b.FlatAppearance.BorderColor = Color.FromArgb(214, 218, 223);
            }
        }

        public static bool Coincide(string? busqueda, params string?[] campos)
        {
            var terminos = Normalizar(busqueda).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (terminos.Length == 0) return true;
            string texto = Normalizar(string.Join(" ", campos));
            return terminos.All(t => texto.Contains(t));
        }

        private static string Normalizar(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return string.Empty;
            var sb = new StringBuilder();
            foreach (char c in texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD))
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            return sb.ToString();
        }

        public static void AlEscribir(TextBox caja, Action accion) => caja.TextChanged += (s, e) => Intentar(accion);

        public static string Soles(decimal valor) => "S/ " + valor.ToString("0.00");

        public static string Fecha(DateTime? valor) => valor.HasValue ? valor.Value.ToString("dd/MM/yyyy") : "";

        public static string FechaHora(DateTime? valor) => valor.HasValue ? valor.Value.ToString("dd/MM/yyyy HH:mm") : "";

        private static readonly HashSet<DataGridView> cargando = new();

        public static void Llenar<T>(DataGridView grilla, IEnumerable<T> lista, Func<T, object?[]> fila)
        {
            grilla.AllowUserToAddRows = false;
            grilla.AllowUserToDeleteRows = false;
            grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grilla.MultiSelect = false;
            cargando.Add(grilla);
            try
            {
                grilla.Rows.Clear();
                foreach (var item in lista)
                {
                    int i = grilla.Rows.Add(fila(item));
                    grilla.Rows[i].Tag = item;
                }
            }
            finally
            {
                cargando.Remove(grilla);
            }
        }

        public static void AlSeleccionar(DataGridView grilla, Action accion)
        {
            grilla.SelectionChanged += (s, e) =>
            {
                if (cargando.Contains(grilla)) return;
                Intentar(accion);
            };
        }

        public static void AlDobleClic(DataGridView grilla, Action accion)
        {
            grilla.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0 || grilla.Rows[e.RowIndex].Tag == null) return;
                Intentar(accion);
            };
        }

        public static void AlPresionarEnter(Control control, Action accion)
        {
            control.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.Handled = true;
                e.SuppressKeyPress = true;
                Intentar(accion);
            };
        }

        public static void SoloDigitos(TextBox caja, int largo)
        {
            caja.MaxLength = largo;
            caja.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
        }

        public static void Mayusculas(params TextBox[] cajas)
        {
            foreach (var c in cajas) c.CharacterCasing = CharacterCasing.Upper;
        }

        public static void SoloLectura(params TextBoxBase[] cajas)
        {
            foreach (var c in cajas)
            {
                c.ReadOnly = true;
                c.TabStop = false;
            }
        }

        public static void Lista(params ComboBox[] combos)
        {
            foreach (var c in combos) c.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        public static bool RangoValido(DateTimePicker inicio, DateTimePicker fin)
        {
            if (fin.Value.Date >= inicio.Value.Date) return true;
            Aviso("La fecha final no puede ser anterior a la fecha inicial.");
            return false;
        }

        public static bool Seleccionar<T>(DataGridView grilla, Func<T, bool> condicion) where T : class
        {
            foreach (DataGridViewRow fila in grilla.Rows)
            {
                if (fila.Tag is T item && condicion(item))
                {
                    grilla.ClearSelection();
                    fila.Selected = true;
                    grilla.CurrentCell = fila.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible) ?? fila.Cells[0];
                    return true;
                }
            }
            return false;
        }

        public static void Columnas(DataGridView grilla, params string[] titulos)
        {
            if (grilla.Columns.Count > 0) return;
            foreach (var t in titulos)
                grilla.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = t, ReadOnly = true, AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        }

        public static T? Seleccionado<T>(DataGridView grilla) where T : class => grilla.CurrentRow?.Tag as T;

        private static readonly HashSet<ComboBox> combosCargando = new();

        public static void Combo<T>(ComboBox combo, IEnumerable<T> lista, string mostrar, string valor, int indice = -1)
        {
            combosCargando.Add(combo);
            try
            {
                combo.DataSource = null;
                combo.Items.Clear();
                combo.DisplayMember = mostrar;
                combo.ValueMember = valor;
                var datos = lista.ToList();
                combo.DataSource = datos;
                combo.SelectedIndex = indice >= 0 && indice < datos.Count ? indice : -1;
            }
            finally
            {
                combosCargando.Remove(combo);
            }
        }

        public static void Opciones(ComboBox combo, IEnumerable<string> lista, int indice = -1)
        {
            combosCargando.Add(combo);
            try
            {
                combo.DataSource = null;
                combo.Items.Clear();
                combo.Items.AddRange(lista.Cast<object>().ToArray());
                combo.SelectedIndex = indice >= 0 && indice < combo.Items.Count ? indice : -1;
            }
            finally
            {
                combosCargando.Remove(combo);
            }
        }

        public static void AlCambiar(ComboBox combo, Action accion)
        {
            combo.SelectedIndexChanged += (s, e) =>
            {
                if (combosCargando.Contains(combo)) return;
                Intentar(accion);
            };
        }

        public static T? ItemCombo<T>(ComboBox combo) where T : class => combo.SelectedItem as T;

        public static void Limpiar(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                switch (c)
                {
                    case TextBox t: t.Clear(); break;
                    case ComboBox cb: cb.SelectedIndex = -1; break;
                    case CheckBox ch: ch.Checked = false; break;
                    case NumericUpDown n: n.Value = Math.Max(n.Minimum, Math.Min(n.Maximum, 0)); break;
                    case DateTimePicker d: d.Value = DateTime.Today < d.MinDate ? d.MinDate : DateTime.Today > d.MaxDate ? d.MaxDate : DateTime.Today; break;
                    case CheckedListBox l:
                        for (int i = 0; i < l.Items.Count; i++) l.SetItemChecked(i, false);
                        break;
                }
                if (c.HasChildren && c is not DataGridView) Limpiar(c);
            }
        }

        public static decimal? Decimal(NumericUpDown control) => string.IsNullOrWhiteSpace(control.Text) ? null : control.Value;

        public static void Decimal(NumericUpDown control, decimal? valor)
        {
            if (valor.HasValue)
                control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, valor.Value));
            else
                control.Text = "";
        }

        private static Button BotonDialogo(string texto, DialogResult resultado, Point ubicacion, int ancho, bool principal)
        {
            var b = new Button
            {
                Text = texto,
                DialogResult = resultado,
                Location = ubicacion,
                Size = new Size(ancho, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = principal ? Color.FromArgb(11, 61, 110) : Color.White,
                ForeColor = principal ? Color.White : Color.FromArgb(11, 61, 110),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(11, 61, 110);
            b.FlatAppearance.BorderSize = principal ? 0 : 1;
            return b;
        }

        public static string? Pedir(string titulo, string etiqueta, int maximo = 200)
        {
            using var f = new Form
            {
                Text = titulo,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(420, 170),
                Font = new Font("Segoe UI", 10F)
            };
            var lbl = new Label { Text = etiqueta, AutoSize = false, Location = new Point(15, 10), Size = new Size(390, 42) };
            var txt = new TextBox { Location = new Point(15, 54), Size = new Size(390, 56), Multiline = true, MaxLength = maximo };
            var ok = BotonDialogo("Aceptar", DialogResult.OK, new Point(205, 122), 95, true);
            var cancel = BotonDialogo("Cancelar", DialogResult.Cancel, new Point(310, 122), 95, false);
            f.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            f.AcceptButton = ok;
            f.CancelButton = cancel;
            return f.ShowDialog(Form.ActiveForm) == DialogResult.OK ? txt.Text.Trim() : null;
        }

        public static T? Elegir<T>(string titulo, IEnumerable<T> lista, Func<T, string> texto) where T : class
        {
            var items = lista.ToList();
            if (items.Count == 0) return null;
            if (items.Count == 1) return items[0];
            using var f = new Form
            {
                Text = titulo,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ClientSize = new Size(520, 360),
                Font = new Font("Segoe UI", 10F)
            };
            var lst = new ListBox { Location = new Point(15, 15), Size = new Size(490, 280) };
            foreach (var item in items) lst.Items.Add(texto(item));
            lst.SelectedIndex = 0;
            var ok = BotonDialogo("Seleccionar", DialogResult.OK, new Point(300, 310), 100, true);
            var cancel = BotonDialogo("Cancelar", DialogResult.Cancel, new Point(405, 310), 100, false);
            lst.DoubleClick += (s, e) => { f.DialogResult = DialogResult.OK; };
            f.Controls.AddRange(new Control[] { lst, ok, cancel });
            f.AcceptButton = ok;
            f.CancelButton = cancel;
            return f.ShowDialog(Form.ActiveForm) == DialogResult.OK && lst.SelectedIndex >= 0 ? items[lst.SelectedIndex] : null;
        }

        public static void Imprimir(string titulo, string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                Aviso("No hay información para imprimir.");
                return;
            }
            var lineas = texto.Replace("\r\n", "\n").Split('\n');
            int indice = 0;
            using var documento = new PrintDocument { DocumentName = titulo };
            using var fuente = new Font("Consolas", 10F);
            documento.PrintPage += (s, e) =>
            {
                float y = e.MarginBounds.Top;
                float alto = fuente.GetHeight(e.Graphics!);
                while (indice < lineas.Length && y + alto <= e.MarginBounds.Bottom)
                {
                    e.Graphics!.DrawString(lineas[indice], fuente, Brushes.Black, e.MarginBounds.Left, y);
                    y += alto;
                    indice++;
                }
                e.HasMorePages = indice < lineas.Length;
            };
            using var vista = new PrintPreviewDialog { Document = documento, Width = 900, Height = 700, Text = titulo };
            vista.ShowDialog();
        }
    }
}
