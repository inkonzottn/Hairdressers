using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public class ClientMainForm : MaterialForm
    {
        private int clientId;
        private string clientName;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);
        private readonly Color pageBg = Color.FromArgb(244, 245, 250);

        private Panel pageHome, pageAppointments;
        private Button navHome, navAppointments, navProfile;

        private Label lblWelcome, lblEmpty;
        private DataGridView dgvRecent, dgvAll;
        private TextBox txtFirstName, txtLastName;
        private MaskedTextBox txtPhone;
        private float scale;

        public ClientMainForm(int clientId, string clientName)
        {
            this.clientId = clientId;
            this.clientName = clientName;

            // схема кольорів (така сама, як в адмін-формі)
            MaterialSkinManager m = MaterialSkinManager.Instance;
            m.Theme = MaterialSkinManager.Themes.LIGHT;
            m.ColorScheme = new ColorScheme(
                Primary.Indigo500, Primary.Indigo500,
                Primary.Indigo100, Accent.Indigo200,
                TextShade.WHITE);

            InitializeCustomComponents();
            m.AddFormToManage(this);
            LoadClientData();
        }

        // ==================== ДИЗАЙН ====================

        private void InitializeCustomComponents()
        {
            this.Text = "Перукарня";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

            scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            Panel root = new Panel { BackColor = pageBg, Padding = new Padding((int)(20 * scale)) };

            // Контент (Fill додаємо першим, навігацію Top після нього)
            Panel host = new Panel { Dock = DockStyle.Fill, BackColor = pageBg };
            root.Controls.Add(host);

            pageHome = new Panel { Dock = DockStyle.Fill, BackColor = pageBg };
            pageAppointments = new Panel { Dock = DockStyle.Fill, BackColor = pageBg, Visible = false };
            host.Controls.AddRange(new Control[] { pageHome, pageAppointments });

            BuildHome();
            BuildAppointments();

            // Навігація
            Panel navBar = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = pageBg };

            FlowLayoutPanel flow = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = pageBg, WrapContents = false };
            navHome = CreateNavButton("Головна", () => ShowPage(pageHome));
            navAppointments = CreateNavButton("Мої записи", () => ShowPage(pageAppointments));
            navProfile = CreateNavButton("Мій профіль", ShowProfileDialog);
            flow.Controls.AddRange(new Control[] { navHome, navAppointments, navProfile });
            navBar.Controls.Add(flow);

            Panel logoutHost = new Panel { Dock = DockStyle.Right, Width = 140, BackColor = pageBg };
            Button btnLogout = CreateFluentButton("Вийти", Color.FromArgb(254, 238, 238), Color.FromArgb(220, 60, 60), pageBg);
            btnLogout.Dock = DockStyle.Top;
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show("Ви дійсно хочете вийти з акаунта?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    this.Close();
            };
            logoutHost.Controls.Add(btnLogout);
            navBar.Controls.Add(logoutHost);

            root.Controls.Add(navBar);

            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);

            ShowPage(pageHome);
        }

        private void BuildHome()
        {
            // Картка з найближчими записами (Fill додаємо першою)
            Panel card = NewCard();
            dgvRecent = CreateStyledDataGridView();
            card.Controls.Add(dgvRecent);

            lblEmpty = new Label
            {
                Text = "Майбутніх записів поки немає. Час записатися!",
                Dock = DockStyle.Top,
                Height = 44,
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(140, 144, 160),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Visible = false
            };
            card.Controls.Add(lblEmpty);
            card.Controls.Add(CardTitle("Найближчі записи"));
            pageHome.Controls.Add(card);

            pageHome.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 16, BackColor = pageBg });

            // Банер-привітання
            Panel hero = new Panel
            {
                Dock = DockStyle.Top,
                Height = (int)(120 + 45 * scale),
                BackColor = pageBg,
                Padding = new Padding(14)
            };
            hero.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, hero.Width - 1, hero.Height - 1), 36))
                using (SolidBrush b = new SolidBrush(accent))
                    e.Graphics.FillPath(b, p);
            };
            hero.Resize += (s, e) => hero.Invalidate();

            FlowLayoutPanel inner = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = accent,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(18, 8, 0, 0)
            };

            lblWelcome = new Label
            {
                Text = "Вітаємо, " + clientName + "!",
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 20f),
                ForeColor = Color.White,
                BackColor = accent,
                Margin = new Padding(0, 0, 0, 2)
            };
            Label sub = new Label
            {
                Text = "Бажаєте зробити запис? Оберіть послугу, майстра та зручний час.",
                AutoSize = true,
                Font = new Font("Segoe UI", 11f),
                ForeColor = Color.FromArgb(224, 225, 253),
                BackColor = accent,
                Margin = new Padding(0, 0, 0, 12)
            };
            Button btnBook = CreateFluentButton("Записатися", Color.White, accent, accent);
            btnBook.Width = 200;
            btnBook.Margin = new Padding(0);
            btnBook.Click += (s, e) =>
            {
                using (CreateAppointmentForm f = new CreateAppointmentForm(clientId))
                    f.ShowDialog(this);
                LoadClientData();
            };

            inner.Controls.AddRange(new Control[] { lblWelcome, sub, btnBook });
            hero.Controls.Add(inner);
            pageHome.Controls.Add(hero);
        }

        private void BuildAppointments()
        {
            Panel card = NewCard();
            dgvAll = CreateStyledDataGridView();
            card.Controls.Add(dgvAll);
            card.Controls.Add(CardTitle("Усі записи"));
            pageAppointments.Controls.Add(card);
        }

        private void ShowProfileDialog()
        {
            int headerH = (int)(64 * scale);

            MaterialForm dlg = new MaterialForm
            {
                Text = "Мій профіль",
                Sizable = false,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size((int)(420 * scale), headerH + (int)(400 * scale))
            };
            MaterialSkinManager.Instance.AddFormToManage(dlg);

            Panel root = new Panel { BackColor = pageBg, Padding = new Padding((int)(16 * scale)) };
            Panel card = NewCard();
            root.Controls.Add(card);

            TableLayoutPanel stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Color.White };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.Controls.Add(stack);

            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtPhone = new MaskedTextBox { Mask = "+38 (000) 000-00-00" };
            AddField(stack, "Ім'я", txtFirstName);
            txtFirstName.KeyPress += OnlyLetters_KeyPress;
            AddField(stack, "Прізвище", txtLastName);
            txtLastName.KeyPress += OnlyLetters_KeyPress;
            AddField(stack, "Телефон", txtPhone);

            Button btnSave = CreateFluentButton("Зберегти зміни", accent, Color.White, Color.White);
            btnSave.Dock = DockStyle.Top;
            btnSave.Margin = new Padding(0, 6, 0, 0);
            btnSave.Click += (s, e) => { if (SaveProfile()) dlg.Close(); };
            stack.Controls.Add(btnSave);

            dlg.Controls.Add(root);
            root.SetBounds(0, headerH, dlg.ClientSize.Width, dlg.ClientSize.Height - headerH);

            LoadProfile();
            dlg.ShowDialog(this);
        }

        private void ShowPage(Panel page)
        {
            pageHome.Visible = page == pageHome;
            pageAppointments.Visible = page == pageAppointments;

            navHome.Tag = page == pageHome;
            navAppointments.Tag = page == pageAppointments;
            navHome.Invalidate(); navAppointments.Invalidate(); navProfile.Invalidate();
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

        private void FormatGrid(DataGridView g)
        {
            if (g.Columns["Час запису"] != null)
                g.Columns["Час запису"].DefaultCellStyle.Format = "dd.MM.yyyy  HH:mm";
            if (g.Columns["Ціна (грн)"] != null)
                g.Columns["Ціна (грн)"].DefaultCellStyle.Format = "0.##";
        }

        private Label MakeLabel(string text, Padding margin)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(110, 114, 130), Margin = margin };
        }

        private void AddField(TableLayoutPanel stack, string label, Control input)
        {
            stack.Controls.Add(MakeLabel(label, new Padding(2, 0, 0, 6)));

            Panel wrap = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg, Margin = new Padding(0, 0, 0, 12) };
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
            stack.Controls.Add(wrap);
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

        // surface: колір фону, на якому лежить кнопка (щоб кути зливалися)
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

        // Кнопка навігації: активна = фіолетова, решта прозорі
        private Button CreateNavButton(string text, Action onClick)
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
            btn.Click += (s, e) => onClick();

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

        private void LoadClientData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT a.date AS [Час запису], m.firstName + ' ' + m.lastName AS [Майстер], s.title AS [Послуга], s.price AS [Ціна (грн)]
                    FROM Appointments a
                    INNER JOIN Masters m ON a.masterId = m.id
                    INNER JOIN Services s ON a.serviceId = s.id
                    WHERE a.clientId = @clientId
                    ORDER BY a.date DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dtAll = new DataTable();
                        adapter.Fill(dtAll);
                        dgvAll.DataSource = dtAll;

                        // Найближчі: майбутні записи, від найранішого, не більше 5
                        DataTable dtRecent = dtAll.Clone();
                        for (int i = dtAll.Rows.Count - 1; i >= 0 && dtRecent.Rows.Count < 5; i--)
                        {
                            if (Convert.ToDateTime(dtAll.Rows[i]["Час запису"]) >= DateTime.Now)
                                dtRecent.ImportRow(dtAll.Rows[i]);
                        }
                        dgvRecent.DataSource = dtRecent;
                        lblEmpty.Visible = dtRecent.Rows.Count == 0;
                    }
                }
            }
            FormatGrid(dgvAll);
            FormatGrid(dgvRecent);
        }

        private void LoadProfile()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT firstName, lastName, phoneNumber FROM Clients WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", clientId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtFirstName.Text = reader["firstName"].ToString();
                            txtLastName.Text = reader["lastName"].ToString();
                            txtPhone.Text = reader["phoneNumber"].ToString();
                        }
                    }
                }
            }
        }

        private bool SaveProfile()
        {
            string fName = txtFirstName.Text.Trim();
            string lName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(fName) || string.IsNullOrEmpty(lName) || !txtPhone.MaskCompleted)
            {
                MessageBox.Show("Будь ласка, заповніть усі поля (телефон повністю)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Clients SET firstName = @fName, lastName = @lName, phoneNumber = @phone WHERE id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@fName", fName);
                    cmd.Parameters.AddWithValue("@lName", lName);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@id", clientId);
                    cmd.ExecuteNonQuery();
                }
            }

            clientName = fName;
            lblWelcome.Text = "Вітаємо, " + clientName + "!";
            MessageBox.Show("Профіль успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private void OnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
    }
}