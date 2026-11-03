using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Hairdressers
{
    public class MasterMainForm : MaterialForm
    {
        private int masterId;
        private string masterName;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color pageBg = Color.FromArgb(244, 245, 250);

        private Panel pageSchedule, pageStats;
        private Button navSchedule, navStats;
        private MiniCalendar calendar;
        private bool loading = false;
        private readonly ScheduleRepository schedules = new ScheduleRepository();   // <- сюди
        


        private Label lblWorkStatus, lblWorkHours, lblSelectedDate, lblStats;
        private DataGridView dgvAppointments;
        private Chart chart;
        private float scale;

        public MasterMainForm(int masterId, string masterName)
        {
            this.masterId = masterId;
            this.masterName = masterName;

            MaterialSkinManager m = MaterialSkinManager.Instance;
            m.Theme = MaterialSkinManager.Themes.LIGHT;
            m.ColorScheme = new ColorScheme(
                Primary.Indigo500, Primary.Indigo500,
                Primary.Indigo100, Accent.Indigo200,
                TextShade.WHITE);

            InitializeCustomComponents();
            m.AddFormToManage(this);
            LoadMasterDataForSelectedDate();
            
        }

        // ==================== ДИЗАЙН ====================

        private void InitializeCustomComponents()
        {
            this.Text = "Кабінет майстра: " + masterName;
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            Panel root = new Panel { BackColor = pageBg, Padding = new Padding((int)(20 * scale)) };

            Panel host = new Panel { Dock = DockStyle.Fill, BackColor = pageBg };
            root.Controls.Add(host);

            pageSchedule = new Panel { Dock = DockStyle.Fill, BackColor = pageBg };
            pageStats = new Panel { Dock = DockStyle.Fill, BackColor = pageBg, Visible = false };
            host.Controls.AddRange(new Control[] { pageSchedule, pageStats });

            BuildSchedule();
            BuildStats();

            // Навігація
            Panel navBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = pageBg };

            FlowLayoutPanel flow = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = pageBg, WrapContents = false };
            navSchedule = CreateNavButton("Розклад", pageSchedule);
            navStats = CreateNavButton("Статистика", pageStats);
            flow.Controls.AddRange(new Control[] { navSchedule, navStats });
            navBar.Controls.Add(flow);

            Panel logoutHost = new Panel { Dock = DockStyle.Right, Width = 140, BackColor = pageBg };
            Button btnLogout = CreateFluentButton("Вийти", Color.FromArgb(254, 238, 238), Color.FromArgb(220, 60, 60), pageBg);
            btnLogout.Dock = DockStyle.Top;
            btnLogout.Click += BtnLogout_Click;
            logoutHost.Controls.Add(btnLogout);
            navBar.Controls.Add(logoutHost);

            root.Controls.Add(navBar);

            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);

            ShowPage(pageSchedule);
        }

        private void BuildSchedule()
        {
            // Праворуч: записи (Fill додаємо першим)
            Panel gridCard = NewCard();
            dgvAppointments = CreateStyledDataGridView();

            dgvAppointments.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = Convert.ToInt32(dgvAppointments.Rows[e.RowIndex].Cells["id"].Value);
                if (AppointmentStatusForm.Open(this, id)) LoadMasterDataForSelectedDate();
            };

            gridCard.Controls.Add(dgvAppointments);
            lblSelectedDate = CardTitle("Записи");
            gridCard.Controls.Add(lblSelectedDate);
            pageSchedule.Controls.Add(gridCard);

            pageSchedule.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 16, BackColor = pageBg });

            // Ліворуч: календар + інформація про день
            Panel left = new Panel { Dock = DockStyle.Left, Width = (int)(340 * scale), BackColor = pageBg };

            Panel infoCard = NewCard();
            lblWorkHours = new Label { Dock = DockStyle.Top, Height = 36, Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(40, 42, 55), TextAlign = ContentAlignment.MiddleLeft };
            lblWorkStatus = new Label { Dock = DockStyle.Top, Height = 36, Font = new Font("Segoe UI Semibold", 11f), TextAlign = ContentAlignment.MiddleLeft };
            infoCard.Controls.Add(lblWorkHours);
            infoCard.Controls.Add(lblWorkStatus);
            infoCard.Controls.Add(CardTitle("Інформація про день"));
            left.Controls.Add(infoCard);

            left.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 16, BackColor = pageBg });


            calendar = new MiniCalendar
            {
                Accent = accent,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = (int)(300 * scale),
                Margin = new Padding(0, 0, 0, 12)
            };

            calendar.DateSelected += (s, e) => LoadMasterDataForSelectedDate();

            Panel calCard = NewCard();
            calCard.Dock = DockStyle.Top;
            calCard.Height = (int)(340 * scale);
            calCard.Controls.Add(calendar);
            left.Controls.Add(calCard);


            pageSchedule.Controls.Add(left);
        }

        private void BuildStats()
        {
            Panel card = NewCard();

            chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Size = new Size(400, 300),
                MinimumSize = new Size(50, 50)
            };
            ChartArea area = new ChartArea { BackColor = Color.White };
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LineColor = Color.FromArgb(220, 222, 232);
            area.AxisY.LineColor = Color.FromArgb(220, 222, 232);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(238, 239, 245);
            area.AxisY.Interval = 1;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9f);
            chart.ChartAreas.Add(area);

            Series s = new Series("Записи") { ChartType = SeriesChartType.Column, Color = accent };
            s["PointWidth"] = "0.6";
            chart.Series.Add(s);

            card.Controls.Add(chart);

            lblStats = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(110, 114, 130),
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(lblStats);
            card.Controls.Add(CardTitle("Статистика за місяць"));
            pageStats.Controls.Add(card);
        }

        private void ShowPage(Panel page)
        {
            pageSchedule.Visible = page == pageSchedule;
            pageStats.Visible = page == pageStats;

            navSchedule.Tag = page == pageSchedule;
            navStats.Tag = page == pageStats;
            navSchedule.Invalidate(); navStats.Invalidate();
        }

        // ---------- допоміжні елементи дизайну ----------

        private Panel NewCard()
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            Round(card, 18);
            return card;
        }

        private Label CardTitle(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Color.FromArgb(30, 32, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private DataGridView CreateStyledDataGridView()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                GridColor = Color.FromArgb(238, 239, 245),
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 44,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 44 }
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 140);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(120, 124, 140);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(40, 42, 55);
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 239, 253);
            dgv.DefaultCellStyle.SelectionForeColor = accent;
            return dgv;
        }

        private static Color Shade(Color c, float a)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - a)), (int)(c.G * (1 - a)), (int)(c.B * (1 - a)));
        }

        private static GraphicsPath RoundPath(RectangleF r, int d)
        {
            GraphicsPath p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private Button CreateFluentButton(string text, Color bgColor, Color fgColor, Color surface)
        {
            Button btn = new Button
            {
                Text = text,
                Height = 44,
                BackColor = surface,
                ForeColor = fgColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10f),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = surface;
            btn.FlatAppearance.MouseDownBackColor = surface;

            Color fill = bgColor;
            btn.MouseEnter += (s, e) => { fill = Shade(bgColor, 0.05f); btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { fill = bgColor; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { fill = Shade(bgColor, 0.10f); btn.Invalidate(); };
            btn.MouseUp += (s, e) => { fill = Shade(bgColor, 0.05f); btn.Invalidate(); };

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(surface);
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(fill))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, btn.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        private Button CreateNavButton(string text, Panel page)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(160, 44),
                BackColor = pageBg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10f),
                Cursor = Cursors.Hand,
                TabStop = false,
                Margin = new Padding(0, 0, 10, 0),
                Tag = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = pageBg;
            btn.FlatAppearance.MouseDownBackColor = pageBg;

            bool hover = false;
            btn.MouseEnter += (s, e) => { hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { hover = false; btn.Invalidate(); };
            btn.Click += (s, e) => ShowPage(page);

            btn.Paint += (s, e) =>
            {
                bool active = (bool)btn.Tag;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(pageBg);
                Color fill = active ? accent : (hover ? Color.FromArgb(230, 231, 247) : pageBg);
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(fill))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                    active ? Color.White : Color.FromArgb(90, 94, 112),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        private void Round(Control c, int radius)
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

        // ==================== БІЗНЕС-ЛОГІКА ====================

        private void LoadMasterDataForSelectedDate()
        {
            DateTime date = calendar.SelectionStart.Date;
            lblSelectedDate.Text = "Записи на " + date.ToString("dd.MM.yyyy");

            DaySchedule day = schedules.GetDay(masterId, date);
            if (day == null)
            {
                lblWorkStatus.Text = "Графік не задано";
                lblWorkStatus.ForeColor = Color.FromArgb(140, 144, 160);
                lblWorkHours.Text = "Години: —";
            }
            else if (day.IsWorking)
            {
                lblWorkStatus.Text = "Робочий день";
                lblWorkStatus.ForeColor = Color.FromArgb(22, 163, 74);
                lblWorkHours.Text = "Години: " + day.Start.GetValueOrDefault().ToString(@"hh\:mm")
                                  + " – " + day.End.GetValueOrDefault().ToString(@"hh\:mm");
            }
            else
            {
                lblWorkStatus.Text = "Вихідний";
                lblWorkStatus.ForeColor = Color.FromArgb(220, 60, 60);
                lblWorkHours.Text = "Години: —";
            }

            dgvAppointments.DataSource = schedules.GetAppointments(masterId, date);
            if (dgvAppointments.Columns["id"] != null)
                dgvAppointments.Columns["id"].Visible = false;
            if (dgvAppointments.Columns["Час"] != null)
                dgvAppointments.Columns["Час"].DefaultCellStyle.Format = "HH:mm";

            int[] counts = schedules.GetMonthCounts(masterId, date.Year, date.Month);
            Series s = chart.Series[0];
            s.Points.Clear();
            for (int i = 0; i < counts.Length; i++)
                s.Points.AddXY(i + 1, counts[i]);

            int total = 0;
            foreach (int c in counts) total += c;
            lblStats.Text = date.ToString("MMMM yyyy") + "  ·  записів: " + total;
        }

        // Записи по днях місяця обраної дати
        private void LoadStats(SqlConnection conn, DateTime date)
        {
            int days = DateTime.DaysInMonth(date.Year, date.Month);
            int[] counts = new int[days];
            decimal revenue = 0;

            string query = @"SELECT DAY(a.date) AS d, s.price
                             FROM Appointments a
                             INNER JOIN Services s ON a.serviceId = s.id
                             WHERE a.masterId = @mId AND YEAR(a.date) = @y AND MONTH(a.date) = @m";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@mId", masterId);
                cmd.Parameters.AddWithValue("@y", date.Year);
                cmd.Parameters.AddWithValue("@m", date.Month);

                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        counts[Convert.ToInt32(r["d"]) - 1]++;
                        revenue += Convert.ToDecimal(r["price"]);
                    }
                }
            }

            Series s = chart.Series[0];
            s.Points.Clear();
            int total = 0;
            for (int i = 0; i < days; i++)
            {
                s.Points.AddXY(i + 1, counts[i]);
                total += counts[i];
            }

            lblStats.Text = date.ToString("MMMM yyyy") + "  ·  записів: " + total + "  ·  дохід: " + revenue.ToString("0.##") + " грн";
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ви дійсно хочете вийти з облікового запису?", "Підтвердження виходу", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

    }
}