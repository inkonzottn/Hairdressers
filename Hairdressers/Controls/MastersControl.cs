using HairdressersApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class MastersControl : UserControl
    {
        private int selectedMasterId = -1;
        private int selectedUserId = -1;

        private SqlConnection GetConnection()
        {
            return new SqlConnection(Db.ConnectionString);
        }

        public MastersControl()
        {
            InitializeComponent();
            ApplyStyle();
        }

        // Стилі з UiStyle (працює і в дизайнері, БД тут не чіпаємо)
        private void ApplyStyle()
        {
            UiStyle.SkinCard(pnlLeftContainer);
            UiStyle.SkinCard(pnlRightContainer);

            // підписи
            foreach (Label l in new[] { lblFirstName, lblLastName, lblSpec, lblLogin, lblPassword, lblServices })
                UiStyle.SkinCaption(l);

            // поля
            UiStyle.SkinWrap(wrapSearch, txtSearchMaster);
            UiStyle.SkinWrap(wrapFirstName, txtMasterFirstName);
            UiStyle.SkinWrap(wrapLastName, txtMasterLastName);
            UiStyle.SkinWrap(wrapSpec, cmbMasterSpecialization);
            UiStyle.SkinWrap(wrapLogin, txtMasterLogin);
            UiStyle.SkinWrap(wrapPassword, txtMasterPassword);

            // список послуг
            listWrap.BackColor = UiStyle.FieldBg;
            UiStyle.Round(listWrap, 10);
            clbMasterServices.BackColor = UiStyle.FieldBg;
            clbMasterServices.ForeColor = UiStyle.TextMain;

            // кнопки
            UiStyle.SkinButton(btnSearchMaster, UiStyle.AccentSoft, UiStyle.Accent);
            UiStyle.SkinButton(btnAddMaster, UiStyle.Accent, Color.White);
            UiStyle.SkinButton(btnUpdateMaster, UiStyle.AccentSoft, UiStyle.Accent);
            UiStyle.SkinButton(btnDeleteMaster, UiStyle.DangerBg, UiStyle.DangerFg);
            UiStyle.SkinButton(btnSchedule, UiStyle.SuccessBg, UiStyle.SuccessFg);

            // таблиця
            UiStyle.SkinGrid(dgvMasters);
        }

        // Завантаження даних лише в роботі програми, не в дизайнері
        private void MastersControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            InitSpecializations();
            InitServices();
            LoadMasters();
        }

        // Викликати при поверненні на вкладку, щоб підтягнути нові послуги
        public void RefreshServices()
        {
            InitServices();
        }

        private void txtSearchMaster_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearchMaster_Click(sender, e);
            }
        }

        // ==================== БІЗНЕС-ЛОГІКА (без змін) ====================

        // ==================== БІЗНЕС-ЛОГІКА (без змін) ====================

        //private SqlConnection GetConnection()
        //{
        //    return new SqlConnection(connectionString);
        //}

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
            cmbMasterSpecialization.Items.AddRange(SpecializationExtensions.AllTexts());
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