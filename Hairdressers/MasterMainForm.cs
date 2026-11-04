using MaterialSkin.Controls;
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Hairdressers
{
    public partial class MasterMainForm : MaterialForm
    {
        private int masterId;
        private string masterName;
        private readonly ScheduleRepository schedules = new ScheduleRepository();

        public MasterMainForm(int masterId, string masterName)
        {
            this.masterId = masterId;
            this.masterName = masterName;

            InitializeComponent();
            this.Text = "Кабінет майстра: " + masterName;

            UiStyle.ApplyTheme(this);
            ApplySkin();
            calendar.DateSelected += (s, e) => LoadMasterDataForSelectedDate();
            ShowPage(pageSchedule);
            LoadMasterDataForSelectedDate();
        }

        // СТИЛІ

        private void ApplySkin()
        {
            UiStyle.SkinCard(gridCard);
            UiStyle.SkinCard(infoCard);
            UiStyle.SkinCard(calCard);
            UiStyle.SkinCard(statsCard);

            UiStyle.SkinTitle(lblSelectedDate);
            UiStyle.SkinTitle(lblInfoTitle);
            UiStyle.SkinTitle(lblStatsTitle);

            calendar.Accent = UiStyle.Accent;

            UiStyle.SkinNav(navSchedule, UiStyle.PageBg);
            UiStyle.SkinNav(navStats, UiStyle.PageBg);
            UiStyle.SkinButton(btnLogout, UiStyle.DangerBg, UiStyle.DangerFg, UiStyle.PageBg);

            UiStyle.SkinGrid(dgvAppointments);
            SetupChart();
        }

        private void SetupChart()
        {
            chart.BackColor = Color.White;

            ChartArea area = new ChartArea { BackColor = Color.White };
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LineColor = Color.FromArgb(220, 222, 232);
            area.AxisY.LineColor = Color.FromArgb(220, 222, 232);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(238, 239, 245);
            area.AxisY.Interval = 1;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 9f);
            chart.ChartAreas.Add(area);

            Series s = new Series("Записи") { ChartType = SeriesChartType.Column, Color = UiStyle.Accent };
            s["PointWidth"] = "0.6";
            chart.Series.Add(s);
        }

        private void ShowPage(Panel page)
        {
            pageSchedule.Visible = page == pageSchedule;
            pageStats.Visible = page == pageStats;

            navSchedule.Tag = page == pageSchedule;
            navStats.Tag = page == pageStats;
            navSchedule.Invalidate(); navStats.Invalidate();
        }

        private void navSchedule_Click(object sender, EventArgs e) { ShowPage(pageSchedule); }
        private void navStats_Click(object sender, EventArgs e) { ShowPage(pageStats); }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgvAppointments.Rows[e.RowIndex].Cells["id"].Value);
            if (AppointmentStatusForm.Open(this, id)) LoadMasterDataForSelectedDate();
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

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ви дійсно хочете вийти з облікового запису?", "Підтвердження виходу", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }
    }
}