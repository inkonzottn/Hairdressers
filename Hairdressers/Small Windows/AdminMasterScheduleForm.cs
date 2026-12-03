using Hairdressers;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class AdminMasterScheduleForm : MaterialForm
    {
        private int masterId;
        private string masterName;
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        private bool loading = false;

        public AdminMasterScheduleForm(int masterId, string masterName)
        {
            this.masterId = masterId;
            this.masterName = masterName;

            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplySkin();

            calendar.DateSelected += (s, e) => LoadDataForSelectedDate();
            lblMasterName.Text = masterName;
            LoadDataForSelectedDate();
        }

        // СТИЛЬ

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlLeft);
            UiStyle.SkinCard(pnlRight);

            UiStyle.SkinTitle(lblMasterName);
            UiStyle.SkinTitle(lblSelectedDate);
            UiStyle.SkinCaption(lblSubtitle);
            UiStyle.SkinCaption(lblStart);
            UiStyle.SkinCaption(lblEnd);

            calendar.Accent = UiStyle.Accent;

            UiStyle.SkinWrap(wrapStart, txtStart, 44);
            UiStyle.SkinWrap(wrapEnd, txtEnd, 44);

            UiStyle.SkinPrimary(btnSaveDay);
            UiStyle.SkinSuccess(btnGenerateMonth);

            UiStyle.SkinGrid(dgvAppointments);
        }

        private void AdminMasterScheduleForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }

        private void chkIsWorking_CheckedChanged(object sender, EventArgs e)
        {
            ToggleTimeInputs(chkIsWorking.Checked);
            MarkDirty();
        }

        private void txtTime_TextChanged(object sender, EventArgs e)
        {
            MarkDirty();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvAppointments.Rows[e.RowIndex].Cells["id"].Value);
            if (AppointmentStatusForm.Open(this, id)) LoadDataForSelectedDate();
        }

        private void SetTime(MaskedTextBox tb, TimeSpan t)
        {
            tb.Text = t.ToString(@"hh\:mm");
        }

        private bool TryGetTime(MaskedTextBox tb, out TimeSpan t)
        {
            return TimeSpan.TryParse(tb.Text, out t) && t.TotalHours < 24;
        }

        private void MarkDirty()
        {
            if (!loading && btnSaveDay != null) btnSaveDay.Enabled = true;
        }

        // ЛОГІКА

        private void ToggleTimeInputs(bool enable)
        {
            txtStart.Enabled = enable;
            txtEnd.Enabled = enable;
        }

        private void LoadDataForSelectedDate()
        {
            DateTime selectedDate = calendar.SelectionStart.Date;
            lblSelectedDate.Text = $"Записи на {selectedDate:dd.MM.yyyy}";

            loading = true;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Графік майстра на день
                    string scheduleQuery = "SELECT startTime, endTime, isWorking FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate";
                    using (SqlCommand cmd = new SqlCommand(scheduleQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@mId", masterId);
                        cmd.Parameters.AddWithValue("@wDate", selectedDate);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                bool isWorking = Convert.ToBoolean(reader["isWorking"]);
                                chkIsWorking.Checked = isWorking;
                                ToggleTimeInputs(isWorking);

                                if (reader["startTime"] != DBNull.Value)
                                    SetTime(txtStart, (TimeSpan)reader["startTime"]);
                                if (reader["endTime"] != DBNull.Value)
                                    SetTime(txtEnd, (TimeSpan)reader["endTime"]);
                            }
                            else
                            {
                                chkIsWorking.Checked = false;
                                ToggleTimeInputs(false);
                                SetTime(txtStart, new TimeSpan(9, 0, 0));
                                SetTime(txtEnd, new TimeSpan(18, 0, 0));
                            }
                        }
                    }

                    // Записи клієнтів на цей день
                    string appQuery = @"SELECT a.id AS [id], a.date AS [Час], c.firstName + ' ' + c.lastName AS [Клієнт], s.title AS [Послуга]
                                       FROM Appointments a
                                       INNER JOIN Clients c ON a.clientId = c.id
                                       INNER JOIN Services s ON a.serviceId = s.id
                                       WHERE a.masterId = @mId AND CAST(a.date AS DATE) = @wDate AND a.status <> N'Скасовано'
                                       ORDER BY a.date";

                    using (SqlCommand cmdApp = new SqlCommand(appQuery, conn))
                    {
                        cmdApp.Parameters.AddWithValue("@mId", masterId);
                        cmdApp.Parameters.AddWithValue("@wDate", selectedDate);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmdApp))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvAppointments.DataSource = dt;

                            if (dgvAppointments.Columns["Час"] != null)
                            {
                                dgvAppointments.Columns["Час"].FillWeight = 20;
                                dgvAppointments.Columns["Клієнт"].FillWeight = 35;
                                dgvAppointments.Columns["Послуга"].FillWeight = 45;
                                dgvAppointments.Columns["Час"].DefaultCellStyle.Format = "HH:mm";
                            }

                            if (dgvAppointments.Columns["id"] != null)
                                dgvAppointments.Columns["id"].Visible = false;

                            lblEmpty.Visible = dt.Rows.Count == 0;
                        }
                    }
                }
            }
            finally
            {
                loading = false;
                btnSaveDay.Enabled = false;
            }
        }

        private void BtnSaveDay_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = calendar.SelectionStart.Date;

            TimeSpan startT = TimeSpan.Zero, endT = TimeSpan.Zero;
            if (chkIsWorking.Checked)
            {
                if (!TryGetTime(txtStart, out startT) || !TryGetTime(txtEnd, out endT) || endT <= startT)
                {
                    MessageBox.Show("Вкажіть коректний час (початок має бути раніше за кінець).", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    IF EXISTS (SELECT 1 FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate)
                        UPDATE MasterSchedules SET startTime = @start, endTime = @end, isWorking = @isWorking 
                        WHERE masterId = @mId AND workDate = @wDate
                    ELSE
                        INSERT INTO MasterSchedules (masterId, workDate, startTime, endTime, isWorking)
                        VALUES (@mId, @wDate, @start, @end, @isWorking)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@mId", masterId);
                    cmd.Parameters.AddWithValue("@wDate", selectedDate);
                    cmd.Parameters.AddWithValue("@start", chkIsWorking.Checked ? startT : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@end", chkIsWorking.Checked ? endT : (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@isWorking", chkIsWorking.Checked);

                    cmd.ExecuteNonQuery();
                    btnSaveDay.Enabled = false;
                    MessageBox.Show("Графік на день успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnGenerateMonth_Click(object sender, EventArgs e)
        {
            DateTime firstDayOfSelectedMonth = new DateTime(calendar.SelectionStart.Year, calendar.SelectionStart.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(firstDayOfSelectedMonth.Year, firstDayOfSelectedMonth.Month);

            DialogResult confirm = MessageBox.Show($"Згенерувати стандартний графік (Пн-Пт 9:00-18:00) на {firstDayOfSelectedMonth:MMMM yyyy}?",
                "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        for (int day = 1; day <= daysInMonth; day++)
                        {
                            DateTime currentDate = new DateTime(firstDayOfSelectedMonth.Year, firstDayOfSelectedMonth.Month, day);
                            bool isWeekend = (currentDate.DayOfWeek == DayOfWeek.Saturday || currentDate.DayOfWeek == DayOfWeek.Sunday);

                            string query = @"
                                IF EXISTS (SELECT 1 FROM MasterSchedules WHERE masterId = @mId AND workDate = @wDate)
                                    UPDATE MasterSchedules SET startTime = @start, endTime = @end, isWorking = @isWorking 
                                    WHERE masterId = @mId AND workDate = @wDate
                                ELSE
                                    INSERT INTO MasterSchedules (masterId, workDate, startTime, endTime, isWorking)
                                    VALUES (@mId, @wDate, @start, @end, @isWorking)";

                            using (SqlCommand cmd = new SqlCommand(query, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@mId", masterId);
                                cmd.Parameters.AddWithValue("@wDate", currentDate);
                                cmd.Parameters.AddWithValue("@start", isWeekend ? (object)DBNull.Value : new TimeSpan(9, 0, 0));
                                cmd.Parameters.AddWithValue("@end", isWeekend ? (object)DBNull.Value : new TimeSpan(18, 0, 0));
                                cmd.Parameters.AddWithValue("@isWorking", !isWeekend);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                        MessageBox.Show("Графік на місяць успішно згенеровано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDataForSelectedDate();
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();
                        MessageBox.Show("Помилка при генерації: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}