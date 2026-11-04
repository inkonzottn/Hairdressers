using MaterialSkin.Controls;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class AppointmentStatusForm : MaterialForm
    {
        private readonly int appointmentId;
        private string client, master, service, status, savedPayment;
        private decimal price;
        private DateTime date;

        private bool markDone = true;
        private string payment = "Готівка";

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
            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplySkin();
            FillInfo();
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

        // СТИЛІ

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlCard);
            UiStyle.SkinTitle(lblTitle);

            UiStyle.SkinCaption(lblClientCap);
            UiStyle.SkinCaption(lblMasterCap);
            UiStyle.SkinCaption(lblServiceCap);
            UiStyle.SkinCaption(lblDateCap);
            UiStyle.SkinCaption(lblStatusCap);
            UiStyle.SkinCaption(lblClosed);
            UiStyle.SkinCaption(lblNewStatus);
            UiStyle.SkinCaption(lblPayMethod);

            UiStyle.SkinValue(lblClientVal);
            UiStyle.SkinValue(lblMasterVal);
            UiStyle.SkinValue(lblServiceVal);
            UiStyle.SkinValue(lblDateVal);
            UiStyle.SkinValue(lblStatusVal);

            UiStyle.SkinToggle(pnlToggleStatus, btnDone, btnCancel);
            UiStyle.SkinToggle(pnlTogglePay, btnCash, btnCard);

            UiStyle.SkinPrimary(btnPay);
            UiStyle.SkinDanger(btnDoCancel);
        }

        private void FillInfo()
        {
            string current = status + (status == "Виконано" && !string.IsNullOrEmpty(savedPayment) ? "  ·  " + savedPayment : "");
            lblClientVal.Text = client;
            lblMasterVal.Text = master;
            lblServiceVal.Text = service + "  ·  " + price.ToString("0.##") + " грн";
            lblDateVal.Text = date.ToString("dd.MM.yyyy  HH:mm");
            lblStatusVal.Text = current;
            lblToPay.Text = "До сплати: " + price.ToString("0.##") + " грн";

            bool open = status == "Заплановано";
            panelEdit.Visible = open;
            lblClosed.Visible = !open;
        }

        private void UpdateUi()
        {
            if (status != "Заплановано") return;

            btnDone.Tag = markDone; btnCancel.Tag = !markDone;
            btnCash.Tag = payment == "Готівка"; btnCard.Tag = payment == "Карта";
            btnDone.Invalidate(); btnCancel.Invalidate(); btnCash.Invalidate(); btnCard.Invalidate();

            panelPay.Visible = markDone;
            btnPay.Visible = markDone;
            btnDoCancel.Visible = !markDone;

            btnPay.Top = panelPay.Bottom + 12;
            btnDoCancel.Top = pnlToggleStatus.Bottom + 12;
        }

        private void AppointmentStatusForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }

        private void btnDone_Click(object sender, EventArgs e) { markDone = true; UpdateUi(); }
        private void btnCancel_Click(object sender, EventArgs e) { markDone = false; UpdateUi(); }
        private void btnCash_Click(object sender, EventArgs e) { payment = "Готівка"; UpdateUi(); }
        private void btnCard_Click(object sender, EventArgs e) { payment = "Карта"; UpdateUi(); }

        // ЛОГІКА

        // імітація оплати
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