using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ServicesControl : UserControl
    {
        private int selectedServiceId = -1;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        // UI Елементи
        private Panel pnlLeftContainer;
        private Panel pnlRightContainer;
        private TextBox txtName;
        private TextBox txtDuration;
        private TextBox txtPrice;
        private DataGridView dgvServices;
        private Button btnAdd, btnUpdate, btnDelete;

        public ServicesControl()
        {
            InitializeComponent();

            InitializeCustomLayout();
            LoadServices();
        }

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);

        private void InitializeCustomLayout()
        {
            this.BackColor = Color.FromArgb(244, 245, 250);
            this.Dock = DockStyle.Fill;
            this.Padding = new Padding(15);

            // Ліва картка
            pnlLeftContainer = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(360, 520),
                BackColor = Color.White,
            };
            Round(pnlLeftContainer, 18);

            pnlLeftContainer.Controls.Add(new Label
            {
                Text = "Керування послугами",
                Font = new Font("Segoe UI Semibold", 15f),
                Location = new Point(20, 22),
                AutoSize = true,
                ForeColor = Color.FromArgb(30, 32, 40)
            });

            int startY = 80;
            txtName = AddField("Назва послуги", startY);
            txtDuration = AddField("Тривалість (хв)", startY + 85);
            txtPrice = AddField("Ціна (грн)", startY + 170);

            btnAdd = CreateFluentButton("Зберегти послугу", accent, Color.White, startY + 265);
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = CreateFluentButton("Редагувати", Color.FromArgb(238, 239, 253), accent, startY + 325);
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = CreateFluentButton("Видалити", Color.FromArgb(254, 238, 238), Color.FromArgb(220, 60, 60), startY + 385);
            btnDelete.Click += BtnDelete_Click;

            pnlLeftContainer.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });
            this.Controls.Add(pnlLeftContainer);

            // Права картка
            pnlRightContainer = new Panel
            {
                Location = new Point(400, 20),
                Size = new Size(740, 520),
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            Round(pnlRightContainer, 18);

            dgvServices = new DataGridView
            {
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
                RowTemplate = { Height = 44 },
                Dock = DockStyle.Fill
            };

            dgvServices.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvServices.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 140);
            dgvServices.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgvServices.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(120, 124, 140);
            dgvServices.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgvServices.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);

            dgvServices.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgvServices.DefaultCellStyle.ForeColor = Color.FromArgb(40, 42, 55);
            dgvServices.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvServices.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 239, 253);
            dgvServices.DefaultCellStyle.SelectionForeColor = accent;
            dgvServices.CellClick += DgvServices_CellClick;

            pnlRightContainer.Controls.Add(dgvServices);
            this.Controls.Add(pnlRightContainer);
            LayoutCards();
            this.SizeChanged += (s, e) => LayoutCards();
        }

        private void LayoutCards()
        {
            int margin = 20, leftWidth = 360, gap = 20;
            int h = Math.Max(100, this.Height - margin * 2);

            pnlLeftContainer.SetBounds(margin, margin, leftWidth, h);

            int rightX = margin + leftWidth + gap;
            pnlRightContainer.SetBounds(rightX, margin, Math.Max(100, this.Width - rightX - margin), h);
        }

        // Підпис + заокруглене поле. Повертає звичайний TextBox.
        private TextBox AddField(string label, int top)
        {
            pnlLeftContainer.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(22, top),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(110, 114, 130)
            });

            Panel wrap = new Panel
            {
                Location = new Point(20, top + 26),
                Size = new Size(320, 42),
                BackColor = fieldBg
            };
            Round(wrap, 10);

            TextBox tb = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 11f),
                BackColor = fieldBg,
                ForeColor = Color.FromArgb(40, 42, 55),
                Location = new Point(14, 9),
                Width = 292
            };
            // підсвітка при фокусі
            tb.Enter += (s, e) => { wrap.BackColor = Color.FromArgb(232, 233, 252); tb.BackColor = wrap.BackColor; };
            tb.Leave += (s, e) => { wrap.BackColor = fieldBg; tb.BackColor = fieldBg; };

            wrap.Controls.Add(tb);
            pnlLeftContainer.Controls.Add(wrap);
            return tb;
        }

        private Button CreateFluentButton(string text, Color bgColor, Color fgColor, int top)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(20, top),
                Size = new Size(320, 44),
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
                g.Clear(Color.White); // колір картки, щоб кути зливалися з нею

                int d = 20; // діаметр заокруглення (радіус 10)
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

        // Єдиний допоміжний метод: заокруглює будь-який контрол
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

        private static Color Shade(Color c, float amount)
        {
            return Color.FromArgb(c.A, (int)(c.R * (1 - amount)), (int)(c.G * (1 - amount)), (int)(c.B * (1 - amount)));
        }

        // ==================== БІЗНЕС-ЛОГІКА ====================

        private void LoadServices()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, title AS [Назва], durationMinutes AS [Тривалість (хв)], price AS [Ціна (грн)] FROM Services";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvServices.DataSource = dt;

                        if (dgvServices.Columns["id"] != null)
                            dgvServices.Columns["id"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження послуг: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string title = txtName.Text.Trim();
            string durationStr = txtDuration.Text.Trim();
            string priceStr = txtPrice.Text.Trim();

            if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(durationStr) || string.IsNullOrEmpty(priceStr))
            {
                MessageBox.Show("Заповніть усі поля!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(durationStr, out int duration) || !decimal.TryParse(priceStr, out decimal price))
            {
                MessageBox.Show("Тривалість має бути числом (хвилини), а ціна — коректним числом!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO Services (title, durationMinutes, price) VALUES (@title, @duration, @price)";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@duration", duration);
                        cmd.Parameters.AddWithValue("@price", price);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Послугу успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearServiceInputs();
                        LoadServices();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvServices.Rows[e.RowIndex];
                DataRowView drv = row.DataBoundItem as DataRowView;
                if (drv != null)
                {
                    selectedServiceId = Convert.ToInt32(drv["id"]);
                    txtName.Text = drv["Назва"].ToString();
                    txtDuration.Text = drv["Тривалість (хв)"].ToString();
                    txtPrice.Text = drv["Ціна (грн)"].ToString();
                }
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == -1)
            {
                MessageBox.Show("Оберіть послугу з таблиці для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txtName.Text.Trim();
            string durationStr = txtDuration.Text.Trim();
            string priceStr = txtPrice.Text.Trim();

            if (!int.TryParse(durationStr, out int duration) || !decimal.TryParse(priceStr, out decimal price))
            {
                MessageBox.Show("Перевірте коректність введених чисел!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE Services SET title = @title, durationMinutes = @duration, price = @price WHERE id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedServiceId);
                        cmd.Parameters.AddWithValue("@title", title);
                        cmd.Parameters.AddWithValue("@duration", duration);
                        cmd.Parameters.AddWithValue("@price", price);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Послугу оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearServiceInputs();
                        LoadServices();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs ec)
        {
            if (selectedServiceId == -1)
            {
                MessageBox.Show("Оберіть послугу для видалення!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Ви впевнені, що хочете видалити цю послугу?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string query = "DELETE FROM Services WHERE id = @id";
                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedServiceId);
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Послугу видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ClearServiceInputs();
                            LoadServices();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ClearServiceInputs()
        {
            txtName.Clear();
            txtDuration.Clear();
            txtPrice.Clear();
            selectedServiceId = -1;
        }
    }
}