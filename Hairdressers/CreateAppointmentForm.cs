using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Drawing.Drawing2D;

namespace Hairdressers
{
    public class CreateAppointmentForm : MaterialForm
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";
        private int clientId;

        // UI Елементи
        private ComboBox cmbServices;
        private Label lblServiceInfo;
        private DateTimePicker dtpDate;
        private FlowLayoutPanel pnlMasters; // Панель для радіобатонів майстрів
        private ListBox lstAvailableSlots;
        private Button btnBook;

        private int selectedServiceId = -1;
        private int selectedMasterId = -1;
        private int serviceDuration = 0;
        private bool isAdminMode;

        public CreateAppointmentForm(int clientId, bool isAdmin = false)
        {
            this.clientId = clientId;
            this.isAdminMode = isAdmin;
            InitializeCustomComponents();
            MaterialSkinManager.Instance.AddFormToManage(this);
            LoadServices();
        }

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);

        private void InitializeCustomComponents()
        {
            this.Text = "Новий запис";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(460, 660);   // за потреби підправте висоту
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            float scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            Panel root = new Panel { BackColor = Color.FromArgb(244, 245, 250), Padding = new Padding((int)(16 * scale)) };
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18, 14, 18, 14) };
            Round(card, 18);
            root.Controls.Add(card);

            TableLayoutPanel stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Color.White };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.Controls.Add(stack);

            // Послуга
            cmbServices = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat };
            cmbServices.SelectedIndexChanged += CmbServices_SelectedIndexChanged;
            stack.Controls.Add(MakeLabel("Послуга", new Padding(2, 0, 0, 6)));
            Panel w1 = WrapInput(cmbServices);
            w1.Margin = new Padding(0, 0, 0, 4);
            stack.Controls.Add(w1);

            lblServiceInfo = new Label
            {
                Text = "Ціна: 0 грн | Тривалість: 0 хв",
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 9.5f),
                ForeColor = accent,
                Margin = new Padding(2, 0, 0, 10)
            };
            stack.Controls.Add(lblServiceInfo);

            // Дата
            dtpDate = new DateTimePicker { Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };
            dtpDate.ValueChanged += (s, e) => UpdateMastersAndSlots();
            stack.Controls.Add(MakeLabel("Дата", new Padding(2, 0, 0, 6)));
            Panel w2 = WrapInput(dtpDate);
            w2.Margin = new Padding(0, 0, 0, 10);
            stack.Controls.Add(w2);

            // Майстри
            stack.Controls.Add(MakeLabel("Доступні майстри", new Padding(2, 0, 0, 6)));
            pnlMasters = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = fieldBg, AutoScroll = true, WrapContents = false, FlowDirection = FlowDirection.TopDown };
            Panel mWrap = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = fieldBg, Padding = new Padding(10, 6, 10, 6), Margin = new Padding(0, 0, 0, 10) };
            Round(mWrap, 10);
            mWrap.Controls.Add(pnlMasters);
            stack.Controls.Add(mWrap);

            // Час
            stack.Controls.Add(MakeLabel("Вільні години (крок 10 хв, буфер 15 хв)", new Padding(2, 0, 0, 6)));
            lstAvailableSlots = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = fieldBg,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 32,
                Font = new Font("Segoe UI", 10.5f)
            };
            lstAvailableSlots.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                bool sel = (e.State & DrawItemState.Selected) != 0;
                e.Graphics.FillRectangle(new SolidBrush(sel ? accent : fieldBg), e.Bounds);
                TextRenderer.DrawText(e.Graphics, lstAvailableSlots.Items[e.Index].ToString(), lstAvailableSlots.Font,
                    new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height),
                    sel ? Color.White : Color.FromArgb(40, 42, 55), TextFormatFlags.VerticalCenter);
            };
            Panel lWrap = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = fieldBg, Padding = new Padding(8, 6, 8, 6), Margin = new Padding(0, 0, 0, 12) };
            Round(lWrap, 10);
            lWrap.Controls.Add(lstAvailableSlots);
            stack.Controls.Add(lWrap);

            // Кнопка
            btnBook = CreateFluentButton("Підтвердити запис", accent, Color.White);
            btnBook.Dock = DockStyle.Top;
            btnBook.Margin = new Padding(0);
            btnBook.Click += BtnBook_Click;
            stack.Controls.Add(btnBook);

            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
        }

        private Label MakeLabel(string text, Padding margin)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(110, 114, 130), Margin = margin };
        }

        private Panel WrapInput(Control input)
        {
            Panel wrap = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg };
            Round(wrap, 10);
            input.Font = new Font("Segoe UI", 11f);
            input.Dock = DockStyle.None;
            if (input is ComboBox) input.BackColor = fieldBg;
            wrap.Resize += (s, e) =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            wrap.Controls.Add(input);
            return wrap;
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

            btn.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);
                int d = 20;
                RectangleF r = new RectangleF(0, 0, btn.Width - 1, btn.Height - 1);
                using (GraphicsPath p = new GraphicsPath())
                using (SolidBrush b = new SolidBrush(fill))
                {
                    p.AddArc(r.X, r.Y, d, d, 180, 90);
                    p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    p.CloseFigure();
                    g.FillPath(b, p);
                }
                TextRenderer.DrawText(g, btn.Text, btn.Font, btn.ClientRectangle, btn.ForeColor,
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

        private void LoadServices()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, title, price, durationMinutes FROM Services";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        cmbServices.DataSource = dt;
                        cmbServices.DisplayMember = "title";
                        cmbServices.ValueMember = "id";
                    }
                }
            }
        }

        private void CmbServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbServices.SelectedItem is DataRowView row)
            {
                selectedServiceId = Convert.ToInt32(row["id"]);
                decimal price = Convert.ToDecimal(row["price"]);
                serviceDuration = Convert.ToInt32(row["durationMinutes"]);

                lblServiceInfo.Text = $"Ціна: {price:0.##} грн | Тривалість: {serviceDuration} хв";
                UpdateMastersAndSlots();
            }
        }

        private void UpdateMastersAndSlots()
        {
            pnlMasters.Controls.Clear();
            lstAvailableSlots.Items.Clear();
            selectedMasterId = -1;

            if (selectedServiceId == -1) return;

            DateTime selectedDate = dtpDate.Value.Date;

            // Знаходимо майстрів, які роблять цю послугу І працюють у цей день
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT DISTINCT m.id, m.firstName, m.lastName
                    FROM Masters m
                    INNER JOIN MasterServices ms ON m.id = ms.masterId
                    INNER JOIN MasterSchedules sch ON m.id = sch.masterId
                    WHERE ms.serviceId = @serviceId 
                      AND sch.workDate = @workDate 
                      AND sch.isWorking = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@serviceId", selectedServiceId);
                    cmd.Parameters.AddWithValue("@workDate", selectedDate);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        bool hasMasters = false;
                        while (reader.Read())
                        {
                            hasMasters = true;
                            int mId = Convert.ToInt32(reader["id"]);
                            string mName = $"{reader["firstName"]} {reader["lastName"]}";

                            RadioButton rb = new RadioButton
                            {
                                Text = mName,
                                Tag = mId,
                                AutoSize = true,
                                Margin = new Padding(10, 10, 10, 10)
                            };
                            rb.CheckedChanged += MasterRadioButton_CheckedChanged;
                            pnlMasters.Controls.Add(rb);
                        }

                        if (!hasMasters)
                        {
                            Label lblNo = new Label { Text = "Немає вільних майстрів на цей день.", AutoSize = true, Padding = new Padding(5) };
                            pnlMasters.Controls.Add(lblNo);
                        }
                    }
                }
            }
        }

        private void MasterRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rb && rb.Checked)
            {
                selectedMasterId = (int)rb.Tag;
                LoadAvailableSlotsForMaster();
            }
        }

        private void LoadAvailableSlotsForMaster()
        {
            lstAvailableSlots.Items.Clear();
            if (selectedMasterId == -1) return;

            List<TimeSpan> slots = GetAvailableSlots(selectedMasterId, dtpDate.Value.Date, serviceDuration);
            foreach (var slot in slots)
            {
                lstAvailableSlots.Items.Add(slot.ToString(@"hh\:mm"));
            }
        }

        private List<TimeSpan> GetAvailableSlots(int masterId, DateTime date, int serviceDurationMinutes)
        {
            List<TimeSpan> availableSlots = new List<TimeSpan>();
            TimeSpan workStart = TimeSpan.Zero;
            TimeSpan workEnd = TimeSpan.Zero;
            bool isWorking = false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. Отримуємо робочий час майстра на цей день
                string scheduleQuery = "SELECT startTime, endTime, isWorking FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate";
                using (SqlCommand cmd = new SqlCommand(scheduleQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@mId", masterId);
                    cmd.Parameters.AddWithValue("@wDate", date.Date);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isWorking = Convert.ToBoolean(reader["isWorking"]);
                            if (isWorking)
                            {
                                workStart = (TimeSpan)reader["startTime"];
                                workEnd = (TimeSpan)reader["endTime"];
                            }
                        }
                    }
                }

                if (!isWorking) return availableSlots; // Якщо вихідний — вільних місць немає

                // 2. Отримуємо існуючі записи майстра на цей день разом із тривалістю їхніх послуг
                string appsQuery = @"
            SELECT a.date, s.durationMinutes 
            FROM Appointments a
            INNER JOIN Services s ON a.serviceId = s.id
            WHERE a.masterId = @mId AND CAST(a.date AS DATE) = @wDate";

                List<(TimeSpan start, TimeSpan endWithBuffer)> busyIntervals = new List<(TimeSpan, TimeSpan)>();

                using (SqlCommand cmdApps = new SqlCommand(appsQuery, conn))
                {
                    cmdApps.Parameters.AddWithValue("@mId", masterId);
                    cmdApps.Parameters.AddWithValue("@wDate", date.Date);

                    using (SqlDataReader reader = cmdApps.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime appDateTime = Convert.ToDateTime(reader["date"]);
                            TimeSpan appStart = appDateTime.TimeOfDay;
                            int duration = Convert.ToInt32(reader["durationMinutes"]);

                            // Додаємо 15 хвилин буфера до кінця запису
                            TimeSpan appEndWithBuffer = appStart.Add(TimeSpan.FromMinutes(duration + 15));
                            busyIntervals.Add((appStart, appEndWithBuffer));
                        }
                    }
                }

                // 3. Генеруємо слоти з кроком у 10 хвилин
                TimeSpan step = TimeSpan.FromMinutes(10);
                TimeSpan serviceLength = TimeSpan.FromMinutes(serviceDurationMinutes);
                TimeSpan bufferTime = TimeSpan.FromMinutes(15);

                // не показуємо години, що вже минули
                TimeSpan earliest = TimeSpan.Zero;
                if (date.Date == DateTime.Today)
                {
                    TimeSpan now = DateTime.Now.TimeOfDay;
                    // округлюємо вгору до кроку в 10 хв
                    double steps = Math.Ceiling(now.TotalMinutes / step.TotalMinutes);
                    earliest = TimeSpan.FromMinutes(steps * step.TotalMinutes);
                }

                for (TimeSpan current = workStart; current.Add(serviceLength) <= workEnd; current = current.Add(step))
                {
                    if (current < earliest) continue;

                    TimeSpan potentialEnd = current.Add(serviceLength);
                    bool isConflict = false;

                    // Перевіряємо конфлікт із зайнятими інтервалами (враховуючи буфер)
                    foreach (var busy in busyIntervals)
                    {
                        TimeSpan ourEndWithBuffer = potentialEnd.Add(bufferTime);

                        if (current < busy.endWithBuffer && busy.start < potentialEnd ||
                    (current < busy.start && ourEndWithBuffer > busy.start))
                        {
                            isConflict = true;
                            break;
                        }
                    }

                    if (!isConflict)
                    {
                        availableSlots.Add(current);
                    }
                }
            }

            return availableSlots;
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (selectedMasterId == -1 || selectedServiceId == -1 || lstAvailableSlots.SelectedItem == null)
            {
                MessageBox.Show("Будь ласка, оберіть послугу, майстра та вільний час!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan selectedTime = TimeSpan.Parse(lstAvailableSlots.SelectedItem.ToString());
            DateTime fullAppointmentDateTime = dtpDate.Value.Date.Add(selectedTime);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string insertQuery = "INSERT INTO Appointments (clientId, masterId, serviceId, date, status) VALUES (@clientId, @masterId, @serviceId, @date, @status)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);
                    cmd.Parameters.AddWithValue("@masterId", selectedMasterId);
                    cmd.Parameters.AddWithValue("@serviceId", selectedServiceId);
                    cmd.Parameters.AddWithValue("@date", fullAppointmentDateTime);
                    cmd.Parameters.AddWithValue("@status", "Заплановано");

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Запис успішно створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }
    }
}