using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Hairdressers
{
    public class ClientAppointmentsForm : MaterialForm
    {
        private readonly int clientId;
        private readonly string clientName;
        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private DataGridView dgv;

        public bool HasAppointments { get; private set; }

        public ClientAppointmentsForm(int clientId, string clientName)
        {
            this.clientId = clientId;
            this.clientName = clientName;

            InitializeCustomComponents();
            MaterialSkinManager.Instance.AddFormToManage(this);
            LoadData();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Записи клієнта";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(780, 520);
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) Close(); };

            float scale = this.DeviceDpi / 96f;
            int headerH = (int)(64 * scale);

            Panel root = new Panel { BackColor = Color.FromArgb(244, 245, 250), Padding = new Padding((int)(16 * scale)) };
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
            Round(card, 18);
            root.Controls.Add(card);

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                GridColor = Color.FromArgb(238, 239, 245),
                EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 44,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                RowTemplate = { Height = 44 }
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(120, 124, 140);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(120, 124, 140);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10f);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(40, 42, 55);
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 239, 253);
            dgv.DefaultCellStyle.SelectionForeColor = accent;

            // Fill першим, потім Top-елементи
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                if (AppointmentStatusForm.Open(this, id)) LoadData();
            };

            card.Controls.Add(dgv);
            card.Controls.Add(new Label
            {
                Text = "Записи: " + clientName,
                Dock = DockStyle.Top,
                Height = 48,
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = Color.FromArgb(30, 32, 40),
                TextAlign = ContentAlignment.MiddleLeft
            });

            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
            this.Controls.Add(root);
            this.SizeChanged += (s, e) => root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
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

        private void Round(Control c, int radius)
        {
            Action apply = () =>
            {
                if (c.Width <= 0 || c.Height <= 0) return;
                int d = radius * 2;
                using (GraphicsPath p = new GraphicsPath())
                {
                    p.AddArc(0, 0, d, d, 180, 90);
                    p.AddArc(c.Width - d, 0, d, d, 270, 90);
                    p.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);
                    p.AddArc(0, c.Height - d, d, d, 90, 90);
                    p.CloseFigure();
                    c.Region = new Region(p);
                }
            };
            apply();
            c.SizeChanged += (s, e) => apply();
        }
    }
}