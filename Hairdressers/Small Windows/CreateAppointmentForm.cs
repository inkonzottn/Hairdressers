using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace Hairdressers
{
    public partial class CreateAppointmentForm : MaterialForm
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";
        private int clientId;

        private int selectedServiceId = -1;
        private int selectedMasterId = -1;
        private int serviceDuration = 0;
        private bool isAdminMode;

        public CreateAppointmentForm(int clientId, bool isAdmin = false)
        {
            this.clientId = clientId;
            this.isAdminMode = isAdmin;

            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplySkin();

            dtpDate.MinDate = DateTime.Today;
            LoadServices();

            this.Shown += (s, e) => this.ActiveControl = btnBook; 
        }

        // СТИЛЬ
        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlCard);

            UiStyle.SkinCaption(lblService);
            UiStyle.SkinCaption(lblDate);
            UiStyle.SkinCaption(lblMasters);
            UiStyle.SkinCaption(lblSlots);

            UiStyle.SkinWrap(wrapService, cmbServices);
            UiStyle.SkinWrap(wrapDate, dtpDate);

            wrapMasters.BackColor = UiStyle.FieldBg;
            UiStyle.Round(wrapMasters, 10);
            pnlMasters.BackColor = UiStyle.FieldBg;

            wrapSlots.BackColor = UiStyle.FieldBg;
            UiStyle.Round(wrapSlots, 10);
            lstAvailableSlots.BackColor = UiStyle.FieldBg;

            UiStyle.SkinButton(btnBook, UiStyle.Accent, Color.White);
        }

        // ЛОГІКА

        private void CreateAppointmentForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateMastersAndSlots();
        }

        private void lstAvailableSlots_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush b = new SolidBrush(sel ? UiStyle.Accent : UiStyle.FieldBg))
                e.Graphics.FillRectangle(b, e.Bounds);
            TextRenderer.DrawText(e.Graphics, lstAvailableSlots.Items[e.Index].ToString(), lstAvailableSlots.Font,
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height),
                sel ? Color.White : UiStyle.TextMain, TextFormatFlags.VerticalCenter);
        }

        private void LoadServices()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, title, price, durationMinutes FROM Services";
                using (SqlCommand cmd = new SqlCommand(query, conn))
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
                                BackColor = UiStyle.FieldBg,
                                ForeColor = UiStyle.TextMain,
                                Margin = new Padding(10, 10, 10, 10)
                            };
                            rb.CheckedChanged += MasterRadioButton_CheckedChanged;
                            pnlMasters.Controls.Add(rb);
                        }

                        if (!hasMasters)
                        {
                            Label lblNo = new Label
                            {
                                Text = "Немає вільних майстрів на цей день.",
                                AutoSize = true,
                                Padding = new Padding(5),
                                BackColor = UiStyle.FieldBg,
                                ForeColor = UiStyle.TextMuted
                            };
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

                // Робочий час майстра на цей день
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

                if (!isWorking) return availableSlots;

                // Існуючі записи майстра разом із тривалістю послуг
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

                            TimeSpan appEndWithBuffer = appStart.Add(TimeSpan.FromMinutes(duration + 15));
                            busyIntervals.Add((appStart, appEndWithBuffer));
                        }
                    }
                }

                // Слоти з кроком 10 хв
                TimeSpan step = TimeSpan.FromMinutes(10);
                TimeSpan serviceLength = TimeSpan.FromMinutes(serviceDurationMinutes);
                TimeSpan bufferTime = TimeSpan.FromMinutes(15);

                TimeSpan earliest = TimeSpan.Zero;
                if (date.Date == DateTime.Today)
                {
                    TimeSpan now = DateTime.Now.TimeOfDay;
                    double steps = Math.Ceiling(now.TotalMinutes / step.TotalMinutes);
                    earliest = TimeSpan.FromMinutes(steps * step.TotalMinutes);
                }

                for (TimeSpan current = workStart; current.Add(serviceLength) <= workEnd; current = current.Add(step))
                {
                    if (current < earliest) continue;

                    TimeSpan potentialEnd = current.Add(serviceLength);
                    bool isConflict = false;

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