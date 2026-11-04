using HairdressersApp;
using MaterialSkin.Controls;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class LoginForm : MaterialForm
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";
        private bool isStaffMode = true;

        public LoginForm()
        {
            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplySkin();
            UpdateMode();
        }

        // СТИЛЬ

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlCard);

            lblSubtitle.Font = new Font("Segoe UI", 9.5f);

            pnlToggle.BackColor = UiStyle.FieldBg;
            UiStyle.Round(pnlToggle, 14);
            UiStyle.SkinNav(btnModeStaff, UiStyle.FieldBg);
            UiStyle.SkinNav(btnModeClient, UiStyle.FieldBg);

            UiStyle.SkinCaption(lblStaffLogin);
            UiStyle.SkinCaption(lblStaffPassword);
            UiStyle.SkinCaption(lblClientPhone);
            UiStyle.SkinCaption(lblClientFirstName);
            UiStyle.SkinCaption(lblClientLastName);

            UiStyle.SkinWrap(wrapStaffLogin, txtStaffLogin);
            UiStyle.SkinWrap(wrapStaffPassword, txtStaffPassword);
            UiStyle.SkinWrap(wrapClientPhone, txtClientPhone);
            UiStyle.SkinWrap(wrapClientFirstName, txtClientFirstName);
            UiStyle.SkinWrap(wrapClientLastName, txtClientLastName);

            UiStyle.SkinButton(btnLogin, UiStyle.Accent, Color.White);
        }

        // Перемикання режиму
        private void UpdateMode()
        {
            lblTitle.Text = isStaffMode ? "Вхід для Персоналу" : "Вхід / Реєстрація клієнта";
            panelStaff.Visible = isStaffMode;
            panelClient.Visible = !isStaffMode;

            btnModeStaff.Tag = isStaffMode;
            btnModeClient.Tag = !isStaffMode;
            btnModeStaff.Invalidate();
            btnModeClient.Invalidate();

            btnLogin.Text = isStaffMode ? "Увійти" : "Увійти / Зареєструватися";
            Panel visible = isStaffMode ? panelStaff : panelClient;
            btnLogin.Top = visible.Bottom + 16;
            btnLogin.Invalidate();
        }

        private void OnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '\'')
                e.Handled = true;
        }

        // ЛОГІКА

        private void btnModeClient_Click(object sender, EventArgs e)
        {
            isStaffMode = false;
            UpdateMode();
        }

        private void btnModeStaff_Click(object sender, EventArgs e)
        {
            isStaffMode = true;
            UpdateMode();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (isStaffMode)
                LoginStaff();
            else
                LoginOrRegisterClient();
        }

        private void LoginStaff()
        {
            string login = txtStaffLogin.Text.Trim();
            string password = txtStaffPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Будь ласка, заповніть усі поля!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = HashPassword(password);

            using (SqlConnection connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    string query = @"
                        SELECT u.roleId, m.id AS masterId, m.firstName, m.lastName 
                        FROM Users u 
                        LEFT JOIN Masters m ON u.id = m.userId
                        WHERE u.login = @login AND u.passwordHash = @passwordHash";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@passwordHash", passwordHash);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int roleId = Convert.ToInt32(reader["roleId"]);
                                MessageBox.Show("Успішний вхід!", "Вітаємо", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                txtStaffLogin.Clear();
                                txtStaffPassword.Clear();

                                if (roleId == 1)
                                {
                                    LoadClientMainForm(0, "Admin", "Admin");
                                }
                                else if (roleId == 2)
                                {
                                    int masterId = reader["masterId"] != DBNull.Value ? Convert.ToInt32(reader["masterId"]) : 0;
                                    string firstName = reader["firstName"] != DBNull.Value ? reader["firstName"].ToString() : "Майстер";
                                    string lastName = reader["lastName"] != DBNull.Value ? reader["lastName"].ToString() : "";
                                    string masterFullName = $"{firstName} {lastName}".Trim();

                                    LoadClientMainForm(masterId, masterFullName, "Master");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Невірний логін або пароль!", "Помилка входу", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка підключення до БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoginOrRegisterClient()
        {
            string phone = txtClientPhone.Text.Trim();
            string lastName = txtClientLastName.Text.Trim();
            string firstName = txtClientFirstName.Text.Trim();

            if (!txtClientPhone.MaskCompleted || string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName))
            {
                MessageBox.Show("Будь ласка, заповніть номер телефону (повністю), ім'я та прізвище!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection connection = GetConnection())
            {
                try
                {
                    connection.Open();
                    string checkQuery = "SELECT id, firstName, lastName FROM Clients WHERE phoneNumber = @phone";
                    using (SqlCommand cmd = new SqlCommand(checkQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@phone", phone);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            string roleName = "Client";
                            if (reader.Read())
                            {
                                // клієнт існує
                                string dbLastName = reader["lastName"].ToString();
                                string dbFirstName = reader["firstName"].ToString();
                                int clientId = Convert.ToInt32(reader["id"]);

                                bool isLastNameMatch = dbLastName.Equals(lastName, StringComparison.OrdinalIgnoreCase);
                                bool isFirstNameMatch = dbFirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase);

                                if (isLastNameMatch && isFirstNameMatch)
                                {
                                    MessageBox.Show($"Вітаємо з поверненням, {dbFirstName}!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    this.Hide();
                                    LoadClientMainForm(clientId, dbFirstName, roleName);
                                }
                                else
                                {
                                    MessageBox.Show("Введені дані не збігаються з власником цього номера телефону!", "Помилка безпеки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                // клієнта немає
                                reader.Close();

                                string insertQuery = @"INSERT INTO Clients (firstName, lastName, phoneNumber) VALUES (@firstName, @lastName, @phone);
                                                       SELECT CAST(SCOPE_IDENTITY() AS INT);";
                                using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                                {
                                    insertCmd.Parameters.AddWithValue("@firstName", firstName);
                                    insertCmd.Parameters.AddWithValue("@lastName", lastName);
                                    insertCmd.Parameters.AddWithValue("@phone", phone);

                                    object newIdObj = insertCmd.ExecuteScalar();
                                    int clientId = (newIdObj != null && newIdObj != DBNull.Value) ? Convert.ToInt32(newIdObj) : 0;

                                    MessageBox.Show("Реєстрація успішна! Ласкаво просимо.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    this.Hide();
                                    LoadClientMainForm(clientId, firstName, roleName);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка бази даних: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                    builder.Append(bytes[i].ToString("x2"));
                return builder.ToString();
            }
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        private void LoadClientMainForm(int id, string name, string role)
        {
            Form targetForm = null;

            switch (role)
            {
                case "Client":
                    targetForm = new ClientMainForm(id, name);
                    break;
                case "Master":
                    targetForm = new MasterMainForm(id, name);
                    break;
                case "Admin":
                    targetForm = new AdminMainForm();
                    break;
            }

            if (targetForm != null)
            {
                targetForm.FormClosed += (s, args) =>
                {
                    txtStaffPassword.Clear();
                    txtClientPhone.Clear();
                    txtClientFirstName.Clear();
                    txtClientLastName.Clear();
                    this.Show();
                };

                targetForm.Show();
                this.Hide();
            }
        }
    }
}