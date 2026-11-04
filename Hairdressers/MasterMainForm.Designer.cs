namespace Hairdressers
{
    partial class MasterMainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.host = new System.Windows.Forms.Panel();
            this.pageSchedule = new System.Windows.Forms.Panel();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblSelectedDate = new System.Windows.Forms.Label();
            this.spacerMid = new System.Windows.Forms.Panel();
            this.leftPanel = new System.Windows.Forms.Panel();
            this.infoCard = new System.Windows.Forms.Panel();
            this.lblWorkHours = new System.Windows.Forms.Label();
            this.lblWorkStatus = new System.Windows.Forms.Label();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.spacerTop = new System.Windows.Forms.Panel();
            this.calCard = new System.Windows.Forms.Panel();
            this.calendar = new Hairdressers.MiniCalendar();
            this.pageStats = new System.Windows.Forms.Panel();
            this.statsCard = new System.Windows.Forms.Panel();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.navBar = new System.Windows.Forms.Panel();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.navSchedule = new System.Windows.Forms.Button();
            this.navStats = new System.Windows.Forms.Button();
            this.logoutHost = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.pnlRoot.SuspendLayout();
            this.host.SuspendLayout();
            this.pageSchedule.SuspendLayout();
            this.gridCard.SuspendLayout();
            this.spacerMid.SuspendLayout();
            this.leftPanel.SuspendLayout();
            this.infoCard.SuspendLayout();
            this.spacerTop.SuspendLayout();
            this.calCard.SuspendLayout();
            this.pageStats.SuspendLayout();
            this.statsCard.SuspendLayout();
            this.navBar.SuspendLayout();
            this.flowNav.SuspendLayout();
            this.logoutHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.Controls.Add(this.host);
            this.pnlRoot.Controls.Add(this.navBar);
            this.pnlRoot.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pnlRoot.Location = new System.Drawing.Point(0, 64);
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlRoot.Size = new System.Drawing.Size(1200, 736);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.TabIndex = 0;
            // 
            // host
            // 
            this.host.Controls.Add(this.pageSchedule);
            this.host.Controls.Add(this.pageStats);
            this.host.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.host.Dock = System.Windows.Forms.DockStyle.Fill;
            this.host.Size = new System.Drawing.Size(1160, 616);
            this.host.Name = "host";
            this.host.TabIndex = 0;
            // 
            // pageSchedule
            // 
            this.pageSchedule.Controls.Add(this.gridCard);
            this.pageSchedule.Controls.Add(this.spacerMid);
            this.pageSchedule.Controls.Add(this.leftPanel);
            this.pageSchedule.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pageSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageSchedule.Size = new System.Drawing.Size(1160, 616);
            this.pageSchedule.Name = "pageSchedule";
            this.pageSchedule.TabIndex = 0;
            // 
            // gridCard
            // 
            this.gridCard.Controls.Add(this.dgvAppointments);
            this.gridCard.Controls.Add(this.lblSelectedDate);
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.gridCard.Size = new System.Drawing.Size(804, 616);
            this.gridCard.Name = "gridCard";
            this.gridCard.TabIndex = 0;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToResizeRows = false;
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.Size = new System.Drawing.Size(764, 528);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.TabIndex = 0;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedDate.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblSelectedDate.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblSelectedDate.Size = new System.Drawing.Size(764, 48);
            this.lblSelectedDate.Text = "Записи";
            this.lblSelectedDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.TabIndex = 1;
            // 
            // spacerMid
            // 
            this.spacerMid.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.spacerMid.Dock = System.Windows.Forms.DockStyle.Left;
            this.spacerMid.Size = new System.Drawing.Size(16, 616);
            this.spacerMid.Name = "spacerMid";
            this.spacerMid.TabIndex = 1;
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.infoCard);
            this.leftPanel.Controls.Add(this.spacerTop);
            this.leftPanel.Controls.Add(this.calCard);
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Size = new System.Drawing.Size(340, 616);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.TabIndex = 2;
            // 
            // infoCard
            // 
            this.infoCard.Controls.Add(this.lblWorkHours);
            this.infoCard.Controls.Add(this.lblWorkStatus);
            this.infoCard.Controls.Add(this.lblInfoTitle);
            this.infoCard.BackColor = System.Drawing.Color.White;
            this.infoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoCard.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.infoCard.Size = new System.Drawing.Size(340, 260);
            this.infoCard.Name = "infoCard";
            this.infoCard.TabIndex = 0;
            // 
            // lblWorkHours
            // 
            this.lblWorkHours.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWorkHours.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWorkHours.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblWorkHours.Size = new System.Drawing.Size(300, 36);
            this.lblWorkHours.Text = "Години: —";
            this.lblWorkHours.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWorkHours.Name = "lblWorkHours";
            this.lblWorkHours.TabIndex = 0;
            // 
            // lblWorkStatus
            // 
            this.lblWorkStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWorkStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblWorkStatus.Size = new System.Drawing.Size(300, 36);
            this.lblWorkStatus.Text = "Статус";
            this.lblWorkStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWorkStatus.Name = "lblWorkStatus";
            this.lblWorkStatus.TabIndex = 1;
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblInfoTitle.Size = new System.Drawing.Size(300, 48);
            this.lblInfoTitle.Text = "Інформація про день";
            this.lblInfoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.TabIndex = 2;
            // 
            // spacerTop
            // 
            this.spacerTop.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.spacerTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacerTop.Size = new System.Drawing.Size(340, 16);
            this.spacerTop.Name = "spacerTop";
            this.spacerTop.TabIndex = 1;
            // 
            // calCard
            // 
            this.calCard.Controls.Add(this.calendar);
            this.calCard.BackColor = System.Drawing.Color.White;
            this.calCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.calCard.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.calCard.Size = new System.Drawing.Size(340, 340);
            this.calCard.Name = "calCard";
            this.calCard.TabIndex = 2;
            // 
            // calendar
            // 
            this.calendar.BackColor = System.Drawing.Color.White;
            this.calendar.Dock = System.Windows.Forms.DockStyle.Top;
            this.calendar.Size = new System.Drawing.Size(300, 300);
            this.calendar.Name = "calendar";
            this.calendar.TabIndex = 0;
            // 
            // pageStats
            // 
            this.pageStats.Controls.Add(this.statsCard);
            this.pageStats.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pageStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageStats.Size = new System.Drawing.Size(1160, 616);
            this.pageStats.Visible = false;
            this.pageStats.Name = "pageStats";
            this.pageStats.TabIndex = 1;
            // 
            // statsCard
            // 
            this.statsCard.Controls.Add(this.chart);
            this.statsCard.Controls.Add(this.lblStats);
            this.statsCard.Controls.Add(this.lblStatsTitle);
            this.statsCard.BackColor = System.Drawing.Color.White;
            this.statsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statsCard.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.statsCard.Size = new System.Drawing.Size(1160, 616);
            this.statsCard.Name = "statsCard";
            this.statsCard.TabIndex = 0;
            // 
            // chart
            // 
            this.chart.BackColor = System.Drawing.Color.White;
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Size = new System.Drawing.Size(1120, 512);
            this.chart.Name = "chart";
            this.chart.TabIndex = 0;
            // 
            // lblStats
            // 
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblStats.Size = new System.Drawing.Size(1120, 36);
            this.lblStats.Text = "Статистика";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStats.Name = "lblStats";
            this.lblStats.TabIndex = 1;
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblStatsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblStatsTitle.Size = new System.Drawing.Size(1120, 48);
            this.lblStatsTitle.Text = "Статистика за місяць";
            this.lblStatsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.TabIndex = 2;
            // 
            // navBar
            // 
            this.navBar.Controls.Add(this.flowNav);
            this.navBar.Controls.Add(this.logoutHost);
            this.navBar.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.navBar.Size = new System.Drawing.Size(1160, 60);
            this.navBar.Name = "navBar";
            this.navBar.TabIndex = 1;
            // 
            // flowNav
            // 
            this.flowNav.Controls.Add(this.navSchedule);
            this.flowNav.Controls.Add(this.navStats);
            this.flowNav.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNav.Size = new System.Drawing.Size(1020, 60);
            this.flowNav.WrapContents = false;
            this.flowNav.Name = "flowNav";
            this.flowNav.TabIndex = 0;
            // 
            // navSchedule
            // 
            this.navSchedule.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navSchedule.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navSchedule.Size = new System.Drawing.Size(160, 44);
            this.navSchedule.Text = "Розклад";
            this.navSchedule.Name = "navSchedule";
            this.navSchedule.TabIndex = 0;
            this.navSchedule.UseVisualStyleBackColor = false;
            this.navSchedule.Click += new System.EventHandler(this.navSchedule_Click);
            // 
            // navStats
            // 
            this.navStats.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navStats.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navStats.Size = new System.Drawing.Size(160, 44);
            this.navStats.Text = "Статистика";
            this.navStats.Name = "navStats";
            this.navStats.TabIndex = 1;
            this.navStats.UseVisualStyleBackColor = false;
            this.navStats.Click += new System.EventHandler(this.navStats_Click);
            // 
            // logoutHost
            // 
            this.logoutHost.Controls.Add(this.btnLogout);
            this.logoutHost.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.logoutHost.Dock = System.Windows.Forms.DockStyle.Right;
            this.logoutHost.Size = new System.Drawing.Size(140, 60);
            this.logoutHost.Name = "logoutHost";
            this.logoutHost.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLogout.Size = new System.Drawing.Size(140, 44);
            this.btnLogout.Text = "Вийти";
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 0;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            // 
            // MasterMainForm
            // 
            this.Controls.Add(this.pnlRoot);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кабінет майстра";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "MasterMainForm";
            this.logoutHost.ResumeLayout(false);
            this.flowNav.ResumeLayout(false);
            this.navBar.ResumeLayout(false);
            this.statsCard.ResumeLayout(false);
            this.pageStats.ResumeLayout(false);
            this.calCard.ResumeLayout(false);
            this.spacerTop.ResumeLayout(false);
            this.infoCard.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            this.spacerMid.ResumeLayout(false);
            this.gridCard.ResumeLayout(false);
            this.pageSchedule.ResumeLayout(false);
            this.host.ResumeLayout(false);
            this.pnlRoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel host;
        private System.Windows.Forms.Panel pageSchedule;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Label lblSelectedDate;
        private System.Windows.Forms.Panel spacerMid;
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel infoCard;
        private System.Windows.Forms.Label lblWorkHours;
        private System.Windows.Forms.Label lblWorkStatus;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Panel spacerTop;
        private System.Windows.Forms.Panel calCard;
        private Hairdressers.MiniCalendar calendar;
        private System.Windows.Forms.Panel pageStats;
        private System.Windows.Forms.Panel statsCard;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblStatsTitle;
        private System.Windows.Forms.Panel navBar;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Button navSchedule;
        private System.Windows.Forms.Button navStats;
        private System.Windows.Forms.Panel logoutHost;
        private System.Windows.Forms.Button btnLogout;
    }
}