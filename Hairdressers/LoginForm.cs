using HairdressersApp;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class LoginForm : MaterialForm
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";
        private bool isStaffMode = true;

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);
        private readonly Color pageBg = Color.FromArgb(244, 245, 250);

        private Label lblTitle;
        private TableLayoutPanel panelStaff, panelClient;
        private TextBox txtStaffLogin, txtStaffPassword, txtClientLastName, txtClientFirstName;
        private MaskedTextBox txtClientPhone;
        private Button btnLogin, btnModeStaff, btnModeClient;

        public LoginForm()
        {
            MaterialSkinManager m = MaterialSkinManager.Instance;
            m.Theme = MaterialSkinManager.Themes.LIGHT;
            m.ColorScheme = new ColorScheme(
                Primary.Indigo500, Primary.Indigo500,
                Primary.Indigo100, Accent.Indigo200,
                TextShade.WHITE);

            InitializeCustomComponents();
            m.AddFormToManage(this);
            SetupFormForStaff();
            UpdateModeButtons();
        }

        // ==================== ДИЗАЙН ====================

        private void InitializeCustomComponents()
        {
            this.Text = "Перукарня";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Sizable = false;
            this.Size = new Size(460, 620);

            float scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            Panel root = new Panel { BackColor = pageBg, Padding = new Padding((int)(16 * scale)) };
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(26, 22, 26, 22) };
            Round(card, 18);
            root.Controls.Add(card);

            TableLayoutPanel stack = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Color.White };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            card.Controls.Add(stack);

            // Заголовок
            lblTitle = new Label
            {
                Text = "Вхід для Персоналу",
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 17f),
                ForeColor = Color.FromArgb(30, 32, 40),
                Margin = new Padding(0, 0, 0, 2)
            };
            stack.Controls.Add(lblTitle);
            stack.Controls.Add(MakeLabel("Ласкаво просимо до перукарні", new Padding(2, 0, 0, 16)));

            // Перемикач режимів
            Panel toggle = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg, Padding = new Padding(4), Margin = new Padding(0, 0, 0, 18) };
            Round(toggle, 14);
            TableLayoutPanel toggleRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = fieldBg };
            toggleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            toggleRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            btnModeStaff = CreateModeButton("Персонал");
            btnModeClient = CreateModeButton("Клієнт");
            btnModeStaff.Click += btnModeStaff_Click;
            btnModeClient.Click += btnModeClient_Click;
            btnModeStaff.Click += (s, e) => UpdateModeButtons();
            btnModeClient.Click += (s, e) => UpdateModeButtons();
            toggleRow.Controls.Add(btnModeStaff, 0, 0);
            toggleRow.Controls.Add(btnModeClient, 1, 0);
            toggle.Controls.Add(toggleRow);
            stack.Controls.Add(toggle);

            // Персонал
            panelStaff = NewFieldsPanel();
            txtStaffLogin = new TextBox();
            txtStaffPassword = new TextBox { UseSystemPasswordChar = true };
            AddField(panelStaff, "Логін", txtStaffLogin);
            AddField(panelStaff, "Пароль", txtStaffPassword);
            stack.Controls.Add(panelStaff);

            // Клієнт
            panelClient = NewFieldsPanel();
            txtClientPhone = new MaskedTextBox { Mask = "+38 (000) 000-00-00" };
            txtClientFirstName = new TextBox();
            txtClientLastName = new TextBox();
            AddField(panelClient, "Телефон", txtClientPhone);
            AddField(panelClient, "Ім'я", txtClientFirstName);
            AddField(panelClient, "Прізвище", txtClientLastName);
            txtClientFirstName.KeyPress += OnlyLetters_KeyPress;
            txtClientLastName.KeyPress += OnlyLetters_KeyPress;
            stack.Controls.Add(panelClient);

            // Кнопка входу
            btnLogin = CreateFluentButton("Увійти", accent, Color.White, Color.White);
            btnLogin.Dock = DockStyle.Top;
            btnLogin.Margin = new Padding(0, 8, 0, 0);
            btnLogin.Click += btnLogin_Click;
            stack.Controls.Add(btnLogin);
            this.AcceptButton = btnLogin;   // Enter = вхід

            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
        }

        private TableLayoutPanel NewFieldsPanel()
        {
            TableLayoutPanel p = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.White,
                Margin = new Padding(0)
            };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return p;
        }

        private Label MakeLabel(string text, Padding margin)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(110, 114, 130), Margin = margin };
        }

        private void AddField(TableLayoutPanel panel, string label, TextBoxBase input)
        {
            panel.Controls.Add(MakeLabel(label, new Padding(2, 0, 0, 6)));

            Panel wrap = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg, Margin = new Padding(0, 0, 0, 12) };
            Round(wrap, 10);

            input.BorderStyle = BorderStyle.None;
            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = fieldBg;
            input.ForeColor = Color.FromArgb(40, 42, 55);
            input.Dock = DockStyle.None;

            wrap.Resize += (s, e) =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            input.Enter += (s, e) => { wrap.BackColor = Color.FromArgb(232, 233, 252); input.BackColor = wrap.BackColor; };
            input.Leave += (s, e) => { wrap.BackColor = fieldBg; input.BackColor = fieldBg; };

            wrap.Controls.Add(input);
            panel.Controls.Add(wrap);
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
                Font = new Font("Segoe UI Semibold", 10.5f),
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

        // Кнопка перемикача: активна = фіолетова, неактивна = прозора на сірому фоні
        private Button CreateModeButton(string text)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                BackColor = fieldBg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10f),
                Cursor = Cursors.Hand,
                TabStop = false,
                Tag = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = fieldBg;
            btn.FlatAppearance.MouseDownBackColor = fieldBg;

            btn.Paint += (s, e) =>
            {
                bool active = (bool)btn.Tag;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(fieldBg);
                if (active)
                    using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                    using (SolidBrush b = new SolidBrush(accent))
                        e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                    active ? Color.White : Color.FromArgb(90, 94, 112),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        private void UpdateModeButtons()
        {
            btnModeStaff.Tag = isStaffMode;
            btnModeClient.Tag = !isStaffMode;
            btnModeStaff.Invalidate();
            btnModeClient.Invalidate();
            btnLogin.Text = isStaffMode ? "Увійти" : "Увійти / Зареєструватися";
            btnLogin.Invalidate();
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

        private void OnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '\'')
                e.Handled = true;
        }

        // ==================== ЛОГІКА ====================

        private void btnModeClient_Click(object sender, EventArgs e)
        {
            isStaffMode = false;
            lblTitle.Text = "Вхід / Реєстрація клієнта";
            panelStaff.Visible = false;
            panelClient.Visible = true;
        }

        private void btnModeStaff_Click(object sender, EventArgs e)
        {
            isStaffMode = true;
            lblTitle.Text = "Вхід для Персоналу";
            panelStaff.Visible = true;
            panelClient.Visible = false;
        }

        private void SetupFormForStaff()
        {
            panelStaff.Visible = true;
            panelClient.Visible = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (isStaffMode)
                LoginStaff();
            else
                LoginOrRegisterClient();
        }

        private void LoginStaff()
        {
            string login = txtStaffLogin.Text.Trim();
            string password = txtStaffPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = HashPassword(password);

            using (SqlConnection connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = @"
                        SELECT u.roleId, m.id AS masterId, m.firstName, m.lastName 
                        FROM Users u 
                        LEFT JOIN Masters m ON u.id = m.userId
                        WHERE u.login = @login AND u.passwordHash = @passwordHash";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@passwordHash", passwordHash);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int roleId = Convert.ToInt32(reader["roleId"]);
                                MessageBox.Show("Успішний вхід!", "Вітаємо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtStaffLogin.Clear();
                                txtStaffPassword.Clear();

                                if (roleId == 1)
                                {
                                    LoadClientMainForm(0, "Admin", "Admin");
                                }
                                else if (roleId == 2)
                                {
                                    int masterId = reader["masterId"] != DBNull.Value ? Convert.ToInt32(reader["masterId"]) : 0;
                                    string firstName = reader["firstName"] != DBNull.Value ? reader["firstName"].ToString() : "Майстер";
                                    string lastName = reader["lastName"] != DBNull.Value ? reader["lastName"].ToString() : "";
                                    string masterFullName = $"{firstName} {lastName}".Trim();

                                    LoadClientMainForm(masterId, masterFullName, "Master");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Невірний логін або пароль!", "Помилка входу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка підключення до БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoginOrRegisterClient()
        {
            string phone = txtClientPhone.Text.Trim();
            string lastName = txtClientLastName.Text.Trim();
            string firstName = txtClientFirstName.Text.Trim();

            if (!txtClientPhone.MaskCompleted || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Будь ласка, заповніть номер телефону (повністю), ім'я та прізвище!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    string checkQuery = "SELECT id, firstName, lastName FROM Clients WHERE phoneNumber = @phone";
                    using (SqlCommand cmd = new SqlCommand(checkQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@phone", phone);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            string roleName = "Client";
                            if (reader.Read())
                            {
                                // клієнт існує: звіряємо ім'я та прізвище для безпеки
                                string dbLastName = reader["lastName"].ToString();
                                string dbFirstName = reader["firstName"].ToString();
                                int clientId = Convert.ToInt32(reader["id"]);

                                bool isLastNameMatch = dbLastName.Equals(lastName, StringComparison.OrdinalIgnoreCase);
                                bool isFirstNameMatch = dbFirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase);

                                if (isLastNameMatch && isFirstNameMatch)
                                {
                                    MessageBox.Show($"Вітаємо з поверненням, {dbFirstName}!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    this.Hide();
                                    LoadClientMainForm(clientId, dbFirstName, roleName);
                                }
                                else
                                {
                                    MessageBox.Show("Введені дані не збігаються з власником цього номера телефону!", "Помилка безпеки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                // клієнта немає: реєструємо нового
                                reader.Close();

                                string insertQuery = @"INSERT INTO Clients (firstName, lastName, phoneNumber) VALUES (@firstName, @lastName, @phone);
                                                       SELECT CAST(SCOPE_IDENTITY() AS INT);";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                                {
                                    insertCmd.Parameters.AddWithValue("@firstName", firstName);
                                    insertCmd.Parameters.AddWithValue("@lastName", lastName);
                                    insertCmd.Parameters.AddWithValue("@phone", phone);

                                    object newIdObj = insertCmd.ExecuteScalar();
                                    int clientId = (newIdObj != null && newIdObj != DBNull.Value) ? Convert.ToInt32(newIdObj) : 0;

                                    MessageBox.Show("Реєстрація успішна! Ласкаво просимо.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    this.Hide();
                                    LoadClientMainForm(clientId, firstName, roleName);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка бази даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                    builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private void LoadClientMainForm(int id, string name, string role)
        {
            Form targetForm = null;

            switch (role)
            {
                case "Client":
                    targetForm = new ClientMainForm(id, name);
                    break;
                case "Master":
                    targetForm = new MasterMainForm(id, name);
                    break;
                case "Admin":
                    targetForm = new AdminMainForm();
                    break;
            }

            if (targetForm != null)
            {
                targetForm.FormClosed += (s, args) =>
                {
                    // після виходу очищаємо поля, щоб пароль не лишався
                    txtStaffPassword.Clear();
                    txtClientPhone.Clear();
                    txtClientFirstName.Clear();
                    txtClientLastName.Clear();
                    this.Show();
                };

                targetForm.Show();
                this.Hide();
            }
        }
    }
}