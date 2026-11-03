using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ClientsControl : UserControl
    {
        private int selectedClientId = -1;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        // UI
        private Panel pnlLeftContainer, pnlRightContainer;
        private TextBox txtSearchClient, txtClientFirstName, txtClientLastName;
        private MaskedTextBox txtClientPhoneNumber;
        private DataGridView dgvClients;
        private Button btnSearchClient, btnAddClient, btnUpdateClient, btnDeleteClient, btnCreateAppointment, btnViewAppointments;
        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);

        public ClientsControl()
        {
            InitializeComponent();
            InitializeCustomLayout();
            LoadClients();
        }

        // ==================== ДИЗАЙН ====================

        private void InitializeCustomLayout()
        {
            this.BackColor = Color.FromArgb(244, 245, 250);
            this.Dock = DockStyle.Fill;

            // ---------- Ліва картка ----------
            pnlLeftContainer = new Panel { BackColor = Color.White, Padding = new Padding(20, 14, 20, 14) };
            Round(pnlLeftContainer, 18);

            // Вертикальний стек: кожен рядок має свою висоту, ширина = ширина картки
            TableLayoutPanel stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                BackColor = Color.White,
                AutoScroll = false
            };
            stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            pnlLeftContainer.Controls.Add(stack);

            // Заголовок
            stack.Controls.Add(new Label
            {
                Text = "Клієнти",
                Font = new Font("Segoe UI Semibold", 15f),
                AutoSize = true,
                ForeColor = Color.FromArgb(30, 32, 40),
                Margin = new Padding(0, 0, 0, 0)
            });

            // Пошук: поле + кнопка в один рядок
            TableLayoutPanel searchRow = NewRow(2);
            searchRow.Height = 36;   // як у полів
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));   // було AutoSize
            txtSearchClient = WrapInput(new TextBox());
            txtSearchClient.Parent.Margin = new Padding(0, 0, 10, 0);
            txtSearchClient.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearchClient_Click(s, e); }
            };
            btnSearchClient = CreateFluentButton("Пошук", Color.FromArgb(238, 239, 253), accent);
            btnSearchClient.Dock = DockStyle.Fill;   // було Width = 100
            btnSearchClient.Margin = new Padding(0);
            btnSearchClient.Click += btnSearchClient_Click;
            searchRow.Controls.Add(txtSearchClient.Parent, 0, 0);
            searchRow.Controls.Add(btnSearchClient, 1, 0);
            searchRow.Margin = new Padding(0, 0, 0, 10);
            stack.Controls.Add(searchRow);

            // Поля
            AddField(stack, "Ім'я", out txtClientFirstName, new TextBox());
            txtClientFirstName.KeyPress += OnlyLetters_KeyPress;

            AddField(stack, "Прізвище", out txtClientLastName, new TextBox());
            txtClientLastName.KeyPress += OnlyLetters_KeyPress;

            AddField(stack, "Телефон", out txtClientPhoneNumber, new MaskedTextBox { Mask = "+38 (000) 000-00-00" });

            // Кнопки
            btnAddClient = CreateFluentButton("Додати", accent, Color.White);
            btnAddClient.Click += btnAddClient_Click;
            btnAddClient.Margin = new Padding(0, 4, 0, 8);
            btnAddClient.Dock = DockStyle.Top;
            stack.Controls.Add(btnAddClient);

            btnUpdateClient = CreateFluentButton("Редагувати", Color.FromArgb(238, 239, 253), accent);
            btnUpdateClient.Click += btnUpdateClient_Click;
            btnUpdateClient.Margin = new Padding(0, 0, 0, 8);
            btnUpdateClient.Dock = DockStyle.Top;
            stack.Controls.Add(btnUpdateClient);

            btnViewAppointments = CreateFluentButton("Записи клієнта", Color.FromArgb(243, 244, 249), Color.FromArgb(60, 64, 80));
            btnViewAppointments.Click += btnViewAppointments_Click;
            btnViewAppointments.Margin = new Padding(0, 0, 0, 8);
            btnViewAppointments.Dock = DockStyle.Top;
            stack.Controls.Add(btnViewAppointments);

            TableLayoutPanel bottomRow = NewRow(2);
            bottomRow.Height = 36;


            //TableLayoutPanel bottomRow = NewRow(2);
            bottomRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            bottomRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            btnDeleteClient = CreateFluentButton("Видалити", Color.FromArgb(254, 238, 238), Color.FromArgb(220, 60, 60));
            btnDeleteClient.Click += btnDeleteClient_Click;
            btnDeleteClient.Dock = DockStyle.Fill;
            btnDeleteClient.Margin = new Padding(0, 0, 5, 0);
            btnCreateAppointment = CreateFluentButton("Запис", Color.FromArgb(232, 246, 238), Color.FromArgb(34, 139, 84));
            btnCreateAppointment.Click += btnCreateAppointment_Click;
            btnCreateAppointment.Dock = DockStyle.Fill;
            btnCreateAppointment.Margin = new Padding(5, 0, 0, 0);
            bottomRow.Controls.Add(btnDeleteClient, 0, 0);
            bottomRow.Controls.Add(btnCreateAppointment, 1, 0);
            stack.Controls.Add(bottomRow);

            this.Controls.Add(pnlLeftContainer);

            // ---------- Права картка ----------
            pnlRightContainer = new Panel { BackColor = Color.White, Padding = new Padding(20) };
            Round(pnlRightContainer, 18);

            dgvClients = new DataGridView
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

            dgvClients.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 140);
            dgvClients.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgvClients.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(120, 124, 140);
            dgvClients.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgvClients.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            dgvClients.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgvClients.DefaultCellStyle.ForeColor = Color.FromArgb(40, 42, 55);
            dgvClients.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvClients.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 239, 253);
            dgvClients.DefaultCellStyle.SelectionForeColor = accent;
            dgvClients.CellClick += dgvClients_CellClick;

            pnlRightContainer.Controls.Add(dgvClients);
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

        // Підпис + поле одним блоком
        private void AddField<T>(TableLayoutPanel stack, string label, out T input, T control) where T : TextBoxBase
        {
            stack.Controls.Add(new Label
            {
                Text = label,
                AutoSize = true,
                Height = 36,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(110, 114, 130),
                Margin = new Padding(2, 0, 0, 6)
            });

            input = WrapInput(control);
            input.Parent.Margin = new Padding(0, 0, 0, 10);
            stack.Controls.Add(input.Parent);
        }

        // Обгортає TextBox у заокруглену панель, що розтягується по ширині
        private T WrapInput<T>(T input) where T : TextBoxBase
        {
            Panel wrap = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = fieldBg, Padding = new Padding(14, 0, 14, 0) };
            Round(wrap, 10);

            input.BorderStyle = BorderStyle.None;
            input.Font = new Font("Segoe UI", 11f);
            input.BackColor = fieldBg;
            input.ForeColor = Color.FromArgb(40, 42, 55);
            input.Dock = DockStyle.None;
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;

            wrap.Resize += (s, e) =>
            {
                input.Width = wrap.Width - 28;
                input.Location = new Point(14, (wrap.Height - input.Height) / 2);
            };
            input.Enter += (s, e) => { wrap.BackColor = Color.FromArgb(232, 233, 252); input.BackColor = wrap.BackColor; };
            input.Leave += (s, e) => { wrap.BackColor = fieldBg; input.BackColor = fieldBg; };

            wrap.Controls.Add(input);
            return input;
        }

        private Button CreateFluentButton(string text, Color bgColor, Color fgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Height = 36,
                MinimumSize = new Size(0, 36),
                MaximumSize = new Size(0, 36),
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

        private static Color Shade(Color c, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - amount)), (int)(c.G * (1 - amount)), (int)(c.B * (1 - amount)));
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

        private void LoadClients(string searchQuery = "")
        {
            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, firstName, lastName, phoneNumber FROM Clients";

                    if (!string.IsNullOrEmpty(searchQuery))
                    {
                        query += " WHERE firstName LIKE @search OR lastName LIKE @search OR phoneNumber LIKE @search";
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
                            dgvClients.DataSource = dt;

                            if (dgvClients.Columns["id"] != null)
                                dgvClients.Columns["id"].Visible = false;

                            // красиві заголовки (імена колонок для логіки не змінюються)
                            dgvClients.Columns["firstName"].HeaderText = "Ім'я";
                            dgvClients.Columns["lastName"].HeaderText = "Прізвище";
                            dgvClients.Columns["phoneNumber"].HeaderText = "Телефон";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження клієнтів: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearchClient_Click(object sender, EventArgs e)
        {
            ClearClientInputs();
            string searchText = txtSearchClient.Text.Trim();
            dgvClients.ClearSelection();
            LoadClients(searchText);
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            string firstName = txtClientFirstName.Text.Trim();
            string lastName = txtClientLastName.Text.Trim();
            string phone = txtClientPhoneNumber.Text.Trim();

            if (!txtClientPhoneNumber.MaskCompleted)
            {
                MessageBox.Show("Введіть номер телефону повністю!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!phone.StartsWith("+38 (0"))
            {
                MessageBox.Show("Номер телефону має починатися з українського коду (наприклад, +38 (099)...)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Заповніть усі поля клієнта!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO Clients (firstName, lastName, phoneNumber) VALUES (@firstName, @lastName, @phone)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", firstName);
                        cmd.Parameters.AddWithValue("@lastName", lastName);
                        cmd.Parameters.AddWithValue("@phone", phone);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Клієнта успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearClientInputs();
                        LoadClients();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvClients.Rows[e.RowIndex];
                selectedClientId = Convert.ToInt32(row.Cells["id"].Value);
                txtClientFirstName.Text = row.Cells["firstName"].Value.ToString();
                txtClientLastName.Text = row.Cells["lastName"].Value.ToString();
                txtClientPhoneNumber.Text = row.Cells["phoneNumber"].Value.ToString();
            }
        }

        private void btnDeleteClient_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show("Оберіть клієнта для видалення!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Ви впевнені, що хочете видалити цього клієнта?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection connection = GetConnection())
                {
                    try
                    {
                        connection.Open();
                        string query = "DELETE FROM Clients WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedClientId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Клієнта видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearClientInputs();
                            LoadClients();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnUpdateClient_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show("Оберіть клієнта з таблиці для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string firstName = txtClientFirstName.Text.Trim();
            string lastName = txtClientLastName.Text.Trim();
            string phone = txtClientPhoneNumber.Text.Trim();

            if (!txtClientPhoneNumber.MaskCompleted)
            {
                MessageBox.Show("Введіть номер телефону повністю!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!phone.StartsWith("+38 (0"))
            {
                MessageBox.Show("Номер телефону має починатися з українського коду (наприклад, +38 (099)...)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Заповніть усі поля клієнта!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Clients SET firstName = @firstName, lastName = @lastName, phoneNumber = @phone WHERE id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@firstName", firstName);
                        cmd.Parameters.AddWithValue("@lastName", lastName);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@id", selectedClientId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Дані клієнта успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearClientInputs();
                        LoadClients();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCreateAppointment_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show("Спочатку оберіть клієнта зі списку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (CreateAppointmentForm appointmentForm = new CreateAppointmentForm(selectedClientId))
            {
                appointmentForm.ShowDialog(this.FindForm());
            }
        }

        private void btnViewAppointments_Click(object sender, EventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show("Спочатку оберіть клієнта зі списку!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = (txtClientFirstName.Text + " " + txtClientLastName.Text).Trim();

            try
            {
                using (ClientAppointmentsForm f = new ClientAppointmentsForm(selectedClientId, name))
                {
                    if (!f.HasAppointments)
                    {
                        MessageBox.Show("У цього клієнта ще немає записів.", "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    f.ShowDialog(this.FindForm());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження записів: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearClientInputs()
        {
            txtClientFirstName.Clear();
            txtClientLastName.Clear();
            txtClientPhoneNumber.Clear();
            selectedClientId = -1;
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