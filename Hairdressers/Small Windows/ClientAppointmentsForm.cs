using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ClientAppointmentsForm : MaterialForm
    {
        private readonly int clientId;
        private readonly string clientName;

        public bool HasAppointments { get; private set; }

        public ClientAppointmentsForm(int clientId, string clientName)
        {
            this.clientId = clientId;
            this.clientName = clientName;

            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplySkin();

            lblTitle.Text = "Записи: " + clientName;
            LoadData();
        }

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlCard);
            UiStyle.SkinTitle(lblTitle);
            UiStyle.SkinGrid(dgv);
        }

        private void ClientAppointmentsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
            if (AppointmentStatusForm.Open(this, id)) LoadData();
        }

        private void LoadData()
        {
            string query = @"SELECT a.id AS [id],
                                    a.date AS [Дата],
                                    m.firstName + ' ' + m.lastName AS [Майстер],
                                    s.title AS [Послуга],
                                    s.price AS [Ціна (грн)],
                                    a.status AS [Статус]
                             FROM Appointments a
                             INNER JOIN Masters m ON a.masterId = m.id
                             INNER JOIN Services s ON a.serviceId = s.id
                             WHERE a.clientId = @id
                             ORDER BY a.date DESC";

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@id", clientId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                HasAppointments = dt.Rows.Count > 0;
                dgv.DataSource = dt;
                dgv.Columns["id"].Visible = false;
            }

            if (dgv.Columns["Дата"] != null)
                dgv.Columns["Дата"].DefaultCellStyle.Format = "dd.MM.yyyy  HH:mm";
            if (dgv.Columns["Ціна (грн)"] != null)
                dgv.Columns["Ціна (грн)"].DefaultCellStyle.Format = "0.##";
        }
    }
}