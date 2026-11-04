using MaterialSkin.Controls;
using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ProfileForm : MaterialForm
    {
        private readonly int clientId;

        public string FirstName { get; private set; }

        public ProfileForm(int clientId)
        {
            this.clientId = clientId;
            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplySkin();
            LoadProfile();
        }

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlCard);
            foreach (Label l in new[] { lblFirstName, lblLastName, lblPhone })
                UiStyle.SkinCaption(l);

            UiStyle.SkinWrap(wrapFirstName, txtFirstName);
            UiStyle.SkinWrap(wrapLastName, txtLastName);
            UiStyle.SkinWrap(wrapPhone, txtPhone);
            UiStyle.SkinButton(btnSave, UiStyle.Accent, Color.White);

            txtFirstName.KeyPress += OnlyLetters_KeyPress;
            txtLastName.KeyPress += OnlyLetters_KeyPress;
            btnSave.Click += BtnSave_Click;
        }

        private void LoadProfile()
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT firstName, lastName, phoneNumber FROM Clients WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", clientId);
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return;
                    txtFirstName.Text = r["firstName"].ToString();
                    txtLastName.Text = r["lastName"].ToString();
                    txtPhone.Text = r["phoneNumber"].ToString();
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string fName = txtFirstName.Text.Trim();
            string lName = txtLastName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (fName == "" || lName == "" || !txtPhone.MaskCompleted)
            {
                MessageBox.Show("Будь ласка, заповніть усі поля (телефон повністю)!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Clients SET firstName = @fName, lastName = @lName, phoneNumber = @phone WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@fName", fName);
                    cmd.Parameters.AddWithValue("@lName", lName);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@id", clientId);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FirstName = fName;
            MessageBox.Show("Профіль успішно оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void OnlyLetters_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }
    }
}