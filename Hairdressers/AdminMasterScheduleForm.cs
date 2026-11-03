using Hairdressers;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;


namespace HairdressersApp
{
    public class AdminMasterScheduleForm : MaterialForm
    {
        private int masterId;
        private string masterName;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        // UI
        private Panel pnlLeft, pnlRight;
        private MiniCalendar calendar;
        private MaskedTextBox txtStart, txtEnd;
        private CheckBox chkIsWorking;
        private DateTimePicker dtpStartTime, dtpEndTime;
        private Button btnSaveDay, btnGenerateMonth;
        private DataGridView dgvAppointments;
        private Label lblSelectedDate, lblEmpty;
        private bool loading = false;

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);

        [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string appName, string idList);
        public AdminMasterScheduleForm(int masterId, string masterName)
        {
            this.masterId = masterId;
            this.masterName = masterName;

            InitializeCustomComponents();
            MaterialSkinManager.Instance.AddFormToManage(this);
            LoadDataForSelectedDate();
        }


    // ==================== ДИЗАЙН ====================

    private void InitializeCustomComponents()
        {
            this.Text = "Розклад майстра";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(900, 720);   // Size, а не ClientSize: враховує шапку
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            float scale = this.DeviceDpi / 96f;

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.FromArgb(244, 245, 250),
                Padding = new Padding((int)(20 * scale))
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, (int)(300 * scale)));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, (int)(20 * scale)));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            int headerH = (int)(64 * scale);   // висота шапки MaterialForm
            root.Dock = DockStyle.None;
            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) =>
                root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);

            // ---------- Ліва картка ----------
            pnlLeft = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20, 16, 20, 16), Margin = new Padding(0) };
            Round(pnlLeft, 18);

            TableLayoutPanel stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                BackColor = Color.White,
                AutoScroll = false
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnlLeft.Controls.Add(stack);

            stack.Controls.Add(new Label
            {
                Text = masterName,
                Font = new Font("Segoe UI Semibold", 15f),
                AutoSize = true,
                ForeColor = Color.FromArgb(30, 32, 40),
                Margin = new Padding(0, 0, 0, 2)
            });
            stack.Controls.Add(MakeLabel("Графік роботи", new Padding(2, 0, 0, 10)));

            // Календар (по центру картки)
            calendar = new MiniCalendar
            {
                Accent = accent,
                BackColor = Color.White,
                Dock = DockStyle.Top,
                Height = 300,
                Margin = new Padding(0, 0, 0, 12)
            };
            calendar.DateSelected += (s, e) => LoadDataForSelectedDate();
            stack.Controls.Add(calendar);

            // Робочий день
            chkIsWorking = new CheckBox
            {
                Text = "Робочий день",
                AutoSize = true,
                Checked = true,
                Font = new Font("Segoe UI Semibold", 10.5f),
                ForeColor = Color.FromArgb(40, 42, 55),
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(2, 0, 0, 10)
            };
            chkIsWorking.CheckedChanged += (s, e) =>
            {
                ToggleTimeInputs(chkIsWorking.Checked);
                MarkDirty();
            };
            stack.Controls.Add(chkIsWorking);

            // Початок | Кінець
            txtStart = NewTimeBox();
            txtEnd = NewTimeBox();
            AddPair(stack, "Початок", txtStart, "Кінець", txtEnd);

            // Кнопки
            btnSaveDay = CreateFluentButton("Зберегти день", accent, Color.White);
            btnSaveDay.Click += BtnSaveDay_Click;
            btnSaveDay.Dock = DockStyle.Top;
            btnSaveDay.Margin = new Padding(0, 4, 0, 10);
            btnSaveDay.Enabled = false;
            stack.Controls.Add(btnSaveDay);

            btnGenerateMonth = CreateFluentButton("Згенерувати графік на місяць", Color.FromArgb(232, 246, 238), Color.FromArgb(34, 139, 84));
            btnGenerateMonth.Click += BtnGenerateMonth_Click;
            btnGenerateMonth.Dock = DockStyle.Top;
            btnGenerateMonth.Margin = new Padding(0);
            stack.Controls.Add(btnGenerateMonth);

            root.Controls.Add(pnlLeft, 0, 0);

            // ---------- Права картка ----------
            pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20), Margin = new Padding(0) };
            Round(pnlRight, 18);

            dgvAppointments = new DataGridView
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

            dgvAppointments.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = Convert.ToInt32(dgvAppointments.Rows[e.RowIndex].Cells["id"].Value);
                if (AppointmentStatusForm.Open(this, id)) LoadDataForSelectedDate();
            };

            dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 140);
            dgvAppointments.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgvAppointments.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(120, 124, 140);
            dgvAppointments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgvAppointments.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvAppointments.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgvAppointments.DefaultCellStyle.ForeColor = Color.FromArgb(40, 42, 55);
            dgvAppointments.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvAppointments.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 239, 253);
            dgvAppointments.DefaultCellStyle.SelectionForeColor = accent;

            // Порядок додавання важливий: спочатку Fill, потім Top-елементи
            pnlRight.Controls.Add(dgvAppointments);

            lblEmpty = new Label
            {
                Text = "Записів на цей день немає",
                Dock = DockStyle.Top,
                Height = 44,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(140, 144, 160),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Visible = false
            };
            pnlRight.Controls.Add(lblEmpty);

            lblSelectedDate = new Label
            {
                Text = "Записи",
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Color.FromArgb(30, 32, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlRight.Controls.Add(lblSelectedDate);

            root.Controls.Add(pnlRight, 2, 0);
        }

        private MaskedTextBox NewTimeBox()
        {
            MaskedTextBox t = new MaskedTextBox { Mask = "00:00", TextAlign = HorizontalAlignment.Center };
            t.TextChanged += (s, e) => MarkDirty();
            return t;
        }

        private void SetTime(MaskedTextBox tb, TimeSpan t)
        {
            tb.Text = t.ToString(@"hh\:mm");
        }

        private bool TryGetTime(MaskedTextBox tb, out TimeSpan t)
        {
            return TimeSpan.TryParse(tb.Text, out t) && t.TotalHours < 24;
        }

        private void MarkDirty()
        {
            if (!loading && btnSaveDay != null) btnSaveDay.Enabled = true;
        }

        private Label MakeLabel(string text, Padding margin)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(110, 114, 130),
                Margin = margin
            };
        }

        // Два поля в один рядок
        private void AddPair(TableLayoutPanel stack, string label1, Control c1, string label2, Control c2)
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

            t.Controls.Add(MakeLabel(label1, new Padding(2, 0, 0, 6)), 0, 0);
            t.Controls.Add(MakeLabel(label2, new Padding(8, 0, 0, 6)), 1, 0);

            Panel w1 = WrapInput(c1);
            w1.Margin = new Padding(0, 0, 6, 10);
            Panel w2 = WrapInput(c2);
            w2.Margin = new Padding(6, 0, 0, 10);
            t.Controls.Add(w1, 0, 1);
            t.Controls.Add(w2, 1, 1);

            stack.Controls.Add(t);
        }

        // Заокруглена обгортка для поля (висота 44, як на інших вкладках)
        private Panel WrapInput(Control input)
        {
            Panel wrap = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg };
            Round(wrap, 10);

            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = fieldBg;
            input.ForeColor = Color.FromArgb(40, 42, 55);
            input.Dock = DockStyle.None;
            if (input is TextBoxBase tb) tb.BorderStyle = BorderStyle.None;

            wrap.Resize += (s, e) =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            input.Enter += (s, e) => { wrap.BackColor = Color.FromArgb(232, 233, 252); input.BackColor = wrap.BackColor; };
            input.Leave += (s, e) => { wrap.BackColor = fieldBg; input.BackColor = fieldBg; };

            wrap.Controls.Add(input);
            return wrap;
        }


        private static Color Shade(Color c, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - amount)), (int)(c.G * (1 - amount)), (int)(c.B * (1 - amount)));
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
                Font = new Font("Segoe UI Semibold", 10f),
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
            btn.EnabledChanged += (s, e) => btn.Invalidate();

            btn.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                // неактивна кнопка: світло-сірий фон і сірий текст
                Color back = btn.Enabled ? fill : Color.FromArgb(240, 241, 245);
                Color textColor = btn.Enabled ? btn.ForeColor : Color.FromArgb(170, 174, 188);

                int d = 20;
                RectangleF r = new RectangleF(0, 0, btn.Width - 1, btn.Height - 1);
                using (GraphicsPath p = new GraphicsPath())
                using (SolidBrush b = new SolidBrush(back))
                {
                    p.AddArc(r.X, r.Y, d, d, 180, 90);
                    p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    p.CloseFigure();
                    g.FillPath(b, p);
                }
                TextRenderer.DrawText(g, btn.Text, btn.Font, btn.ClientRectangle, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        private void Round(Control c, int radius)
        {
            Action apply = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                int d = radius * 2;
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddArc(0, 0, d, d, 180, 90);
                    p.AddArc(c.Width - d, 0, d, d, 270, 90);
                    p.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                    p.AddArc(0, c.Height - d, d, d, 90, 90);
                    p.CloseFigure();
                    c.Region = new Region(p);
                }
            };
            apply();
            c.SizeChanged += (s, e) => apply();
        }

        // ==================== БІЗНЕС-ЛОГІКА ====================

        private void ToggleTimeInputs(bool enable)
        {
            txtStart.Enabled = enable;
            txtEnd.Enabled = enable;
        }

        private void LoadDataForSelectedDate()
        {
            DateTime selectedDate = calendar.SelectionStart.Date;
            lblSelectedDate.Text = $"Записи на {selectedDate:dd.MM.yyyy}";

            loading = true;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Графік майстра на день
                    string scheduleQuery = "SELECT startTime, endTime, isWorking FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate";
                    using (SqlCommand cmd = new SqlCommand(scheduleQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@mId", masterId);
                        cmd.Parameters.AddWithValue("@wDate", selectedDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool isWorking = Convert.ToBoolean(reader["isWorking"]);
                                chkIsWorking.Checked = isWorking;
                                ToggleTimeInputs(isWorking);

                                if (reader["startTime"] != DBNull.Value)
                                    SetTime(txtStart, (TimeSpan)reader["startTime"]);
                                if (reader["endTime"] != DBNull.Value)
                                    SetTime(txtEnd, (TimeSpan)reader["endTime"]);
                            }
                            else
                            {
                                //chkIsWorking.Checked = false;
                                //ToggleTimeInputs(false);
                                //dtpStartTime.Value = selectedDate.AddHours(9);
                                //dtpEndTime.Value = selectedDate.AddHours(18);
                                SetTime(txtStart, new TimeSpan(9, 0, 0));
                                SetTime(txtEnd, new TimeSpan(18, 0, 0));

                            }
                        }
                    }

                    // 2. Записи клієнтів на цей день
                    string appQuery = @"SELECT a.id AS [id], a.date AS [Час], c.firstName + ' ' + c.lastName AS [Клієнт], s.title AS [Послуга]
                                       FROM Appointments a
                                       INNER JOIN Clients c ON a.clientId = c.id
                                       INNER JOIN Services s ON a.serviceId = s.id
                                       WHERE a.masterId = @mId AND CAST(a.date AS DATE) = @wDate
                                       ORDER BY a.date";

                    using (SqlCommand cmdApp = new SqlCommand(appQuery, conn))
                    {
                        cmdApp.Parameters.AddWithValue("@mId", masterId);
                        cmdApp.Parameters.AddWithValue("@wDate", selectedDate);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmdApp))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvAppointments.DataSource = dt;

                            if (dgvAppointments.Columns["Час"] != null)
                            {
                                dgvAppointments.Columns["Час"].FillWeight = 20;
                                dgvAppointments.Columns["Клієнт"].FillWeight = 35;
                                dgvAppointments.Columns["Послуга"].FillWeight = 45;
                                dgvAppointments.Columns["Час"].DefaultCellStyle.Format = "HH:mm";
                            }

                            if (dgvAppointments.Columns["id"] != null)
                                dgvAppointments.Columns["id"].Visible = false;

                            lblEmpty.Visible = dt.Rows.Count == 0;
                        }
                    }
                }
            }
            finally
            {
                loading = false;
                btnSaveDay.Enabled = false; // змін ще немає
            }
        }

        private void BtnSaveDay_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = calendar.SelectionStart.Date;

            TimeSpan startT = TimeSpan.Zero, endT = TimeSpan.Zero;
            if (chkIsWorking.Checked)
            {
                if (!TryGetTime(txtStart, out startT) || !TryGetTime(txtEnd, out endT) || endT <= startT)
                {
                    MessageBox.Show("Вкажіть коректний час (початок має бути раніше за кінець).", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    IF EXISTS (SELECT 1 FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate)
                        UPDATE MasterSchedules SET startTime = @start, endTime = @end, isWorking = @isWorking 
                        WHERE masterId = @mId AND workDate = @wDate
                    ELSE
                        INSERT INTO MasterSchedules (masterId, workDate, startTime, endTime, isWorking)
                        VALUES (@mId, @wDate, @start, @end, @isWorking)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mId", masterId);
                    cmd.Parameters.AddWithValue("@wDate", selectedDate);
                    cmd.Parameters.AddWithValue("@start", chkIsWorking.Checked ? startT : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@end", chkIsWorking.Checked ? endT : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@isWorking", chkIsWorking.Checked);

                    cmd.ExecuteNonQuery();
                    btnSaveDay.Enabled = false;
                    MessageBox.Show("Графік на день успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnGenerateMonth_Click(object sender, EventArgs e)
        {
            DateTime firstDayOfSelectedMonth = new DateTime(calendar.SelectionStart.Year, calendar.SelectionStart.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(firstDayOfSelectedMonth.Year, firstDayOfSelectedMonth.Month);

            DialogResult confirm = MessageBox.Show($"Згенерувати стандартний графік (Пн-Пт 9:00-18:00) на {firstDayOfSelectedMonth:MMMM yyyy}?",
                "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        for (int day = 1; day <= daysInMonth; day++)
                        {
                            DateTime currentDate = new DateTime(firstDayOfSelectedMonth.Year, firstDayOfSelectedMonth.Month, day);
                            bool isWeekend = (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday);

                            string query = @"
                                IF EXISTS (SELECT 1 FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate)
                                    UPDATE MasterSchedules SET startTime = @start, endTime = @end, isWorking = @isWorking 
                                    WHERE masterId = @mId AND workDate = @wDate
                                ELSE
                                    INSERT INTO MasterSchedules (masterId, workDate, startTime, endTime, isWorking)
                                    VALUES (@mId, @wDate, @start, @end, @isWorking)";

                            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@mId", masterId);
                                cmd.Parameters.AddWithValue("@wDate", currentDate);
                                cmd.Parameters.AddWithValue("@start", isWeekend ? (object)DBNull.Value : new TimeSpan(9, 0, 0));
                                cmd.Parameters.AddWithValue("@end", isWeekend ? (object)DBNull.Value : new TimeSpan(18, 0, 0));
                                cmd.Parameters.AddWithValue("@isWorking", !isWeekend);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        MessageBox.Show("Графік на місяць успішно згенеровано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataForSelectedDate();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Помилка при генерації: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}