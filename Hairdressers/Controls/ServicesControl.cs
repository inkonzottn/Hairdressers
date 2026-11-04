using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ServicesControl : UserControl
    {
        private int selectedServiceId = -1;

        public ServicesControl()
        {
            InitializeComponent();
            ApplySkin();
            LoadServices();

            this.VisibleChanged += (s, e) =>
            {
                if (Visible) BeginInvoke(new Action(ClearFocusAndSelection));
            };
        }

        // ДИЗАЙН

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlLeft);
            UiStyle.SkinCard(pnlRight);

            foreach (Label l in new[] { lblName, lblDuration, lblPrice })
                UiStyle.SkinCaption(l);

            UiStyle.SkinWrap(wrapName, txtName);
            UiStyle.SkinWrap(wrapDuration, txtDuration);
            UiStyle.SkinWrap(wrapPrice, txtPrice);

            UiStyle.SkinPrimary(btnAdd);
            UiStyle.SkinSoft(btnUpdate);
            UiStyle.SkinDanger(btnDelete);

            UiStyle.SkinGrid(dgvServices);
            UiStyle.SplitCards(this, pnlLeft, pnlRight);

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            dgvServices.CellClick += DgvServices_CellClick;
            dgvServices.DataBindingComplete += (s, e) => ClearGridSelection();
        }

        private void ClearGridSelection()
        {
            dgvServices.CurrentCell = null;
            dgvServices.ClearSelection();
        }

        private void ClearFocusAndSelection()
        {
            this.ActiveControl = null;
            ClearGridSelection();
        }

        // ЛОГІКА

        private void LoadServices()
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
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
                        if (dgvServices.Columns["Ціна (грн)"] != null)
                            dgvServices.Columns["Ціна (грн)"].DefaultCellStyle.Format = "0.##";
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

            using (SqlConnection connection = new SqlConnection(Db.ConnectionString))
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
                    }
                    MessageBox.Show("Послугу успішно додано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearServiceInputs();
                    LoadServices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DgvServices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRowView drv = dgvServices.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;

            selectedServiceId = Convert.ToInt32(drv["id"]);
            txtName.Text = drv["Назва"].ToString();
            txtDuration.Text = drv["Тривалість (хв)"].ToString();
            txtPrice.Text = Convert.ToDecimal(drv["Ціна (грн)"]).ToString("0.##");
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedServiceId == -1)
            {
                MessageBox.Show("Оберіть послугу з таблиці для редагування!", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txtName.Text.Trim();
            if (!int.TryParse(txtDuration.Text.Trim(), out int duration) || !decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Перевірте коректність введених чисел!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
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
                    }
                    MessageBox.Show("Послугу оновлено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearServiceInputs();
                    LoadServices();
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

            if (MessageBox.Show("Ви впевнені, що хочете видалити цю послугу?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection connection = new SqlConnection(Db.ConnectionString))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Services WHERE id = @id", connection))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedServiceId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Послугу видалено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearServiceInputs();
                    LoadServices();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка БД: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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