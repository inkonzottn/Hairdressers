using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ScheduleControl : UserControl
    {
        private readonly ScheduleRepository repo = new ScheduleRepository();
        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color soft = Color.FromArgb(238, 239, 253);
        private readonly Timer timer = new Timer { Interval = 60000 };

        private ScheduleBoard board;
        private Label lblDate;
        private DateTime day = DateTime.Today;

        public ScheduleControl()
        {
            InitializeComponent();
            float scale = this.DeviceDpi / 96f;
            this.BackColor = Color.FromArgb(244, 245, 250);
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding((int)(20 * scale));

            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            Round(card, 18);

            board = new ScheduleBoard { Dock = DockStyle.Fill };
            board.AppointmentClicked += a =>
            {
                if (AppointmentStatusForm.Open(this.FindForm(), a.Id)) Reload(false);
            };

            card.Controls.Add(board);   // Fill першим

            Panel bar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };

            FlowLayoutPanel nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false,
                BackColor = Color.White
            };

            Button prev = CreateFluentButton("‹", soft, accent);
            prev.Width = 44;
            prev.Margin = new Padding(0, 6, 8, 0);
            prev.Click += (s, e) => Shift(-1);

            lblDate = new Label
            {
                AutoSize = false,
                Size = new Size(300, 44),
                Margin = new Padding(0, 6, 8, 0),
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Color.FromArgb(40, 42, 55),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button next = CreateFluentButton("›", soft, accent);
            next.Width = 44;
            next.Margin = new Padding(0, 6, 16, 0);
            next.Click += (s, e) => Shift(1);

            Button today = CreateFluentButton("Сьогодні", accent, Color.White);
            today.Width = 110;
            today.Margin = new Padding(0, 6, 0, 0);
            today.Click += (s, e) => { day = DateTime.Today; Reload(true); };

            nav.Controls.AddRange(new Control[] { prev, lblDate, next, today });
            bar.Controls.Add(nav);

            bar.Controls.Add(new Label
            {
                Text = "Розклад",
                Dock = DockStyle.Left,
                Width = 200,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Color.FromArgb(30, 32, 40),
                TextAlign = ContentAlignment.MiddleLeft
            });
            card.Controls.Add(bar);

            this.Controls.Add(card);

            timer.Tick += (s, e) => board.Invalidate();   // рухає лінію поточного часу
            timer.Start();
            this.VisibleChanged += (s, e) => { if (Visible) Reload(false); };

            Reload(true);
        }

        private void Shift(int days)
        {
            day = day.AddDays(days);
            Reload(true);
        }

        // можна викликати ззовні, наприклад після створення запису
        public void Reload(bool resetScroll)
        {
            string t = day.ToString("dddd, d MMMM yyyy", new CultureInfo("uk-UA"));
            lblDate.Text = char.ToUpper(t[0]) + t.Substring(1);
            try
            {
                board.SetData(repo.GetBoard(day), day, resetScroll);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження розкладу: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static Color Shade(Color c, float a)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - a)), (int)(c.G * (1 - a)), (int)(c.B * (1 - a)));
        }

        private Button CreateFluentButton(string text, Color bgColor, Color fgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Height = 44,
                BackColor = Color.White,
                ForeColor = fgColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 12f),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.White;
            btn.FlatAppearance.MouseDownBackColor = Color.White;

            Color fill = bgColor;
            btn.MouseEnter += (s, e) => { fill = Shade(bgColor, 0.05f); btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { fill = bgColor; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { fill = Shade(bgColor, 0.10f); btn.Invalidate(); };
            btn.MouseUp += (s, e) => { fill = Shade(bgColor, 0.05f); btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(Color.White);
                using (GraphicsPath p = ScheduleBoard.RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(fill))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, btn.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        private void Round(Control c, int radius)
        {
            Action apply = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                using (GraphicsPath p = ScheduleBoard.RoundPath(new RectangleF(0, 0, c.Width, c.Height), radius * 2))
                    c.Region = new Region(p);
            };
            apply();
            c.SizeChanged += (s, e) => apply();
        }
    }
}