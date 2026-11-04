using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Hairdressers
{
    public partial class ScheduleControl : UserControl
    {
        private readonly ScheduleRepository repo = new ScheduleRepository();
        private DateTime day = DateTime.Today;

        public ScheduleControl()
        {
            InitializeComponent();
            ApplySkin();

            board.AppointmentClicked += a =>
            {
                if (AppointmentStatusForm.Open(this.FindForm(), a.Id)) Reload(false);
            };
            this.VisibleChanged += (s, e) => { if (Visible) Reload(false); };
        }

        // СТИЛЬ

        private void ApplySkin()
        {
            UiStyle.SkinCard(pnlCard);
            UiStyle.SkinSoft(btnPrev);
            UiStyle.SkinSoft(btnNext);
            UiStyle.SkinPrimary(btnToday);
        }

        // ОБРОБНИКИ

        private void ScheduleControl_Load(object sender, EventArgs e)
        {
            Reload(true);
        }

        private void btnPrev_Click(object sender, EventArgs e) { Shift(-1); }
        private void btnNext_Click(object sender, EventArgs e) { Shift(1); }

        private void btnToday_Click(object sender, EventArgs e)
        {
            day = DateTime.Today;
            Reload(true);
        }

        private void tmrNow_Tick(object sender, EventArgs e)
        {
            board.Invalidate();
        }

        // ЛОГІКА

        private void Shift(int days)
        {
            day = day.AddDays(days);
            Reload(true);
        }

        public void Reload(bool resetScroll)
        {
            if (DesignMode) return;

            string t = day.ToString("dddd, d MMMM yyyy", new CultureInfo("uk-UA"));
            lblDate.Text = char.ToUpper(t[0]) + t.Substring(1);
            try
            {
                board.SetData(repo.GetBoard(day), day, resetScroll);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження розкладу: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}