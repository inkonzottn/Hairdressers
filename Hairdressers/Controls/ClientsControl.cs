using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ClientsControl : UserControl
    {
        private int selectedClientId = -1;

        public ClientsControl()
        {
            InitializeComponent();
            ApplyStyle();
            LoadClients();
        }

        // СТИЛЬ

        private void ApplyStyle()
        {
            UiStyle.SkinCard(pnlLeftContainer);
            UiStyle.SkinCard(pnlRightContainer);

            foreach (Label l in new[] { lblFirst, lblLast, lblPhone })
                UiStyle.SkinCaption(l);

            UiStyle.SkinWrap(wrapSearch, txtSearchClient);
            UiStyle.SkinWrap(wrapFirst, txtClientFirstName);
            UiStyle.SkinWrap(wrapLast, txtClientLastName);
            UiStyle.SkinWrap(wrapPhone, txtClientPhoneNumber);

            UiStyle.SkinSoft(btnSearchClient);
            UiStyle.SkinPrimary(btnAddClient);
            UiStyle.SkinSoft(btnUpdateClient);
            UiStyle.SkinNeutral(btnViewAppointments);
            UiStyle.SkinDanger(btnDeleteClient);
            UiStyle.SkinSuccess(btnCreateAppointment);

            UiStyle.SkinGrid(dgvClients);
            UiStyle.SplitCards(this, pnlLeftContainer, pnlRightContainer);
        }

        // ОБРОБНИКИ

        private void txtSearchClient_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearchClient_Click(sender, e);
            }
        }

        private void dgvClients_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvClients.ClearSelection();
            dgvClients.CurrentCell = null;
        }

        // ЛОГІКА

        private SqlConnection GetConnection()
        {
            return new SqlConnection(Db.ConnectionString);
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