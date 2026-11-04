using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public static class UiStyle
    {
        // ---------- Палітра ----------
        public static readonly Color Accent = Color.FromArgb(99, 102, 241);
        public static readonly Color AccentSoft = Color.FromArgb(238, 239, 253);
        public static readonly Color AccentFocus = Color.FromArgb(232, 233, 252);
        public static readonly Color PageBg = Color.FromArgb(244, 245, 250);
        public static readonly Color FieldBg = Color.FromArgb(243, 244, 249);
        public static readonly Color TextMain = Color.FromArgb(40, 42, 55);
        public static readonly Color TextTitle = Color.FromArgb(30, 32, 40);
        public static readonly Color TextMuted = Color.FromArgb(110, 114, 130);
        public static readonly Color DangerBg = Color.FromArgb(254, 238, 238);
        public static readonly Color DangerFg = Color.FromArgb(220, 60, 60);
        public static readonly Color SuccessBg = Color.FromArgb(232, 246, 238);
        public static readonly Color SuccessFg = Color.FromArgb(34, 139, 84);

        public const int ControlHeight = 36;
        public const int RowHeight = 44;


        // ---------- Тема MaterialSkin (викликати в конструкторі кожної MaterialForm) ----------
        public static void ApplyTheme(MaterialForm form)
        {
            MaterialSkinManager m = MaterialSkinManager.Instance;
            m.AddFormToManage(form);
            m.Theme = MaterialSkinManager.Themes.LIGHT;
            m.ColorScheme = new ColorScheme(
                MaterialSkin.Primary.Indigo500, MaterialSkin.Primary.Indigo500,
                MaterialSkin.Primary.Indigo100, MaterialSkin.Accent.Indigo200,
                TextShade.WHITE);
        }

        // Корінь форми, який починається під шапкою MaterialForm
        public static Panel RootUnderHeader(MaterialForm form)
        {
            float scale = form.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);
            Panel root = new Panel { BackColor = PageBg, Padding = new Padding((int)(16 * scale)) };
            Action layout = () => root.SetBounds(0, headerH, form.ClientSize.Width, form.ClientSize.Height - headerH);
            layout();
            form.Controls.Add(root);
            form.SizeChanged += (s, e) => layout();
            return root;
        }

        // ---------- Геометрія ----------
        public static GraphicsPath RoundPath(RectangleF r, int d)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Round(Control c, int radius)
        {
            Action apply = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, c.Width, c.Height), radius * 2))
                    c.Region = new Region(p);
            };
            apply();
            c.SizeChanged += (s, e) => apply();
        }

        public static Color Shade(Color c, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - amount)), (int)(c.G * (1 - amount)), (int)(c.B * (1 - amount)));
        }

        // ---------- Картки та розкладка ----------
        public static Panel Card(Padding? padding = null)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = padding ?? new Padding(20, 16, 20, 16)
            };
            Round(card, 18);
            return card;
        }

        // Дві картки в UserControl: ліва фіксованої ширини, права на решту
        public static void SplitCards(Control host, Control left, Control right, int leftWidth = 360)
        {
            host.BackColor = PageBg;
            host.Dock = DockStyle.Fill;
            left.Dock = DockStyle.None;
            right.Dock = DockStyle.None;
            host.Controls.Add(left);
            host.Controls.Add(right);

            Action layout = () =>
            {
                float scale = host.DeviceDpi / 96f;
                int margin = (int)(20 * scale), gap = (int)(20 * scale), lw = (int)(leftWidth * scale);
                int h = Math.Max(100, host.Height - margin * 2);
                left.SetBounds(margin, margin, lw, h);
                int rx = margin + lw + gap;
                right.SetBounds(rx, margin, Math.Max(100, host.Width - rx - margin), h);
            };
            layout();
            host.SizeChanged += (s, e) => layout();
        }

        // Вертикальний стек усередині картки
        public static TableLayoutPanel Stack(Panel card)
        {
            TableLayoutPanel stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                BackColor = Color.White,
                AutoScroll = false
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.Controls.Add(stack);
            return stack;
        }

        // ---------- Тексти ----------
        public static Label Title(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = TextTitle,
                Margin = new Padding(0, 0, 0, 10)
            };
        }

        public static Label Caption(string text, Padding? margin = null)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = TextMuted,
                Margin = margin ?? new Padding(2, 0, 0, 6)
            };
        }



        // ---------- Поля ----------
        // Заокруглена обгортка для TextBox / MaskedTextBox / ComboBox / Label
        public static Panel WrapInput(Control input)
        {
            Panel wrap = new Panel { Dock = DockStyle.Top, Height = ControlHeight, BackColor = FieldBg };
            Round(wrap, 10);

            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = FieldBg;
            input.ForeColor = TextMain;
            input.Dock = DockStyle.None;
            if (input is TextBoxBase tb) tb.BorderStyle = BorderStyle.None;
            if (input is ComboBox cb) { cb.DropDownStyle = ComboBoxStyle.DropDownList; cb.FlatStyle = FlatStyle.Flat; }

            wrap.Resize += (s, e) =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            input.Enter += (s, e) => { wrap.BackColor = AccentFocus; input.BackColor = AccentFocus; };
            input.Leave += (s, e) => { wrap.BackColor = FieldBg; input.BackColor = FieldBg; };

            wrap.Controls.Add(input);
            return wrap;
        }

        // Підпис + поле на всю ширину. Повертає той самий контрол.
        public static T Field<T>(TableLayoutPanel stack, string label, T input, int bottom = 10) where T : Control
        {
            stack.Controls.Add(Caption(label));
            Panel wrap = WrapInput(input);
            wrap.Margin = new Padding(0, 0, 0, bottom);
            stack.Controls.Add(wrap);
            return input;
        }

        // Два поля в один рядок
        public static void Pair(TableLayoutPanel stack, string label1, Control c1, string label2, Control c2, int bottom = 10)
        {
            TableLayoutPanel t = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 2,
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                Margin = new Padding(0)
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.Controls.Add(Caption(label1), 0, 0);
            t.Controls.Add(Caption(label2, new Padding(8, 0, 0, 6)), 1, 0);

            Panel w1 = WrapInput(c1); w1.Margin = new Padding(0, 0, 6, bottom);
            Panel w2 = WrapInput(c2); w2.Margin = new Padding(6, 0, 0, bottom);
            t.Controls.Add(w1, 0, 1);
            t.Controls.Add(w2, 1, 1);
            stack.Controls.Add(t);
        }

        // Рядок пошуку: поле + кнопка
        public static void SearchRow(TableLayoutPanel stack, TextBox input, Button button, int bottom = 14)
        {
            TableLayoutPanel row = NewRow(2);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            Panel wrap = WrapInput(input);
            wrap.Margin = new Padding(0, 0, 10, 0);
            button.Width = 100;
            button.Margin = new Padding(0);
            row.Controls.Add(wrap, 0, 0);
            row.Controls.Add(button, 1, 0);
            row.Margin = new Padding(0, 0, 0, bottom);
            stack.Controls.Add(row);
        }

        // ---------- Рядки ----------
        public static TableLayoutPanel NewRow(int cols)
        {
            TableLayoutPanel row = new TableLayoutPanel
            {
                ColumnCount = cols,
                RowCount = 1,
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = ControlHeight,
                BackColor = Color.White,
                Margin = new Padding(0)
            };
            row.RowStyles.Add(new RowStyle(SizeType.Absolute, ControlHeight));
            return row;
        }

        // Дві кнопки в один рядок
        public static void ButtonRow(TableLayoutPanel stack, Button left, Button right, int bottom = 10)
        {
            TableLayoutPanel row = NewRow(2);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            left.Dock = DockStyle.Fill; left.Margin = new Padding(0, 0, 5, 0);
            right.Dock = DockStyle.Fill; right.Margin = new Padding(5, 0, 0, 0);
            row.Controls.Add(left, 0, 0);
            row.Controls.Add(right, 1, 0);
            row.Margin = new Padding(0, 0, 0, bottom);
            stack.Controls.Add(row);
        }

        // Кнопка на всю ширину
        public static void FullButton(TableLayoutPanel stack, Button b, int bottom = 10)
        {
            b.Dock = DockStyle.Top;
            b.Margin = new Padding(0, 0, 0, bottom);
            stack.Controls.Add(b);
        }

        // ---------- Кнопки ----------
        public static Button Primary(string text) { return MakeButton(text, Accent, Color.White); }
        public static Button Soft(string text) { return MakeButton(text, AccentSoft, Accent); }
        public static Button Danger(string text) { return MakeButton(text, DangerBg, DangerFg); }
        public static Button Success(string text) { return MakeButton(text, SuccessBg, SuccessFg); }

        // surface: колір фону, на якому лежить кнопка (щоб кути зливалися)
        public static Button MakeButton(string text, Color bg, Color fg, Color? surface = null)
        {
            Color back = surface ?? Color.White;
            Button btn = new Button
            {
                Text = text,
                Height = ControlHeight,
                BackColor = back,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10f),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = back;
            btn.FlatAppearance.MouseDownBackColor = back;

            Color fill = bg;
            btn.MouseEnter += (s, e) => { fill = Shade(bg, 0.05f); btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { fill = bg; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { fill = Shade(bg, 0.10f); btn.Invalidate(); };
            btn.MouseUp += (s, e) => { fill = Shade(bg, 0.05f); btn.Invalidate(); };
            btn.EnabledChanged += (s, e) => btn.Invalidate();

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(back);
                Color c = btn.Enabled ? fill : Color.FromArgb(240, 241, 245);
                Color t = btn.Enabled ? btn.ForeColor : Color.FromArgb(170, 174, 188);
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(c))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, t,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        // ---------- Таблиця ----------
        //public static DataGridView Grid()
        //{
        //    DataGridView dgv = new DataGridView
        //    {
        //        Dock = DockStyle.Fill,
        //        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        //        AllowUserToAddRows = false,
        //        AllowUserToResizeRows = false,
        //        ReadOnly = true,
        //        RowHeadersVisible = false,
        //        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        //        BackgroundColor = Color.White,
        //        BorderStyle = BorderStyle.None,
        //        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
        //        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
        //        GridColor = Color.FromArgb(238, 239, 245),
        //        EnableHeadersVisualStyles = false,
        //        ColumnHeadersHeight = RowHeight,
        //        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
        //        RowTemplate = { Height = RowHeight }
        //    };
        //    Color head = Color.FromArgb(120, 124, 140);
        //    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
        //    dgv.ColumnHeadersDefaultCellStyle.ForeColor = head;
        //    dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
        //    dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = head;
        //    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
        //    dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        //    dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
        //    dgv.DefaultCellStyle.ForeColor = TextMain;
        //    dgv.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        //    dgv.DefaultCellStyle.SelectionBackColor = AccentSoft;
        //    dgv.DefaultCellStyle.SelectionForeColor = Accent;
        //    return dgv;
        //}

        // Картка з таблицею і заголовком (Fill додається першим, Top після нього)
        public static Panel GridCard(string title, DataGridView grid)
        {
            Panel card = Card(new Padding(20));
            card.Controls.Add(grid);
            card.Controls.Add(new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = TextTitle,
                TextAlign = ContentAlignment.MiddleLeft
            });
            return card;
        }







        //public static Button MakeButton(string text, Color bg, Color fg, Color? surface = null)
        //{
        //    Button btn = new Button
        //    {
        //        Text = text,
        //        Height = ControlHeight,
        //        Font = new Font("Segoe UI Semibold", 10f)
        //    };
        //    SkinButton(btn, bg, fg, surface);
        //    return btn;
        //}

        // Стилізує існуючу кнопку (шрифт і розмір задаються дизайнером)
        public static void SkinButton(Button btn, Color bg, Color fg, Color? surface = null)
        {
            Color back = surface ?? Color.White;
            btn.BackColor = back;
            btn.ForeColor = fg;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = back;
            btn.FlatAppearance.MouseDownBackColor = back;

            Color fill = bg;
            btn.MouseEnter += (s, e) => { fill = Shade(bg, 0.05f); btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { fill = bg; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { fill = Shade(bg, 0.10f); btn.Invalidate(); };
            btn.MouseUp += (s, e) => { fill = Shade(bg, 0.05f); btn.Invalidate(); };
            btn.EnabledChanged += (s, e) => btn.Invalidate();

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(back);
                Color c = btn.Enabled ? fill : Color.FromArgb(240, 241, 245);
                Color t = btn.Enabled ? btn.ForeColor : Color.FromArgb(170, 174, 188);
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(c))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, t,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        public static void SkinCard(Panel card)
        {
            card.BackColor = Color.White;
            Round(card, 18);
        }

        public static void SkinCaption(Label l)
        {
            l.Font = new Font("Segoe UI", 9.5f);
            l.ForeColor = TextMuted;
        }

        // Обгортка і поле всередині неї створені в дизайнері
        public static void SkinWrap(Panel wrap, Control input)
        {
            wrap.BackColor = FieldBg;
            Round(wrap, 10);

            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = FieldBg;
            input.ForeColor = TextMain;
            if (input is TextBoxBase tb) tb.BorderStyle = BorderStyle.None;

            Action place = () =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            wrap.Resize += (s, e) => place();
            input.Enter += (s, e) => { wrap.BackColor = AccentFocus; input.BackColor = AccentFocus; };
            input.Leave += (s, e) => { wrap.BackColor = FieldBg; input.BackColor = FieldBg; };
            place();
        }


        // Кнопка навігації: активна (btn.Tag == true) фіолетова, решта прозорі
        public static void SkinNav(Button btn, Color surface)
        {
            btn.Tag = false;
            btn.BackColor = surface;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = surface;
            btn.FlatAppearance.MouseDownBackColor = surface;

            bool hover = false;
            btn.MouseEnter += (s, e) => { hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { hover = false; btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                bool active = btn.Tag is bool && (bool)btn.Tag;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(surface);
                Color fill = active ? Accent : (hover ? Color.FromArgb(230, 231, 247) : surface);
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(fill))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                    active ? Color.White : Color.FromArgb(90, 94, 112),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
        }

        public static DataGridView Grid()
        {
            DataGridView dgv = new DataGridView { Dock = DockStyle.Fill };
            SkinGrid(dgv);
            return dgv;
        }

        // Стилізує існуючу таблицю (Dock і Name задає дизайнер)
        public static void SkinGrid(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.GridColor = Color.FromArgb(238, 239, 245);
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = RowHeight;
            dgv.RowTemplate.Height = RowHeight;

            Color head = Color.FromArgb(120, 124, 140);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = head;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = head;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgv.DefaultCellStyle.ForeColor = TextMain;
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = AccentSoft;
            dgv.DefaultCellStyle.SelectionForeColor = Accent;
        }
    }
}