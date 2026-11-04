using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Hairdressers
{
    public partial class MasterMainForm : MaterialForm
    {
        private int masterId;
        private string masterName;

        private readonly Color accent = Color.FromArgb(99, 102, 241);
        private readonly Color pageBg = Color.FromArgb(244, 245, 250);
        private readonly ScheduleRepository schedules = new ScheduleRepository();

        // стан кнопок
        private Button hoverNav;
        private readonly Color logoutBase = Color.FromArgb(254, 238, 238);
        private Color logoutFill = Color.FromArgb(254, 238, 238);

        // Конструктор ТІЛЬКИ для дизайнера Visual Studio (у коді не використовується)
        public MasterMainForm()
        {
            InitializeComponent();
        }

        public MasterMainForm(int masterId, string masterName)
        {
            this.masterId = masterId;
            this.masterName = masterName;

            MaterialSkinManager m = MaterialSkinManager.Instance;
            m.Theme = MaterialSkinManager.Themes.LIGHT;
            m.ColorScheme = new ColorScheme(
                Primary.Indigo500, Primary.Indigo500,
                Primary.Indigo100, Accent.Indigo200,
                TextShade.WHITE);

            InitializeComponent();

            this.Text = "Кабінет майстра: " + masterName;
            this.WindowState = FormWindowState.Maximized;

            // Заокруглення карток
            UiStyle.Round(gridCard, 18);
            UiStyle.Round(infoCard, 18);
            UiStyle.Round(calCard, 18);
            UiStyle.Round(statsCard, 18);

            // Позиція під заголовком MaterialForm
            this.SizeChanged += (s, e) => FitRoot();
            FitRoot();

            ShowPage(pageSchedule);

            m.AddFormToManage(this);
            LoadMasterDataForSelectedDate();
        }

        private void FitRoot()
        {
            int headerH = (int)(64 * this.DeviceDpi / 96f);
            root.SetBounds(0, headerH, this.ClientSize.Width, this.ClientSize.Height - headerH);
        }

        // НАВІГАЦІЯ

        private void ShowPage(Panel page)
        {
            pageSchedule.Visible = page == pageSchedule;
            pageStats.Visible = page == pageStats;

            navSchedule.Tag = page == pageSchedule;
            navStats.Tag = page == pageStats;
            navSchedule.Invalidate();
            navStats.Invalidate();
        }

        private void navSchedule_Click(object sender, EventArgs e) { ShowPage(pageSchedule); }
        private void navStats_Click(object sender, EventArgs e) { ShowPage(pageStats); }

        private void NavButton_MouseEnter(object sender, EventArgs e)
        {
            hoverNav = (Button)sender;
            hoverNav.Invalidate();
        }

        private void NavButton_MouseLeave(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            hoverNav = null;
            b.Invalidate();
        }

        private void NavButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;
            bool active = btn.Tag is bool && (bool)btn.Tag;
            bool hover = btn == hoverNav;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(pageBg);
            Color fill = active ? accent : (hover ? Color.FromArgb(230, 231, 247) : pageBg);
            using (GraphicsPath p = UiStyle.RoundPath(new RectangleF(0, 0, btn.Width - 1, btn.Height - 1), 20))
            using (SolidBrush b = new SolidBrush(fill))
                e.Graphics.FillPath(b, p);
            TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle,
                active ? Color.White : Color.FromArgb(90, 94, 112),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // кнопка «Вийти»

        private void BtnLogout_MouseEnter(object s, EventArgs e) { logoutFill = UiStyle.Shade(logoutBase, 0.05f); btnLogout.Invalidate(); }
        private void BtnLogout_MouseLeave(object s, EventArgs e) { logoutFill = logoutBase; btnLogout.Invalidate(); }
        private void BtnLogout_MouseDown(object s, MouseEventArgs e) { logoutFill = UiStyle.Shade(logoutBase, 0.10f); btnLogout.Invalidate(); }
        private void BtnLogout_MouseUp(object s, MouseEventArgs e) { logoutFill = UiStyle.Shade(logoutBase, 0.05f); btnLogout.Invalidate(); }

        private void BtnLogout_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(pageBg);
            using (GraphicsPath p = UiStyle.RoundPath(new RectangleF(0, 0, btnLogout.Width - 1, btnLogout.Height - 1), 20))
            using (SolidBrush b = new SolidBrush(logoutFill))
                e.Graphics.FillPath(b, p);
            TextRenderer.DrawText(e.Graphics, btnLogout.Text, btnLogout.Font, btnLogout.ClientRectangle,
                btnLogout.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ви дійсно хочете вийти з облікового запису?", "Підтвердження виходу",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        // ОБРОБНИКИ

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvAppointments.Rows[e.RowIndex].Cells["id"].Value);
            if (AppointmentStatusForm.Open(this, id)) LoadMasterDataForSelectedDate();
        }

        private void calendar_DateSelected(object sender, EventArgs e)
        {
            LoadMasterDataForSelectedDate();
        }

        // ЛОГІКА

        private void LoadMasterDataForSelectedDate()
        {
            DateTime date = calendar.SelectionStart.Date;
            lblSelectedDate.Text = "Записи на " + date.ToString("dd.MM.yyyy");

            DaySchedule day = schedules.GetDay(masterId, date);
            if (day == null)
            {
                lblWorkStatus.Text = "Графік не задано";
                lblWorkStatus.ForeColor = Color.FromArgb(140, 144, 160);
                lblWorkHours.Text = "Години: —";
            }
            else if (day.IsWorking)
            {
                lblWorkStatus.Text = "Робочий день";
                lblWorkStatus.ForeColor = Color.FromArgb(22, 163, 74);
                lblWorkHours.Text = "Години: " + day.Start.GetValueOrDefault().ToString(@"hh\:mm")
                                  + " – " + day.End.GetValueOrDefault().ToString(@"hh\:mm");
            }
            else
            {
                lblWorkStatus.Text = "Вихідний";
                lblWorkStatus.ForeColor = Color.FromArgb(220, 60, 60);
                lblWorkHours.Text = "Години: —";
            }

            dgvAppointments.DataSource = schedules.GetAppointments(masterId, date);

            dgvAppointments.CurrentCell = null;
            dgvAppointments.ClearSelection();

            if (dgvAppointments.Columns["id"] != null)
                dgvAppointments.Columns["id"].Visible = false;
            if (dgvAppointments.Columns["Час"] != null)
                dgvAppointments.Columns["Час"].DefaultCellStyle.Format = "HH:mm";

            int[] counts = schedules.GetMonthCounts(masterId, date.Year, date.Month);
            Series s = chart.Series[0];
            s.Points.Clear();
            for (int i = 0; i < counts.Length; i++)
                s.Points.AddXY(i + 1, counts[i]);

            int total = 0;
            foreach (int c in counts) total += c;
            lblStats.Text = date.ToString("MMMM yyyy") + "  ·  записів: " + total;
        }
    }
}