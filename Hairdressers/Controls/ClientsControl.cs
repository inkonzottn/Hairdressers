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
        private Panel pnlLeftContainer, pnlRightContainer;
        private TextBox txtSearchClient, txtClientFirstName, txtClientLastName;
        private MaskedTextBox txtClientPhoneNumber;
        private DataGridView dgvClients;
        private Button btnSearchClient, btnAddClient, btnUpdateClient, btnDeleteClient, btnCreateAppointment;

        public ClientsControl()
        {
            InitializeComponent();
            InitializeCustomLayout();
            LoadClients();
        }

        private void InitializeCustomLayout()
        {
            pnlLeftContainer = UiStyle.Card();
            TableLayoutPanel stack = UiStyle.Stack(pnlLeftContainer);
            stack.Controls.Add(UiStyle.Title("Клієнти"));

            txtSearchClient = new TextBox();
            btnSearchClient = UiStyle.Soft("Пошук");
            btnSearchClient.Click += btnSearchClient_Click;
            txtSearchClient.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearchClient_Click(s, e); }
            };
            UiStyle.SearchRow(stack, txtSearchClient, btnSearchClient);

            txtClientFirstName = UiStyle.Field(stack, "Ім'я", new TextBox());
            txtClientFirstName.KeyPress += OnlyLetters_KeyPress;
            txtClientLastName = UiStyle.Field(stack, "Прізвище", new TextBox());
            txtClientLastName.KeyPress += OnlyLetters_KeyPress;
            txtClientPhoneNumber = UiStyle.Field(stack, "Телефон", new MaskedTextBox { Mask = "+38 (000) 000-00-00" }, 18);

            btnAddClient = UiStyle.Primary("Додати");
            btnAddClient.Click += btnAddClient_Click;
            UiStyle.FullButton(stack, btnAddClient);

            btnUpdateClient = UiStyle.Soft("Редагувати");
            btnUpdateClient.Click += btnUpdateClient_Click;
            UiStyle.FullButton(stack, btnUpdateClient);

            btnDeleteClient = UiStyle.Danger("Видалити");
            btnDeleteClient.Click += btnDeleteClient_Click;
            btnCreateAppointment = UiStyle.Success("Запис");
            btnCreateAppointment.Click += btnCreateAppointment_Click;
            UiStyle.ButtonRow(stack, btnDeleteClient, btnCreateAppointment, 0);

            dgvClients = UiStyle.Grid();
            dgvClients.CellClick += dgvClients_CellClick;
            pnlRightContainer = UiStyle.GridCard("Список клієнтів", dgvClients);

            UiStyle.SplitCards(this, pnlLeftContainer, pnlRightContainer);
        }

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