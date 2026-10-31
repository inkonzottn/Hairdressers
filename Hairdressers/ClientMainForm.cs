using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hairdressers
{
    public class ClientMainForm : Form
    {
        private int clientId;
        private string clientName;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        // UI Елементи
        private TabControl tabControl;
        private TabPage tabDashboard;
        private TabPage tabAllAppointments;

        private Label lblWelcome;
        private DataGridView dgvRecentAppointments;
        private DataGridView dgvAllAppointments;

        private Button btnBook;
        private Button btnProfile;
        private Button btnAllAppointments;
        private Button btnLogout;

        private Panel topPanel;

        public ClientMainForm(int clientId, string clientName)
        {
            this.clientId = clientId;
            this.clientName = clientName;

            InitializeCustomComponents();
            LoadClientData();
        }

        private void InitializeCustomComponents()
        {
            this.Text = $"Кабінет клієнта — {clientName}";
            // Вмикаємо повноекранний режим із самого початку
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10.5f);
            this.BackColor = Color.FromArgb(245, 247, 250); // М'який сучасний світлий фоновий відтінок

            // Верхня панель навігації/шапка (гарний сучасний дизайн замість сірого вікна)
            topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            this.Controls.Add(topPanel);

            // Вітання у шапці
            lblWelcome = new Label
            {
                Text = $"Вітаємо, {clientName}!",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Location = new Point(25, 28),
                AutoSize = true
            };
            topPanel.Controls.Add(lblWelcome);

            // Кнопка Вийти (притиснута до правого краю шапки)
            btnLogout = new Button
            {
                Text = "🚪 Вийти",
                Size = new Size(110, 40),
                Location = new Point(topPanel.Width - 130, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.FromArgb(253, 237, 237),
                ForeColor = Color.FromArgb(217, 83, 79),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => {
                if (MessageBox.Show("Ви дійсно хочете вийти з акаунта?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                }
            };
            topPanel.Controls.Add(btnLogout);

            // Головний TabControl, який заповнює весь решту екрану під шапкою
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(15, 10)
            };

            // Створюємо вкладки
            tabDashboard = new TabPage("Головна");
            tabAllAppointments = new TabPage("Історія записів");

            // Стилізація вкладок
            tabDashboard.BackColor = Color.FromArgb(245, 247, 250);
            tabAllAppointments.BackColor = Color.FromArgb(245, 247, 250);

            tabControl.TabPages.Add(tabDashboard);
            tabControl.TabPages.Add(tabAllAppointments);

            // Додаємо TabControl на форму під шапкою (панель зверху має домінувати, тому додаємо її після або робимо Dock.Fill для табконтролу під нею)
            Panel contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15)
            };
            contentPanel.Controls.Add(tabControl);
            this.Controls.Add(contentPanel);
            topPanel.SendToBack(); // Щоб шапка була зверху

            // ==================== 1. ВКЛАДКА "ГОЛОВНА" ====================

            // Панель швидких дій (Кнопки з іконками/емодзі та стильними відступами)
            Panel panelActions = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            // Сучасна панелька-контейнер для кнопок на головній
            FlowLayoutPanel flowButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            btnBook = CreateStyledButton("📅 Новий запис", Color.FromArgb(40, 167, 69), Color.White);
            btnBook.Click += (s, e) => {
                Hairdressers.CreateAppointmentForm bookForm = new Hairdressers.CreateAppointmentForm(clientId);
                bookForm.ShowDialog();
                LoadClientData(); // Оновлюємо таблиці після запису
            };

            btnProfile = CreateStyledButton("👤 Мій профіль", Color.FromArgb(23, 162, 184), Color.White);
            btnProfile.Click += BtnProfile_Click;

            btnAllAppointments = CreateStyledButton("📋 Усі записи", Color.FromArgb(108, 117, 125), Color.White);
            btnAllAppointments.Click += (s, e) => tabControl.SelectedTab = tabAllAppointments;

            flowButtons.Controls.AddRange(new Control[] { btnBook, btnProfile, btnAllAppointments });
            panelActions.Controls.Add(flowButtons);
            tabDashboard.Controls.Add(panelActions);

            // Блок останніх записів на головній
            Label lblRecentTitle = new Label
            {
                Text = "Ваші найближчі / останні записи:",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 80, 95),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(5, 0, 0, 5)
            };
            tabDashboard.Controls.Add(lblRecentTitle);
            lblRecentTitle.BringToFront();

            dgvRecentAppointments = CreateStyledDataGridView();
            tabDashboard.Controls.Add(dgvRecentAppointments);

            // ==================== 2. ВКЛАДКА "УСІ ЗАПИСИ" ====================
            Label lblAllTitle = new Label
            {
                Text = "Повна історія записів",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 80, 95),
                Dock = DockStyle.Top,
                Height = 40,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(5, 0, 0, 5)
            };
            tabAllAppointments.Controls.Add(lblAllTitle);

            dgvAllAppointments = CreateStyledDataGridView();
            tabAllAppointments.Controls.Add(dgvAllAppointments);
        }

        // Допоміжний метод для красивих кнопок у плоскому стилі (Flat design)
        private Button CreateStyledButton(string text, Color backColor, Color foreColor)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(160, 45),
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 15, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // Допоміжний метод для створення гарних таблиць без стандартного сірого «спарвжнього» вигляду WinForms
        private DataGridView CreateStyledDataGridView()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowTemplate = { Height = 35 }
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 58, 64);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            return dgv;
        }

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

                        // Повна таблиця
                        dgvAllAppointments.DataSource = dtAll;

                        // Зріз для головної сторінки (останні записи)
                        DataTable dtRecent = dtAll.Clone();
                        int limit = Math.Min(5, dtAll.Rows.Count);
                        for (int i = 0; i < limit; i++)
                        {
                            dtRecent.ImportRow(dtAll.Rows[i]);
                        }
                        dgvRecentAppointments.DataSource = dtRecent;
                    }
                }
            }
        }

        private void BtnProfile_Click(object sender, EventArgs e)
        {
            using (ClientProfileEditForm profileForm = new ClientProfileEditForm(clientId))
            {
                if (profileForm.ShowDialog() == DialogResult.OK)
                {
                    clientName = profileForm.UpdatedName;
                    lblWelcome.Text = $"Вітаємо, {clientName}!";
                    this.Text = $"Кабінет клієнта — {clientName}";
                }
            }
        }
    }


    // ==================== КОМПАКТНЕ ВІКНО ПРОФІЛЮ ====================
    public class ClientProfileEditForm : Form
    {
        private int clientId;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private Button btnSave;

        public string UpdatedName { get; private set; }

        public ClientProfileEditForm(int clientId)
        {
            this.clientId = clientId;
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Мій профіль";
            this.Size = new Size(380, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            Label lbl1 = new Label { Text = "Ім'я:", Location = new Point(25, 20), AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            txtFirstName = new TextBox { Location = new Point(25, 45), Width = 310, Font = new Font("Segoe UI", 10f) };

            Label lbl2 = new Label { Text = "Прізвище:", Location = new Point(25, 90), AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            txtLastName = new TextBox { Location = new Point(25, 115), Width = 310, Font = new Font("Segoe UI", 10f) };

            Label lbl3 = new Label { Text = "Телефон:", Location = new Point(25, 160), AutoSize = true, Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            txtPhone = new TextBox { Location = new Point(25, 185), Width = 310, Font = new Font("Segoe UI", 10f) };

            btnSave = new Button
            {
                Text = "💾 Зберегти зміни",
                Location = new Point(25, 235),
                Size = new Size(310, 45),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            this.Controls.AddRange(new Control[] { lbl1, txtFirstName, lbl2, txtLastName, lbl3, txtPhone, btnSave });
        }

        private void LoadData()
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

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string fName = txtFirstName.Text.Trim();
            string lName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(fName) || string.IsNullOrEmpty(lName) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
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
                    UpdatedName = fName;
                    MessageBox.Show("Профіль успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
        }
    }
}