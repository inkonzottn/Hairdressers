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
        // Палітра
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


        // Тема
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


        // Геометрія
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


        // Дві картки в UserControl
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


        // Рядки
        public static void SkinPrimary(Button b) { SkinButton(b, Accent, Color.White); }
        public static void SkinSoft(Button b) { SkinButton(b, AccentSoft, Accent); }
        public static void SkinDanger(Button b) { SkinButton(b, DangerBg, DangerFg); }
        public static void SkinSuccess(Button b) { SkinButton(b, SuccessBg, SuccessFg); }
        public static void SkinNeutral(Button b) { SkinButton(b, FieldBg, Color.FromArgb(60, 64, 80)); }


        // Стилізує існуючу кнопку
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


        // Стилізує готову пару, панель-обгортка + поле всередині
        public static void SkinWrap(Panel wrap, Control input)
        {
            wrap.BackColor = FieldBg;
            wrap.Height = ControlHeight;
            Round(wrap, 10);

            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = FieldBg;
            input.ForeColor = TextMain;
            input.Dock = DockStyle.None;
            if (input is TextBoxBase tb) tb.BorderStyle = BorderStyle.None;

            Action center = () =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            wrap.Resize += (s, e) => center();
            center();

            input.Enter += (s, e) => { wrap.BackColor = AccentFocus; input.BackColor = AccentFocus; };
            input.Leave += (s, e) => { wrap.BackColor = FieldBg; input.BackColor = FieldBg; };
        }


        // Кнопка навігації, активна фіолетова, решта прозорі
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


        // Стилізує існуючу таблицю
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

        public static void SkinWrap(Panel wrap, Control input, int height)
        {
            SkinWrap(wrap, input);
            wrap.Height = height;
        }

        // Перемикач із двох кнопок на сірій підкладці
        public static void SkinToggle(Panel host, Button a, Button b)
        {
            host.BackColor = FieldBg;
            Round(host, 14);
            SkinNav(a, FieldBg);
            SkinNav(b, FieldBg);
        }

        // Заголовок картки
        public static void SkinTitle(Label l)
        {
            l.Font = new Font("Segoe UI Semibold", 15f);
            l.ForeColor = TextTitle;
        }

        // Значення в блоці «підпис → значення»
        public static void SkinValue(Label l)
        {
            l.Font = new Font("Segoe UI Semibold", 11f);
            l.ForeColor = TextMain;
        }
    }
}