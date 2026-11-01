using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static MetroFramework.Drawing.MetroPaint;

namespace Hairdressers
{
    public class MiniCalendar : Control
    {
        public event EventHandler DateSelected;
        public Color Accent { get; set; } = Color.FromArgb(99, 102, 241);

        private DateTime selected = DateTime.Today;
        private DateTime view = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        private DateTime? hover;

        private static readonly string[] Months = { "Січень", "Лютий", "Березень", "Квітень", "Травень", "Червень",
                                                "Липень", "Серпень", "Вересень", "Жовтень", "Листопад", "Грудень" };
        private static readonly string[] Days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Нд" };

        public MiniCalendar()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        public DateTime SelectionStart
        {
            get { return selected; }
            set { selected = value.Date; view = new DateTime(selected.Year, selected.Month, 1); Invalidate(); }
        }

        private int HeaderH { get { return (int)(Height * 0.16f); } }
        private int WeekH { get { return (int)(Height * 0.10f); } }
        private Rectangle PrevRect { get { return new Rectangle(0, 0, HeaderH, HeaderH); } }
        private Rectangle NextRect { get { return new Rectangle(Width - HeaderH, 0, HeaderH, HeaderH); } }

        private DateTime CellDate(int i)
        {
            int offset = ((int)view.DayOfWeek + 6) % 7;
            return view.AddDays(-offset + i);
        }

        private Rectangle CellRect(int i)
        {
            float cw = Width / 7f;
            float ch = (Height - HeaderH - WeekH) / 6f;
            return new Rectangle((int)((i % 7) * cw), HeaderH + WeekH + (int)((i / 7) * ch), (int)cw, (int)ch);
        }

        private int HitCell(Point p)
        {
            for (int i = 0; i < 42; i++)
                if (CellRect(i).Contains(p)) return i;
            return -1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float cw = Width / 7f;
            float ch = (Height - HeaderH - WeekH) / 6f;
            float px = Math.Max(11f, ch * 0.36f);
            TextFormatFlags center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;

            using (Font fTitle = new Font("Segoe UI Semibold", px * 1.15f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font fDay = new Font("Segoe UI", px, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font fWeek = new Font("Segoe UI", px * 0.8f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (Font fBold = new Font("Segoe UI Semibold", px, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                // Заголовок
                string title = Months[view.Month - 1] + " " + view.Year;
                TextRenderer.DrawText(g, title, fTitle, new Rectangle(0, 0, Width, HeaderH), Color.FromArgb(30, 32, 40), center);

                // Стрілки
                using (Pen pen = new Pen(Color.FromArgb(120, 124, 140), 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    float k = HeaderH / 44f;
                    float cy = HeaderH / 2f;
                    float lx = PrevRect.X + HeaderH / 2f;
                    g.DrawLines(pen, new PointF[] { new PointF(lx + 3 * k, cy - 6 * k), new PointF(lx - 3 * k, cy), new PointF(lx + 3 * k, cy + 6 * k) });
                    float rx = NextRect.X + HeaderH / 2f;
                    g.DrawLines(pen, new PointF[] { new PointF(rx - 3 * k, cy - 6 * k), new PointF(rx + 3 * k, cy), new PointF(rx - 3 * k, cy + 6 * k) });
                }

                // Дні тижня
                for (int c = 0; c < 7; c++)
                {
                    Rectangle wr = new Rectangle((int)(c * cw), HeaderH, (int)cw, WeekH);
                    TextRenderer.DrawText(g, Days[c], fWeek, wr, Color.FromArgb(150, 154, 170), center);
                }

                // Дні
                int d = (int)Math.Min(cw, ch) - 6;
                for (int i = 0; i < 42; i++)
                {
                    DateTime date = CellDate(i);
                    Rectangle r = CellRect(i);
                    Rectangle circle = new Rectangle(r.X + (r.Width - d) / 2, r.Y + (r.Height - d) / 2, d, d);
                    bool other = date.Month != view.Month;
                    Color fg = other ? Color.FromArgb(190, 194, 206) : Color.FromArgb(40, 42, 55);
                    Font f = fDay;

                    if (date == selected)
                    {
                        using (SolidBrush b = new SolidBrush(Accent)) g.FillEllipse(b, circle);
                        fg = Color.White; f = fBold;
                    }
                    else
                    {
                        if (hover.HasValue && hover.Value == date)
                            using (SolidBrush b = new SolidBrush(Color.FromArgb(238, 239, 253))) g.FillEllipse(b, circle);
                        if (date == DateTime.Today)
                        {
                            using (Pen p = new Pen(Accent, 1.5f)) g.DrawEllipse(p, circle);
                            if (!other) { fg = Accent; f = fBold; }
                        }
                    }
                    TextRenderer.DrawText(g, date.Day.ToString(), f, r, fg, center);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int i = HitCell(e.Location);
            DateTime? h = i >= 0 ? (DateTime?)CellDate(i) : null;
            if (h != hover) { hover = h; Invalidate(); }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hover = null; Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (PrevRect.Contains(e.Location)) { view = view.AddMonths(-1); Invalidate(); }
            else if (NextRect.Contains(e.Location)) { view = view.AddMonths(1); Invalidate(); }
            else
            {
                int i = HitCell(e.Location);
                if (i >= 0)
                {
                    selected = CellDate(i).Date;
                    view = new DateTime(selected.Year, selected.Month, 1);
                    Invalidate();
                    DateSelected?.Invoke(this, EventArgs.Empty);
                }
            }
            base.OnMouseClick(e);
        }
    }
}
