using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ClientMainForm : MaterialForm
    {
        private readonly int clientId;
        private string clientName;
        private float scale;

        public ClientMainForm(int clientId, string clientName)
        {
            this.clientId = clientId;
            this.clientName = clientName;

            InitializeComponent();
            UiStyle.ApplyTheme(this);
            ApplyStyle();

            lblWelcome.Text = "Вітаємо, " + clientName + "!";
            ShowPage(pageHome);
            LoadClientData();
        }

        // СТИЛЬ

        private void ApplyStyle()
        {
            scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            root.Padding = new Padding((int)(20 * scale));
            Action layout = () => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            layout();
            this.SizeChanged += (s, e) => layout();

            hero.Height = (int)(120 + 45 * scale);

            UiStyle.Round(cardRecent, 18);
            UiStyle.Round(cardAll, 18);
            UiStyle.SkinGrid(dgvRecent);
            UiStyle.SkinGrid(dgvAll);

            UiStyle.SkinNav(navHome, UiStyle.PageBg);
            UiStyle.SkinNav(navAppointments, UiStyle.PageBg);
            UiStyle.SkinNav(navProfile, UiStyle.PageBg);

            UiStyle.SkinButton(btnLogout, UiStyle.DangerBg, UiStyle.DangerFg, UiStyle.PageBg);
            UiStyle.SkinButton(btnBook, Color.White, UiStyle.Accent, UiStyle.Accent);

            hero.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = UiStyle.RoundPath(new RectangleF(0, 0, hero.Width - 1, hero.Height - 1), 36))
                using (SolidBrush b = new SolidBrush(UiStyle.Accent))
                    e.Graphics.FillPath(b, p);
            };
            hero.Resize += (s, e) => hero.Invalidate();
        }

        // ОБРОБНИКИ

        private void navHome_Click(object sender, EventArgs e) { ShowPage(pageHome); }
        
        private void navAppointments_Click(object sender, EventArgs e) { ShowPage(pageAppointments); }
        
        private void navProfile_Click(object sender, EventArgs e) { ShowProfileDialog(); }

        private void btnBook_Click(object sender, EventArgs e)
        {
            using (CreateAppointmentForm f = new CreateAppointmentForm(clientId))
                f.ShowDialog(this);
            LoadClientData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ви дійсно хочете вийти з акаунта?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        private void ShowPage(Panel page)
        {
            pageHome.Visible = page == pageHome;
            pageAppointments.Visible = page == pageAppointments;

            navHome.Tag = page == pageHome;
            navAppointments.Tag = page == pageAppointments;
            navHome.Invalidate();
            navAppointments.Invalidate();
            navProfile.Invalidate();
        }

        // ЛОГІКА

        private void ShowProfileDialog()
        {
            using (ProfileForm f = new ProfileForm(clientId))
                f.ShowDialog(this);

            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT firstName FROM Clients WHERE id = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", clientId);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    clientName = result.ToString();
                    lblWelcome.Text = "Вітаємо, " + clientName + "!";
                }
            }
            LoadClientData();
        }

        private void FormatGrid(DataGridView g)
        {
            if (g.Columns["Час запису"] != null)
                g.Columns["Час запису"].DefaultCellStyle.Format = "dd.MM.yyyy  HH:mm";
            if (g.Columns["Ціна (грн)"] != null)
                g.Columns["Ціна (грн)"].DefaultCellStyle.Format = "0.##";
        }

        private void LoadClientData()
        {
            using (SqlConnection conn = new SqlConnection(Db.ConnectionString))
            {
                conn.Open();

                string query = @"
                    SELECT a.date AS [Час запису], m.firstName + ' ' + m.lastName AS [Майстер], s.title AS [Послуга], s.price AS [Ціна (грн)]
                    FROM Appointments a
                    INNER JOIN Masters m ON a.masterId = m.id
                    INNER JOIN Services s ON a.serviceId = s.id
                    WHERE a.clientId = @clientId
                    ORDER BY a.date DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clientId", clientId);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dtAll = new DataTable();
                        adapter.Fill(dtAll);
                        dgvAll.DataSource = dtAll;

                        // Найближчі: майбутні записи, від найранішого, не більше 5
                        DataTable dtRecent = dtAll.Clone();
                        for (int i = dtAll.Rows.Count - 1; i >= 0 && dtRecent.Rows.Count < 5; i--)
                        {
                            if (Convert.ToDateTime(dtAll.Rows[i]["Час запису"]) >= DateTime.Now)
                                dtRecent.ImportRow(dtAll.Rows[i]);
                        }
                        dgvRecent.DataSource = dtRecent;
                        lblEmpty.Visible = dtRecent.Rows.Count == 0;
                    }
                }
            }
            FormatGrid(dgvAll);
            FormatGrid(dgvRecent);
        }
    }
}