using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public class BoardAppointment
    {
        public int Id { get; set; }
        public TimeSpan Start { get; set; }
        public int Minutes { get; set; }
        public string Client { get; set; }
        public string Service { get; set; }
        public string Status { get; set; }
    }

    public class BoardMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Spec { get; set; }
        public bool HasSchedule { get; set; }
        public bool IsWorking { get; set; }
        public TimeSpan? Start { get; set; }
        public TimeSpan? End { get; set; }
        public List<BoardAppointment> Appointments { get; } = new List<BoardAppointment>();
    }

    public class ScheduleBoard : Control
    {
        private static readonly Color[] Palette =
        {
            Color.FromArgb(99, 102, 241), Color.FromArgb(16, 185, 129), Color.FromArgb(245, 158, 11),
            Color.FromArgb(236, 72, 153), Color.FromArgb(14, 165, 233), Color.FromArgb(139, 92, 246)
        };
        private static readonly Color Gray = Color.FromArgb(140, 144, 160);
        private static readonly Color Dark = Color.FromArgb(40, 42, 55);
        public event Action<BoardAppointment> AppointmentClicked;

        private List<BoardMaster> masters = new List<BoardMaster>();
        private DateTime date = DateTime.Today;
        private int startHour = 9, endHour = 18;
        private int scrollX, scrollY;

        private readonly List<KeyValuePair<Rectangle, BoardAppointment>> hits = new List<KeyValuePair<Rectangle, BoardAppointment>>();
        private readonly ToolTip tip = new ToolTip();
        private BoardAppointment hoverApp;

        private readonly Font fName = new Font("Segoe UI Semibold", 10.5f);
        private readonly Font fBold = new Font("Segoe UI Semibold", 9f);
        private readonly Font fSmall = new Font("Segoe UI", 9f);

        public ScheduleBoard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.White;
        }

        private float S { get { return DeviceDpi / 96f; } }
        private int TimeW { get { return (int)(64 * S); } }
        private int HeaderH { get { return (int)(60 * S); } }
        private int HourH { get { return Math.Max((int)(60 * S), (Height - HeaderH) / Math.Max(1, endHour - startHour)); } }
        private int ColW
        {
            get
            {
                if (masters.Count == 0) return 0;
                return Math.Max((int)(180 * S), (Width - TimeW) / masters.Count);
            }
        }

        private int Y(double hours)
        {
            return HeaderH + (int)((hours - startHour) * HourH) - scrollY;
        }

        public void SetData(List<BoardMaster> data, DateTime day, bool resetScroll)
        {
            foreach (BoardMaster m in data)
                m.Appointments.RemoveAll(a => a.Status == "Скасовано");

            masters = data;
            date = day.Date;

            int min = 9, max = 18;
            foreach (BoardMaster m in masters)
            {
                if (m.IsWorking && m.Start.HasValue && m.End.HasValue)
                {
                    min = Math.Min(min, (int)Math.Floor(m.Start.Value.TotalHours));
                    max = Math.Max(max, (int)Math.Ceiling(m.End.Value.TotalHours));
                }
                foreach (BoardAppointment a in m.Appointments)
                {
                    min = Math.Min(min, (int)Math.Floor(a.Start.TotalHours));
                    max = Math.Max(max, (int)Math.Ceiling(a.Start.TotalHours + a.Minutes / 60.0));
                }
            }
            startHour = min;
            endHour = Math.Min(24, max);

            if (resetScroll) scrollX = scrollY = 0;
            hoverApp = null;
            tip.Hide(this);
            Invalidate();
        }

        private void ClampScroll()
        {
            int maxX = Math.Max(0, ColW * masters.Count - (Width - TimeW));
            int maxY = Math.Max(0, (endHour - startHour) * HourH - (Height - HeaderH));
            scrollX = Math.Max(0, Math.Min(scrollX, maxX));
            scrollY = Math.Max(0, Math.Min(scrollY, maxY));
        }

        public static GraphicsPath RoundPath(RectangleF r, int d)
        {
            GraphicsPath p = new GraphicsPath();
            d = Math.Min(d, (int)Math.Min(r.Width, r.Height));
            if (d <= 0) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static Color Tint(Color c, float k)
        {
            return Color.FromArgb(255 - (int)((255 - c.R) * k), 255 - (int)((255 - c.G) * k), 255 - (int)((255 - c.B) * k));
        }

        private static Color Darken(Color c, float a)
        {
            return Color.FromArgb((int)(c.R * (1 - a)), (int)(c.G * (1 - a)), (int)(c.B * (1 - a)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            hits.Clear();

            TextFormatFlags center = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            TextFormatFlags left = TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

            if (masters.Count == 0)
            {
                TextRenderer.DrawText(g, "Майстрів поки немає", fName, ClientRectangle, Gray, center);
                return;
            }

            int tw = TimeW, hh = HeaderH, hr = HourH, cw = ColW, lh = fSmall.Height;
            ClampScroll();
            Rectangle body = new Rectangle(tw, hh, Width - tw, Height - hh);
            int nowY = -1;

            // ---------- тіло ----------
            g.SetClip(body);
            using (Pen grid = new Pen(Color.FromArgb(236, 237, 244)))
            using (Pen half = new Pen(Color.FromArgb(246, 247, 250)))
            using (SolidBrush off = new SolidBrush(Color.FromArgb(246, 247, 251)))
            {
                int top = Y(startHour), bottom = Y(endHour);

                for (int i = 0; i < masters.Count; i++)
                {
                    BoardMaster m = masters[i];
                    int x = tw + i * cw - scrollX;
                    if (x + cw < tw || x > Width) continue;

                    if (!m.IsWorking)
                        g.FillRectangle(off, x, top, cw, bottom - top);
                    else if (m.Start.HasValue && m.End.HasValue)
                    {
                        g.FillRectangle(off, x, top, cw, Y(m.Start.Value.TotalHours) - top);
                        int ye = Y(m.End.Value.TotalHours);
                        g.FillRectangle(off, x, ye, cw, bottom - ye);
                    }
                }

                for (int h = startHour; h <= endHour; h++)
                {
                    int y = Y(h);
                    g.DrawLine(grid, tw, y, Width, y);
                    if (h < endHour) g.DrawLine(half, tw, y + hr / 2, Width, y + hr / 2);
                }
                for (int i = 0; i <= masters.Count; i++)
                {
                    int x = tw + i * cw - scrollX;
                    g.DrawLine(grid, x, hh, x, Height);
                }
            }

            for (int i = 0; i < masters.Count; i++)
            {
                BoardMaster m = masters[i];
                int x = tw + i * cw - scrollX;
                if (x + cw < tw || x > Width) continue;
                Color mc = Palette[i % Palette.Length];

                if (!m.IsWorking)
                    TextRenderer.DrawText(g, m.HasSchedule ? "Вихідний" : "Графік не задано", fSmall,
                        new Rectangle(x, Y(startHour) + 10, cw, 24), Gray, center);

                foreach (BoardAppointment a in m.Appointments)
                {
                    TimeSpan end = a.Start.Add(TimeSpan.FromMinutes(a.Minutes));
                    bool active = a.Status == "Заплановано" && date.Add(end) >= DateTime.Now;

                    Rectangle r = new Rectangle(x + 5, Y(a.Start.TotalHours) + 1, cw - 10, Math.Max(26, (int)(a.Minutes / 60.0 * hr) - 2));
                    Color fill = active ? Tint(mc, 0.14f) : Color.FromArgb(241, 242, 246);
                    Color stripe = active ? mc : Color.FromArgb(185, 189, 202);
                    Color fg = active ? Darken(mc, 0.4f) : Color.FromArgb(125, 129, 145);

                    using (GraphicsPath p = RoundPath(r, 10))
                    using (SolidBrush b = new SolidBrush(fill))
                        g.FillPath(b, p);
                    using (SolidBrush b = new SolidBrush(stripe))
                        g.FillRectangle(b, r.X, r.Y + 6, 4, r.Height - 12);

                    string time = a.Start.ToString(@"hh\:mm") + "–" + end.ToString(@"hh\:mm");
                    if (r.Height < 2 * lh + 8)
                    {
                        TextRenderer.DrawText(g, a.Start.ToString(@"hh\:mm") + "  " + a.Client, fBold,
                            new Rectangle(r.X + 12, r.Y, r.Width - 16, r.Height), fg, left | TextFormatFlags.VerticalCenter);
                    }
                    else
                    {
                        string[] lines = { time, a.Client, a.Service };
                        for (int k = 0; k < lines.Length; k++)
                        {
                            Rectangle tr = new Rectangle(r.X + 12, r.Y + 5 + k * lh, r.Width - 18, lh);
                            if (tr.Bottom > r.Bottom - 2) break;
                            TextRenderer.DrawText(g, lines[k], k == 0 ? fBold : fSmall, tr, fg, left);
                        }
                    }
                    hits.Add(new KeyValuePair<Rectangle, BoardAppointment>(Rectangle.Intersect(r, body), a));
                }
            }

            if (date.Date == DateTime.Today)
            {
                double nowH = DateTime.Now.TimeOfDay.TotalHours;
                if (nowH >= startHour && nowH <= endHour)
                {
                    nowY = Y(nowH);
                    using (Pen red = new Pen(Color.FromArgb(239, 68, 68), 2f))
                        g.DrawLine(red, tw, nowY, Width, nowY);
                }
            }

            // ---------- шкала часу ----------
            g.SetClip(new Rectangle(0, hh, tw, Height - hh));
            for (int h = startHour; h < endHour; h++)
                TextRenderer.DrawText(g, h.ToString("00") + ":00", fSmall,
                    new Rectangle(0, Y(h) + 3, tw - 12, lh + 2), Gray, TextFormatFlags.Right | TextFormatFlags.NoPadding);
            if (nowY >= 0)
                using (SolidBrush red = new SolidBrush(Color.FromArgb(239, 68, 68)))
                    g.FillEllipse(red, tw - 7, nowY - 4, 8, 8);

            // ---------- шапка з майстрами ----------
            g.SetClip(new Rectangle(tw, 0, Width - tw, hh));
            for (int i = 0; i < masters.Count; i++)
            {
                int x = tw + i * cw - scrollX;
                if (x + cw < tw || x > Width) continue;
                BoardMaster m = masters[i];

                int d = (int)(hh * 0.6f);
                Rectangle av = new Rectangle(x + 14, (hh - d) / 2, d, d);
                using (SolidBrush b = new SolidBrush(Palette[i % Palette.Length]))
                    g.FillEllipse(b, av);
                TextRenderer.DrawText(g, m.Name.Substring(0, 1).ToUpper(), fName, av, Color.White, center);

                int tx = av.Right + 10, y0 = (hh - fName.Height - lh) / 2;
                int tWidth = x + cw - tx - 8;
                TextRenderer.DrawText(g, m.Name, fName, new Rectangle(tx, y0, tWidth, fName.Height), Dark, left);
                TextRenderer.DrawText(g, m.Spec, fSmall, new Rectangle(tx, y0 + fName.Height, tWidth, lh), Gray, left);
            }

            g.ResetClip();
            using (Pen border = new Pen(Color.FromArgb(226, 228, 238)))
            {
                g.DrawLine(border, 0, hh - 1, Width, hh - 1);
                g.DrawLine(border, tw, 0, tw, Height);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            foreach (var h in hits)
                if (h.Key.Contains(e.Location)) { AppointmentClicked?.Invoke(h.Value); break; }
            base.OnMouseClick(e);
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Shift) != 0) scrollX -= e.Delta;
            else scrollY -= e.Delta / 2;
            ClampScroll();
            Invalidate();
            base.OnMouseWheel(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            Focus();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            BoardAppointment found = null;
            foreach (var h in hits)
                if (h.Key.Contains(e.Location)) { found = h.Value; break; }

            if (found != hoverApp)
            {
                hoverApp = found;
                Cursor = found != null ? Cursors.Hand : Cursors.Default;
                if (found == null) tip.Hide(this);
                else
                {
                    TimeSpan end = found.Start.Add(TimeSpan.FromMinutes(found.Minutes));
                    tip.Show(found.Client + "\n" + found.Service + "\n" +
                             found.Start.ToString(@"hh\:mm") + "–" + end.ToString(@"hh\:mm") + "  ·  " + found.Status,
                             this, e.X + 16, e.Y + 16);
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoverApp = null;
            tip.Hide(this);
            base.OnMouseLeave(e);
        }
    }
}