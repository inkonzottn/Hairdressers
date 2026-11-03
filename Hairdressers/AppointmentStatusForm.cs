using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hairdressers
{
    public class AppointmentStatusForm : MaterialForm
    {
        private readonly int appointmentId;
        private string client, master, service, status, savedPayment;
        private decimal price;
        private DateTime date;

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color fieldBg = Color.FromArgb(243, 244, 249);

        private bool markDone = true;
        private string payment = "Готівка";
        private Button btnDone, btnCancel, btnCash, btnCard, btnPay, btnDoCancel;
        private Control panelPay;

        // true, якщо статус змінився
        public static bool Open(IWin32Window owner, int appointmentId)
        {
            try
            {
                using (AppointmentStatusForm f = new AppointmentStatusForm(appointmentId))
                    return f.ShowDialog(owner) == DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private AppointmentStatusForm(int appointmentId)
        {
            this.appointmentId = appointmentId;
            LoadAppointment();
            InitializeCustomComponents();
            MaterialSkinManager.Instance.AddFormToManage(this);
            UpdateUi();
        }

        private void LoadAppointment()
        {
            string q = @"SELECT a.date, a.status, c.firstName + ' ' + c.lastName AS client,
                                m.firstName + ' ' + m.lastName AS master, s.title, s.price, p.paymentMethod
                         FROM Appointments a
                         INNER JOIN Clients c ON a.clientId = c.id
                         INNER JOIN Masters m ON a.masterId = m.id
                         INNER JOIN Services s ON a.serviceId = s.id
                         LEFT JOIN Payments p ON p.appointmentId = a.id
                         WHERE a.id = @id";

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlCommand cmd = new SqlCommand(q, conn))
            {
                cmd.Parameters.AddWithValue("@id", appointmentId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) throw new Exception("Запис не знайдено.");
                    date = Convert.ToDateTime(r["date"]);
                    status = r["status"].ToString();
                    client = r["client"].ToString();
                    master = r["master"].ToString();
                    service = r["title"].ToString();
                    price = Convert.ToDecimal(r["price"]);
                    savedPayment = r["paymentMethod"] as string;
                }
            }
        }

        // ==================== ДИЗАЙН ====================

        private void InitializeCustomComponents()
        {
            this.Text = "Статус запису";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Sizable = false;
            this.Size = new Size(460, 640);
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            float scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            Panel root = new Panel { BackColor = Color.FromArgb(244, 245, 250), Padding = new Padding((int)(16 * scale)) };
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24, 18, 24, 18) };
            Round(card, 18);
            root.Controls.Add(card);

            TableLayoutPanel stack = NewStack(DockStyle.Fill);
            card.Controls.Add(stack);

            stack.Controls.Add(new Label
            {
                Text = "Деталі запису",
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Color.FromArgb(30, 32, 40),
                Margin = new Padding(0, 0, 0, 10)
            });

            string current = status + (status == "Виконано" && !string.IsNullOrEmpty(savedPayment) ? "  ·  " + savedPayment : "");
            AddInfo(stack, "Клієнт", client);
            AddInfo(stack, "Майстер", master);
            AddInfo(stack, "Послуга", service + "  ·  " + price.ToString("0.##") + " грн");
            AddInfo(stack, "Дата і час", date.ToString("dd.MM.yyyy  HH:mm"));
            AddInfo(stack, "Поточний статус", current);

            if (status != "Заплановано")
            {
                stack.Controls.Add(MakeLabel("Цей запис уже закрито, статус змінити не можна.", new Padding(2, 8, 0, 0)));
            }
            else
            {
                stack.Controls.Add(MakeLabel("Новий статус", new Padding(2, 6, 0, 6)));
                stack.Controls.Add(BuildToggle(out btnDone, "Виконано", out btnCancel, "Скасовано",
                    () => { markDone = true; UpdateUi(); }, () => { markDone = false; UpdateUi(); }));

                TableLayoutPanel pay = NewStack(DockStyle.Top);
                pay.AutoSize = true;
                pay.Controls.Add(MakeLabel("Спосіб оплати", new Padding(2, 0, 0, 6)));
                pay.Controls.Add(BuildToggle(out btnCash, "Готівка", out btnCard, "Карта",
                    () => { payment = "Готівка"; UpdateUi(); }, () => { payment = "Карта"; UpdateUi(); }));
                pay.Controls.Add(new Label
                {
                    Text = "До сплати: " + price.ToString("0.##") + " грн",
                    AutoSize = true,
                    Font = new Font("Segoe UI Semibold", 12f),
                    ForeColor = accent,
                    Margin = new Padding(2, 0, 0, 12)
                });
                panelPay = pay;
                stack.Controls.Add(pay);

                btnPay = CreateButton("Виставити рахунок", accent, Color.White);
                btnPay.Click += BtnPay_Click;
                stack.Controls.Add(btnPay);

                btnDoCancel = CreateButton("Скасувати запис", Color.FromArgb(254, 238, 238), Color.FromArgb(220, 60, 60));
                btnDoCancel.Click += BtnDoCancel_Click;
                stack.Controls.Add(btnDoCancel);
            }

            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
        }

        private void UpdateUi()
        {
            if (btnDone == null) return;   // запис закрито

            btnDone.Tag = markDone; btnCancel.Tag = !markDone;
            btnCash.Tag = payment == "Готівка"; btnCard.Tag = payment == "Карта";
            btnDone.Invalidate(); btnCancel.Invalidate(); btnCash.Invalidate(); btnCard.Invalidate();

            panelPay.Visible = markDone;
            btnPay.Visible = markDone;
            btnDoCancel.Visible = !markDone;
        }

        private TableLayoutPanel NewStack(DockStyle dock)
        {
            TableLayoutPanel t = new TableLayoutPanel { Dock = dock, ColumnCount = 1, BackColor = Color.White, Margin = new Padding(0) };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            return t;
        }

        private void AddInfo(TableLayoutPanel stack, string caption, string value)
        {
            stack.Controls.Add(MakeLabel(caption, new Padding(2, 0, 0, 0)));
            stack.Controls.Add(new Label
            {
                Text = value,
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 11f),
                ForeColor = Color.FromArgb(40, 42, 55),
                Margin = new Padding(2, 0, 0, 8)
            });
        }

        private Label MakeLabel(string text, Padding margin)
        {
            return new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(110, 114, 130), Margin = margin };
        }

        // Перемикач із двох кнопок: активна фіолетова
        private Panel BuildToggle(out Button a, string textA, out Button b, string textB, Action onA, Action onB)
        {
            Panel toggle = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = fieldBg, Padding = new Padding(4), Margin = new Padding(0, 0, 0, 12) };
            Round(toggle, 14);
            TableLayoutPanel row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = fieldBg };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            a = CreateToggleButton(textA);
            b = CreateToggleButton(textB);
            a.Click += (s, e) => onA();
            b.Click += (s, e) => onB();
            row.Controls.Add(a, 0, 0);
            row.Controls.Add(b, 1, 0);
            toggle.Controls.Add(row);
            return toggle;
        }

        private Button CreateToggleButton(string text)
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
                    using (SolidBrush br = new SolidBrush(accent))
                        e.Graphics.FillPath(br, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                    active ? Color.White : Color.FromArgb(90, 94, 112),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
        }

        private Button CreateButton(string text, Color bgColor, Color fgColor)
        {
            Button btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 44,
                Margin = new Padding(0, 0, 0, 8),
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
            btn.EnabledChanged += (s, e) => btn.Invalidate();

            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.Clear(Color.White);
                Color back = btn.Enabled ? bgColor : Color.FromArgb(240, 241, 245);
                Color fore = btn.Enabled ? fgColor : Color.FromArgb(170, 174, 188);
                using (GraphicsPath p = RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
                using (SolidBrush b = new SolidBrush(back))
                    e.Graphics.FillPath(b, p);
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, fore,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            return btn;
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

        // ==================== ЛОГІКА ====================

        // Імітація оплати: терміналу немає, тож просто чекаємо кілька секунд
        private async void BtnPay_Click(object sender, EventArgs e)
        {
            string oldText = btnPay.Text;
            btnPay.Text = payment == "Карта" ? "Очікування терміналу…" : "Обробка оплати…";
            SetBusy(true);

            try
            {
                await Task.Delay(2500);

                // статус і платіж зберігаються разом
                string sql = @"SET XACT_ABORT ON;
                               BEGIN TRAN;
                               UPDATE Appointments SET status = N'Виконано' WHERE id = @id;
                               INSERT INTO Payments (appointmentId, price, date, paymentMethod) VALUES (@id, @price, @date, @pm);
                               COMMIT;";
                using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", appointmentId);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@pm", payment);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Оплату " + price.ToString("0.##") + " грн (" + payment.ToLower() + ") успішно проведено.\nЗапис виконано.",
                    "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnPay.Text = oldText;
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            btnPay.Enabled = btnCash.Enabled = btnCard.Enabled = btnDone.Enabled = btnCancel.Enabled = !busy;
        }

        private void BtnDoCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Скасувати цей запис?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
                using (SqlCommand cmd = new SqlCommand("UPDATE Appointments SET status = N'Скасовано' WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", appointmentId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}