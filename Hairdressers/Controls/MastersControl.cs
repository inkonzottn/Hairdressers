using HairdressersApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class MastersControl : UserControl
    {
        private int selectedMasterId = -1;
        private int selectedUserId = -1;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        // UI
        private Panel pnlLeftContainer, pnlRightContainer;
        private TextBox txtSearchMaster, txtMasterFirstName, txtMasterLastName, txtMasterLogin, txtMasterPassword;
        private ComboBox cmbMasterSpecialization;
        private CheckedListBox clbMasterServices;
        private DataGridView dgvMasters;
        private Button btnSearchMaster, btnAddMaster, btnUpdateMaster, btnDeleteMaster, btnSchedule;

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);

        public MastersControl()
        {
            //InitializeComponent();
            InitializeCustomLayout();
            InitSpecializations();
            InitServices();
            LoadMasters();
        }

        // Викликати при поверненні на вкладку, щоб підтягнути нові послуги
        public void RefreshServices()
        {
            InitServices();
        }

        // ==================== ДИЗАЙН ====================

        private void InitializeCustomLayout()
        {
            this.BackColor = Color.FromArgb(244, 245, 250);
            this.Dock = DockStyle.Fill;

            // ---------- Ліва картка ----------
            pnlLeftContainer = new Panel { BackColor = Color.White, Padding = new Padding(16, 14, 16, 14) };
            Round(pnlLeftContainer, 18);

            TableLayoutPanel stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                BackColor = Color.White,
                AutoScroll = false   // було true
            };

            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnlLeftContainer.Controls.Add(stack);

            // Заголовок
            stack.Controls.Add(new Label
            {
                Text = "Майстри",
                Font = new Font("Segoe UI Semibold", 15f),
                AutoSize = true,
                ForeColor = Color.FromArgb(30, 32, 40),
                Margin = new Padding(0, 0, 0, 14)
            });

            // Пошук
            TableLayoutPanel searchRow = NewRow(2);
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            txtSearchMaster = new TextBox();
            Panel searchWrap = WrapInput(txtSearchMaster);
            searchWrap.Margin = new Padding(0, 0, 10, 0);
            txtSearchMaster.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearchMaster_Click(s, e); }
            };
            btnSearchMaster = CreateFluentButton("Пошук", Color.FromArgb(238, 239, 253), accent);
            btnSearchMaster.Width = 100;
            btnSearchMaster.Margin = new Padding(0);
            btnSearchMaster.Click += btnSearchMaster_Click;
            searchRow.Controls.Add(searchWrap, 0, 0);
            searchRow.Controls.Add(btnSearchMaster, 1, 0);
            searchRow.Margin = new Padding(0, 0, 0, 18);
            stack.Controls.Add(searchRow);

            // Ім'я | Прізвище
            txtMasterFirstName = new TextBox();
            txtMasterLastName = new TextBox();
            txtMasterFirstName.KeyPress += OnlyLetters_KeyPress;
            txtMasterLastName.KeyPress += OnlyLetters_KeyPress;
            AddPair(stack, "Ім'я", txtMasterFirstName, "Прізвище", txtMasterLastName);

            // Спеціалізація
            cmbMasterSpecialization = new ComboBox();
            AddField(stack, "Спеціалізація", cmbMasterSpecialization);

            // Логін | Пароль
            txtMasterLogin = new TextBox();
            txtMasterPassword = new TextBox { UseSystemPasswordChar = true };
            AddPair(stack, "Логін", txtMasterLogin, "Пароль", txtMasterPassword);

            // Послуги майстра
            stack.Controls.Add(MakeLabel("Послуги майстра", new Padding(2, 0, 0, 6)));
            Panel listWrap = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = fieldBg, Padding = new Padding(12, 10, 12, 10), Margin = new Padding(0, 0, 0, 18) };
            Round(listWrap, 10);
            clbMasterServices = new CheckedListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = fieldBg,
                ForeColor = Color.FromArgb(40, 42, 55),
                Font = new Font("Segoe UI", 10f),
                CheckOnClick = true
            };
            listWrap.Controls.Add(clbMasterServices);
            stack.Controls.Add(listWrap);

            // Кнопки 2 x 2
            btnAddMaster = CreateFluentButton("Додати", accent, Color.White);
            btnAddMaster.Click += btnAddMaster_Click;
            btnUpdateMaster = CreateFluentButton("Редагувати", Color.FromArgb(238, 239, 253), accent);
            btnUpdateMaster.Click += btnUpdateMaster_Click;
            stack.Controls.Add(ButtonRow(btnAddMaster, btnUpdateMaster, 10));

            btnDeleteMaster = CreateFluentButton("Видалити", Color.FromArgb(254, 238, 238), Color.FromArgb(220, 60, 60));
            btnDeleteMaster.Click += btnDeleteMaster_Click;
            btnSchedule = CreateFluentButton("Календар", Color.FromArgb(232, 246, 238), Color.FromArgb(34, 139, 84));
            btnSchedule.Click += btnSchedule_Click;
            stack.Controls.Add(ButtonRow(btnDeleteMaster, btnSchedule, 0));

            this.Controls.Add(pnlLeftContainer);

            // ---------- Права картка ----------
            pnlRightContainer = new Panel { BackColor = Color.White, Padding = new Padding(20) };
            Round(pnlRightContainer, 18);

            dgvMasters = new DataGridView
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

            dgvMasters.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvMasters.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 140);
            dgvMasters.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgvMasters.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(120, 124, 140);
            dgvMasters.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgvMasters.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            dgvMasters.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgvMasters.DefaultCellStyle.ForeColor = Color.FromArgb(40, 42, 55);
            dgvMasters.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvMasters.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 239, 253);
            dgvMasters.DefaultCellStyle.SelectionForeColor = accent;
            dgvMasters.CellClick += dgvMasters_CellClick;

            pnlRightContainer.Controls.Add(dgvMasters);
            this.Controls.Add(pnlRightContainer);

            LayoutCards();
            this.SizeChanged += (s, e) => LayoutCards();
        }

        private void LayoutCards()
        {
            float scale = this.DeviceDpi / 96f;
            int margin = (int)(20 * scale), gap = (int)(20 * scale), leftWidth = (int)(360 * scale);
            int h = Math.Max(100, this.Height - margin * 2);

            pnlLeftContainer.SetBounds(margin, margin, leftWidth, h);
            int rightX = margin + leftWidth + gap;
            pnlRightContainer.SetBounds(rightX, margin, Math.Max(100, this.Width - rightX - margin), h);
        }

        private TableLayoutPanel NewRow(int cols)
        {
            return new TableLayoutPanel
            {
                ColumnCount = cols,
                RowCount = 1,
                Dock = DockStyle.Top,
                Height = 44,
                BackColor = Color.White,
                Margin = new Padding(0)
            };
        }

        private TableLayoutPanel ButtonRow(Button left, Button right, int bottomMargin)
        {
            TableLayoutPanel row = NewRow(2);
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            left.Dock = DockStyle.Fill;
            left.Margin = new Padding(0, 0, 5, 0);
            right.Dock = DockStyle.Fill;
            right.Margin = new Padding(5, 0, 0, 0);
            row.Controls.Add(left, 0, 0);
            row.Controls.Add(right, 1, 0);
            row.Margin = new Padding(0, 0, 0, bottomMargin);
            return row;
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

        // Підпис + поле на всю ширину
        private void AddField(TableLayoutPanel stack, string label, Control control)
        {
            stack.Controls.Add(MakeLabel(label, new Padding(2, 0, 0, 6)));
            Panel wrap = WrapInput(control);
            wrap.Margin = new Padding(0, 0, 0, 10);
            stack.Controls.Add(wrap);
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
            w1.Margin = new Padding(0, 0, 6, 18);
            Panel w2 = WrapInput(c2);
            w2.Margin = new Padding(6, 0, 0, 18);
            t.Controls.Add(w1, 0, 1);
            t.Controls.Add(w2, 1, 1);

            stack.Controls.Add(t);
        }

        // Заокруглена обгортка для TextBox / ComboBox (висота 44, як на інших вкладках)
        private Panel WrapInput(Control input)
        {
            Panel wrap = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg };
            Round(wrap, 10);

            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = fieldBg;
            input.ForeColor = Color.FromArgb(40, 42, 55);
            input.Dock = DockStyle.None;

            if (input is TextBoxBase tb) tb.BorderStyle = BorderStyle.None;
            if (input is ComboBox cb)
            {
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
                cb.FlatStyle = FlatStyle.Flat;
            }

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

        // Рівномірне затемнення: amount 0.05 = на 5% темніше (без каламутних відтінків)
        private static Color Shade(Color c, float amount)
        {
            return Color.FromArgb(c.A,
                (int)(c.R * (1 - amount)),
                (int)(c.G * (1 - amount)),
                (int)(c.B * (1 - amount)));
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



        // ==================== БІЗНЕС-ЛОГІКА (без змін) ====================

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private void OnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        private void LoadMasters(string searchQuery = "")
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT m.id, m.userId, m.specialization, m.firstName, m.lastName, u.login, u.passwordHash 
                             FROM Masters m 
                             INNER JOIN Users u ON m.userId = u.id";

                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        query += " WHERE m.firstName LIKE @search OR m.lastName LIKE @search OR m.specialization LIKE @search OR u.login LIKE @search";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrEmpty(searchQuery))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchQuery + "%");
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMasters.DataSource = dt;

                            // ховаємо службові колонки
                            if (dgvMasters.Columns["id"] != null) dgvMasters.Columns["id"].Visible = false;
                            if (dgvMasters.Columns["userId"] != null) dgvMasters.Columns["userId"].Visible = false;
                            if (dgvMasters.Columns["login"] != null) dgvMasters.Columns["login"].Visible = false;
                            if (dgvMasters.Columns["passwordHash"] != null) dgvMasters.Columns["passwordHash"].Visible = false;
                            if (dgvMasters.Columns["title"] != null) dgvMasters.Columns["title"].Visible = false;
                            if (dgvMasters.Columns["serviceId"] != null) dgvMasters.Columns["serviceId"].Visible = false;

                            // красиві заголовки (імена колонок для логіки не змінюються)
                            dgvMasters.Columns["specialization"].HeaderText = "Спеціалізація";
                            dgvMasters.Columns["firstName"].HeaderText = "Ім'я";
                            dgvMasters.Columns["lastName"].HeaderText = "Прізвище";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження майстрів: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearchMaster_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchMaster.Text.Trim();
            ClearMasterInputs();
            LoadMasters(searchText);
        }

        private void InitServices()
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    DataTable dtSrv = new DataTable();
                    using (SqlDataAdapter srvAdapter = new SqlDataAdapter("SELECT id, title FROM Services", conn))
                    {
                        srvAdapter.Fill(dtSrv);
                    }

                    clbMasterServices.DataSource = dtSrv;
                    clbMasterServices.DisplayMember = "title";
                    clbMasterServices.ValueMember = "id";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження майстрів: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InitSpecializations()
        {
            cmbMasterSpecialization.Items.Clear();
            cmbMasterSpecialization.Items.AddRange(new string[] {
                "Жіночий майстер",
                "Чоловічий майстер",
                "Pro-майстер",
                "Колорист"
            });
            cmbMasterSpecialization.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnAddMaster_Click(object sender, EventArgs e)
        {
            string firstName = txtMasterFirstName.Text.Trim();
            string lastName = txtMasterLastName.Text.Trim();
            string spec = cmbMasterSpecialization.Text.Trim();
            string login = txtMasterLogin.Text.Trim();
            string password = txtMasterPassword.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(spec) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заповніть усі поля, включаючи спеціалізацію, логін та пароль!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string passwordHash = HashPassword(password);
                        string userQuery = "INSERT INTO Users (login, passwordHash, roleId) OUTPUT INSERTED.id VALUES (@login, @passwordHash, @roleId)";
                        int newUserId;
                        int newMasterId;

                        using (SqlCommand cmdUser = new SqlCommand(userQuery, connection, transaction))
                        {
                            cmdUser.Parameters.AddWithValue("@login", login);
                            cmdUser.Parameters.AddWithValue("@passwordHash", passwordHash);
                            cmdUser.Parameters.AddWithValue("@roleId", 2);

                            newUserId = (int)cmdUser.ExecuteScalar();
                        }

                        string masterQuery = "INSERT INTO Masters (userId, specialization, firstName, lastName) OUTPUT INSERTED.id VALUES (@userId, @spec, @firstName, @lastName)";
                        using (SqlCommand cmdMaster = new SqlCommand(masterQuery, connection, transaction))
                        {
                            cmdMaster.Parameters.AddWithValue("@userId", newUserId);
                            cmdMaster.Parameters.AddWithValue("@spec", spec);
                            cmdMaster.Parameters.AddWithValue("@firstName", firstName);
                            cmdMaster.Parameters.AddWithValue("@lastName", lastName);

                            newMasterId = (int)cmdMaster.ExecuteScalar();
                        }

                        foreach (DataRowView rowView in clbMasterServices.CheckedItems)
                        {
                            int serviceId = Convert.ToInt32(rowView["id"]);

                            string linkQuery = "INSERT INTO MasterServices (masterId, serviceId) VALUES (@masterId, @serviceId)";
                            using (SqlCommand cmdLink = new SqlCommand(linkQuery, connection, transaction))
                            {
                                cmdLink.Parameters.AddWithValue("@masterId", newMasterId);
                                cmdLink.Parameters.AddWithValue("@serviceId", serviceId);
                                cmdLink.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Майстра та його обліковий запис успішно створено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearMasterInputs();
                        LoadMasters();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Помилка створення майстра: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpdateMaster_Click(object sender, EventArgs e)
        {
            if (selectedMasterId == -1 || selectedUserId == -1)
            {
                MessageBox.Show("Оберіть майстра з таблиці для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = txtMasterFirstName.Text.Trim();
            string lastName = txtMasterLastName.Text.Trim();
            string spec = cmbMasterSpecialization.Text.Trim();
            string login = txtMasterLogin.Text.Trim();
            string newPassword = txtMasterPassword.Text.Trim();

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
                string.IsNullOrEmpty(spec) || string.IsNullOrEmpty(login))
            {
                MessageBox.Show("Заповніть обов'язкові поля!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(newPassword))
                        {
                            string hashedPassword = HashPassword(newPassword);
                            string userQuery = "UPDATE Users SET login = @login, passwordHash = @password WHERE id = @userId";
                            using (SqlCommand cmdUser = new SqlCommand(userQuery, conn, transaction))
                            {
                                cmdUser.Parameters.AddWithValue("@login", login);
                                cmdUser.Parameters.AddWithValue("@password", hashedPassword);
                                cmdUser.Parameters.AddWithValue("@userId", selectedUserId);
                                cmdUser.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            string userQuery = "UPDATE Users SET login = @login WHERE id = @userId";
                            using (SqlCommand cmdUser = new SqlCommand(userQuery, conn, transaction))
                            {
                                cmdUser.Parameters.AddWithValue("@login", login);
                                cmdUser.Parameters.AddWithValue("@userId", selectedUserId);
                                cmdUser.ExecuteNonQuery();
                            }
                        }

                        string masterQuery = "UPDATE Masters SET specialization = @spec, firstName = @firstName, lastName = @lastName WHERE id = @id";
                        using (SqlCommand cmdMaster = new SqlCommand(masterQuery, conn, transaction))
                        {
                            cmdMaster.Parameters.AddWithValue("@spec", spec);
                            cmdMaster.Parameters.AddWithValue("@firstName", firstName);
                            cmdMaster.Parameters.AddWithValue("@lastName", lastName);
                            cmdMaster.Parameters.AddWithValue("@id", selectedMasterId);
                            cmdMaster.ExecuteNonQuery();
                        }

                        string deleteLinksQuery = "DELETE FROM MasterServices WHERE masterId = @masterId";
                        using (SqlCommand cmdDel = new SqlCommand(deleteLinksQuery, conn, transaction))
                        {
                            cmdDel.Parameters.AddWithValue("@masterId", selectedMasterId);
                            cmdDel.ExecuteNonQuery();
                        }

                        foreach (DataRowView rowView in clbMasterServices.CheckedItems)
                        {
                            int serviceId = Convert.ToInt32(rowView["id"]);

                            string linkQuery = "INSERT INTO MasterServices (masterId, serviceId) VALUES (@masterId, @serviceId)";
                            using (SqlCommand cmdLink = new SqlCommand(linkQuery, conn, transaction))
                            {
                                cmdLink.Parameters.AddWithValue("@masterId", selectedMasterId);
                                cmdLink.Parameters.AddWithValue("@serviceId", serviceId);
                                cmdLink.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Дані успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearMasterInputs();
                        LoadMasters();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Помилка оновлення: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDeleteMaster_Click(object sender, EventArgs e)
        {
            if (selectedMasterId == -1 || selectedUserId == -1)
            {
                MessageBox.Show("Оберіть майстра для видалення!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Ви впевнені, що хочете видалити цього майстра та його обліковий запис?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string delMaster = "DELETE FROM Masters WHERE id = @masterId";
                            using (SqlCommand cmd1 = new SqlCommand(delMaster, connection, transaction))
                            {
                                cmd1.Parameters.AddWithValue("@masterId", selectedMasterId);
                                cmd1.ExecuteNonQuery();
                            }

                            string delUser = "DELETE FROM Users WHERE id = @userId";
                            using (SqlCommand cmd2 = new SqlCommand(delUser, connection, transaction))
                            {
                                cmd2.Parameters.AddWithValue("@userId", selectedUserId);
                                cmd2.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show("Майстра та його обліковий запис успішно видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearMasterInputs();
                            LoadMasters();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            MessageBox.Show("Помилка видалення: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void dgvMasters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMasters.Rows[e.RowIndex];
                selectedMasterId = Convert.ToInt32(row.Cells["id"].Value);
                selectedUserId = Convert.ToInt32(row.Cells["userId"].Value);

                cmbMasterSpecialization.SelectedItem = row.Cells["specialization"].Value.ToString();
                txtMasterFirstName.Text = row.Cells["firstName"].Value.ToString();
                txtMasterLastName.Text = row.Cells["lastName"].Value.ToString();
                txtMasterLogin.Text = row.Cells["login"].Value.ToString();

                for (int i = 0; i < clbMasterServices.Items.Count; i++)
                {
                    clbMasterServices.SetItemChecked(i, false);
                }

                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT serviceId FROM MasterServices WHERE masterId = @masterId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@masterId", selectedMasterId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            List<int> assignedServices = new List<int>();
                            while (reader.Read())
                            {
                                assignedServices.Add(Convert.ToInt32(reader["serviceId"]));
                            }

                            for (int i = 0; i < clbMasterServices.Items.Count; i++)
                            {
                                DataRowView rowView = (DataRowView)clbMasterServices.Items[i];
                                int serviceId = Convert.ToInt32(rowView["id"]);

                                if (assignedServices.Contains(serviceId))
                                {
                                    clbMasterServices.SetItemChecked(i, true);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void ClearMasterInputs()
        {
            cmbMasterSpecialization.SelectedIndex = -1;
            txtMasterFirstName.Clear();
            txtMasterLastName.Clear();
            txtMasterLogin.Clear();
            txtMasterPassword.Clear();
            selectedMasterId = -1;
            selectedUserId = -1;

            for (int i = 0; i < clbMasterServices.Items.Count; i++)
            {
                clbMasterServices.SetItemChecked(i, false);
            }
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            if (selectedMasterId == -1)
            {
                MessageBox.Show("Спочатку оберіть майстра зі списку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string masterName = $"{txtMasterFirstName.Text} {txtMasterLastName.Text}";

            using (AdminMasterScheduleForm scheduleForm = new AdminMasterScheduleForm(selectedMasterId, masterName))
            {
                scheduleForm.ShowDialog(this.FindForm());
            }
        }
    }
}