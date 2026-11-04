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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.root = new System.Windows.Forms.Panel();
            this.host = new System.Windows.Forms.Panel();
            this.pageSchedule = new System.Windows.Forms.Panel();
            this.gridCard = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblSelectedDate = new System.Windows.Forms.Label();
            this.spacerH = new System.Windows.Forms.Panel();
            this.left = new System.Windows.Forms.Panel();
            this.infoCard = new System.Windows.Forms.Panel();
            this.lblWorkHours = new System.Windows.Forms.Label();
            this.lblWorkStatus = new System.Windows.Forms.Label();
            this.lblInfoTitle = new System.Windows.Forms.Label();
            this.spacerV = new System.Windows.Forms.Panel();
            this.calCard = new System.Windows.Forms.Panel();
            this.calendar = new Hairdressers.MiniCalendar();
            this.pageStats = new System.Windows.Forms.Panel();
            this.statsCard = new System.Windows.Forms.Panel();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.navBar = new System.Windows.Forms.Panel();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.navSchedule = new System.Windows.Forms.Button();
            this.navStats = new System.Windows.Forms.Button();
            this.logoutHost = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.root.SuspendLayout();
            this.host.SuspendLayout();
            this.pageSchedule.SuspendLayout();
            this.gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.left.SuspendLayout();
            this.infoCard.SuspendLayout();
            this.calCard.SuspendLayout();
            this.pageStats.SuspendLayout();
            this.statsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.navBar.SuspendLayout();
            this.flow.SuspendLayout();
            this.logoutHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.root.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.root.Controls.Add(this.host);
            this.root.Controls.Add(this.navBar);
            this.root.Location = new System.Drawing.Point(0, 64);
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(20);
            this.root.Size = new System.Drawing.Size(1200, 736);
            this.root.TabIndex = 0;
            // 
            // host
            // 
            this.host.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.host.Controls.Add(this.pageSchedule);
            this.host.Controls.Add(this.pageStats);
            this.host.Dock = System.Windows.Forms.DockStyle.Fill;
            this.host.Location = new System.Drawing.Point(20, 80);
            this.host.Name = "host";
            this.host.Size = new System.Drawing.Size(1160, 636);
            this.host.TabIndex = 1;
            // 
            // pageSchedule
            // 
            this.pageSchedule.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pageSchedule.Controls.Add(this.gridCard);
            this.pageSchedule.Controls.Add(this.spacerH);
            this.pageSchedule.Controls.Add(this.left);
            this.pageSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageSchedule.Location = new System.Drawing.Point(0, 0);
            this.pageSchedule.Name = "pageSchedule";
            this.pageSchedule.Size = new System.Drawing.Size(1160, 636);
            this.pageSchedule.TabIndex = 0;
            // 
            // gridCard
            // 
            this.gridCard.BackColor = System.Drawing.Color.White;
            this.gridCard.Controls.Add(this.dgvAppointments);
            this.gridCard.Controls.Add(this.lblSelectedDate);
            this.gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridCard.Location = new System.Drawing.Point(356, 0);
            this.gridCard.Name = "gridCard";
            this.gridCard.Padding = new System.Windows.Forms.Padding(20);
            this.gridCard.Size = new System.Drawing.Size(804, 636);
            this.gridCard.TabIndex = 0;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToResizeRows = false;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.Color.White;
            this.dgvAppointments.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvAppointments.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAppointments.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAppointments.ColumnHeadersHeight = 44;
            this.dgvAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.EnableHeadersVisualStyles = false;
            this.dgvAppointments.GridColor = System.Drawing.Color.FromArgb(238, 239, 245);
            this.dgvAppointments.Location = new System.Drawing.Point(20, 68);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.RowTemplate.Height = 44;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.Size = new System.Drawing.Size(764, 548);
            this.dgvAppointments.TabIndex = 1;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedDate.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblSelectedDate.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblSelectedDate.Location = new System.Drawing.Point(20, 20);
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.Size = new System.Drawing.Size(764, 48);
            this.lblSelectedDate.TabIndex = 0;
            this.lblSelectedDate.Text = "Записи";
            this.lblSelectedDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spacerH
            // 
            this.spacerH.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.spacerH.Dock = System.Windows.Forms.DockStyle.Left;
            this.spacerH.Location = new System.Drawing.Point(340, 0);
            this.spacerH.Name = "spacerH";
            this.spacerH.Size = new System.Drawing.Size(16, 636);
            this.spacerH.TabIndex = 1;
            // 
            // left
            // 
            this.left.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.left.Controls.Add(this.infoCard);
            this.left.Controls.Add(this.spacerV);
            this.left.Controls.Add(this.calCard);
            this.left.Dock = System.Windows.Forms.DockStyle.Left;
            this.left.Location = new System.Drawing.Point(0, 0);
            this.left.Name = "left";
            this.left.Size = new System.Drawing.Size(340, 636);
            this.left.TabIndex = 2;
            // 
            // infoCard
            // 
            this.infoCard.BackColor = System.Drawing.Color.White;
            this.infoCard.Controls.Add(this.lblWorkHours);
            this.infoCard.Controls.Add(this.lblWorkStatus);
            this.infoCard.Controls.Add(this.lblInfoTitle);
            this.infoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.infoCard.Location = new System.Drawing.Point(0, 356);
            this.infoCard.Name = "infoCard";
            this.infoCard.Padding = new System.Windows.Forms.Padding(20);
            this.infoCard.Size = new System.Drawing.Size(340, 280);
            this.infoCard.TabIndex = 0;
            // 
            // lblWorkHours
            // 
            this.lblWorkHours.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWorkHours.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWorkHours.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblWorkHours.Location = new System.Drawing.Point(20, 104);
            this.lblWorkHours.Name = "lblWorkHours";
            this.lblWorkHours.Size = new System.Drawing.Size(300, 36);
            this.lblWorkHours.TabIndex = 0;
            this.lblWorkHours.Text = "Години: —";
            this.lblWorkHours.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWorkStatus
            // 
            this.lblWorkStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblWorkStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblWorkStatus.Location = new System.Drawing.Point(20, 68);
            this.lblWorkStatus.Name = "lblWorkStatus";
            this.lblWorkStatus.Size = new System.Drawing.Size(300, 36);
            this.lblWorkStatus.TabIndex = 1;
            this.lblWorkStatus.Text = "Статус дня";
            this.lblWorkStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInfoTitle
            // 
            this.lblInfoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblInfoTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblInfoTitle.Location = new System.Drawing.Point(20, 20);
            this.lblInfoTitle.Name = "lblInfoTitle";
            this.lblInfoTitle.Size = new System.Drawing.Size(300, 48);
            this.lblInfoTitle.TabIndex = 2;
            this.lblInfoTitle.Text = "Інформація про день";
            this.lblInfoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spacerV
            // 
            this.spacerV.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.spacerV.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacerV.Location = new System.Drawing.Point(0, 340);
            this.spacerV.Name = "spacerV";
            this.spacerV.Size = new System.Drawing.Size(340, 16);
            this.spacerV.TabIndex = 1;
            // 
            // calCard
            // 
            this.calCard.BackColor = System.Drawing.Color.White;
            this.calCard.Controls.Add(this.calendar);
            this.calCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.calCard.Location = new System.Drawing.Point(0, 0);
            this.calCard.Name = "calCard";
            this.calCard.Padding = new System.Windows.Forms.Padding(20);
            this.calCard.Size = new System.Drawing.Size(340, 340);
            this.calCard.TabIndex = 2;
            // 
            // calendar
            // 
            this.calendar.Accent = System.Drawing.Color.FromArgb(99, 102, 241);
            this.calendar.BackColor = System.Drawing.Color.White;
            this.calendar.Dock = System.Windows.Forms.DockStyle.Top;
            this.calendar.Location = new System.Drawing.Point(20, 20);
            this.calendar.Name = "calendar";
            this.calendar.Size = new System.Drawing.Size(300, 300);
            this.calendar.TabIndex = 0;
            this.calendar.DateSelected += new System.EventHandler(this.calendar_DateSelected);
            // 
            // pageStats
            // 
            this.pageStats.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pageStats.Controls.Add(this.statsCard);
            this.pageStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageStats.Location = new System.Drawing.Point(0, 0);
            this.pageStats.Name = "pageStats";
            this.pageStats.Size = new System.Drawing.Size(1160, 636);
            this.pageStats.TabIndex = 1;
            this.pageStats.Visible = false;
            // 
            // statsCard
            // 
            this.statsCard.BackColor = System.Drawing.Color.White;
            this.statsCard.Controls.Add(this.chart);
            this.statsCard.Controls.Add(this.lblStats);
            this.statsCard.Controls.Add(this.lblStatsTitle);
            this.statsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.statsCard.Location = new System.Drawing.Point(0, 0);
            this.statsCard.Name = "statsCard";
            this.statsCard.Padding = new System.Windows.Forms.Padding(20);
            this.statsCard.Size = new System.Drawing.Size(1160, 636);
            this.statsCard.TabIndex = 0;
            // 
            // chart
            // 
            this.chart.BackColor = System.Drawing.Color.White;
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea1.AxisX.LineColor = System.Drawing.Color.FromArgb(220, 222, 232);
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisY.Interval = 1D;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            chartArea1.AxisY.LineColor = System.Drawing.Color.FromArgb(220, 222, 232);
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(238, 239, 245);
            chartArea1.BackColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(20, 104);
            this.chart.MinimumSize = new System.Drawing.Size(50, 50);
            this.chart.Name = "chart";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Color = System.Drawing.Color.FromArgb(99, 102, 241);
            series1.CustomProperties = "PointWidth=0.6";
            series1.Name = "Записи";
            this.chart.Series.Add(series1);
            this.chart.Size = new System.Drawing.Size(1120, 512);
            this.chart.TabIndex = 0;
            // 
            // lblStats
            // 
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblStats.Location = new System.Drawing.Point(20, 68);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(1120, 36);
            this.lblStats.TabIndex = 1;
            this.lblStats.Text = "Місяць · записів: 0";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatsTitle
            // 
            this.lblStatsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblStatsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblStatsTitle.Location = new System.Drawing.Point(20, 20);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.Size = new System.Drawing.Size(1120, 48);
            this.lblStatsTitle.TabIndex = 2;
            this.lblStatsTitle.Text = "Статистика за місяць";
            this.lblStatsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // navBar
            // 
            this.navBar.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navBar.Controls.Add(this.flow);
            this.navBar.Controls.Add(this.logoutHost);
            this.navBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.navBar.Location = new System.Drawing.Point(20, 20);
            this.navBar.Name = "navBar";
            this.navBar.Size = new System.Drawing.Size(1160, 60);
            this.navBar.TabIndex = 0;
            // 
            // flow
            // 
            this.flow.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.flow.Controls.Add(this.navSchedule);
            this.flow.Controls.Add(this.navStats);
            this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flow.Location = new System.Drawing.Point(0, 0);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(1020, 60);
            this.flow.TabIndex = 0;
            this.flow.WrapContents = false;
            // 
            // navSchedule
            // 
            this.navSchedule.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navSchedule.FlatAppearance.BorderSize = 0;
            this.navSchedule.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navSchedule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navSchedule.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navSchedule.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navSchedule.Name = "navSchedule";
            this.navSchedule.Size = new System.Drawing.Size(160, 44);
            this.navSchedule.TabIndex = 0;
            this.navSchedule.TabStop = false;
            this.navSchedule.Tag = false;
            this.navSchedule.Text = "Розклад";
            this.navSchedule.UseVisualStyleBackColor = false;
            this.navSchedule.Click += new System.EventHandler(this.navSchedule_Click);
            this.navSchedule.Paint += new System.Windows.Forms.PaintEventHandler(this.NavButton_Paint);
            this.navSchedule.MouseEnter += new System.EventHandler(this.NavButton_MouseEnter);
            this.navSchedule.MouseLeave += new System.EventHandler(this.NavButton_MouseLeave);
            // 
            // navStats
            // 
            this.navStats.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navStats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.navStats.FlatAppearance.BorderSize = 0;
            this.navStats.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navStats.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.navStats.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navStats.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navStats.Name = "navStats";
            this.navStats.Size = new System.Drawing.Size(160, 44);
            this.navStats.TabIndex = 1;
            this.navStats.TabStop = false;
            this.navStats.Tag = false;
            this.navStats.Text = "Статистика";
            this.navStats.UseVisualStyleBackColor = false;
            this.navStats.Click += new System.EventHandler(this.navStats_Click);
            this.navStats.Paint += new System.Windows.Forms.PaintEventHandler(this.NavButton_Paint);
            this.navStats.MouseEnter += new System.EventHandler(this.NavButton_MouseEnter);
            this.navStats.MouseLeave += new System.EventHandler(this.NavButton_MouseLeave);
            // 
            // logoutHost
            // 
            this.logoutHost.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.logoutHost.Controls.Add(this.btnLogout);
            this.logoutHost.Dock = System.Windows.Forms.DockStyle.Right;
            this.logoutHost.Location = new System.Drawing.Point(1020, 0);
            this.logoutHost.Name = "logoutHost";
            this.logoutHost.Size = new System.Drawing.Size(140, 60);
            this.logoutHost.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.btnLogout.Location = new System.Drawing.Point(0, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(140, 44);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.TabStop = false;
            this.btnLogout.Text = "Вийти";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.BtnLogout_Click);
            this.btnLogout.Paint += new System.Windows.Forms.PaintEventHandler(this.BtnLogout_Paint);
            this.btnLogout.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BtnLogout_MouseDown);
            this.btnLogout.MouseEnter += new System.EventHandler(this.BtnLogout_MouseEnter);
            this.btnLogout.MouseLeave += new System.EventHandler(this.BtnLogout_MouseLeave);
            this.btnLogout.MouseUp += new System.Windows.Forms.MouseEventHandler(this.BtnLogout_MouseUp);
            // 
            // MasterMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.root);
            this.Name = "MasterMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кабінет майстра";
            this.root.ResumeLayout(false);
            this.host.ResumeLayout(false);
            this.pageSchedule.ResumeLayout(false);
            this.gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.left.ResumeLayout(false);
            this.infoCard.ResumeLayout(false);
            this.calCard.ResumeLayout(false);
            this.pageStats.ResumeLayout(false);
            this.statsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.navBar.ResumeLayout(false);
            this.flow.ResumeLayout(false);
            this.logoutHost.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel root;
        private System.Windows.Forms.Panel host;
        private System.Windows.Forms.Panel pageSchedule;
        private System.Windows.Forms.Panel pageStats;
        private System.Windows.Forms.Panel gridCard;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Label lblSelectedDate;
        private System.Windows.Forms.Panel spacerH;
        private System.Windows.Forms.Panel left;
        private System.Windows.Forms.Panel infoCard;
        private System.Windows.Forms.Label lblWorkHours;
        private System.Windows.Forms.Label lblWorkStatus;
        private System.Windows.Forms.Label lblInfoTitle;
        private System.Windows.Forms.Panel spacerV;
        private System.Windows.Forms.Panel calCard;
        private Hairdressers.MiniCalendar calendar;
        private System.Windows.Forms.Panel statsCard;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblStatsTitle;
        private System.Windows.Forms.Panel navBar;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Button navSchedule;
        private System.Windows.Forms.Button navStats;
        private System.Windows.Forms.Panel logoutHost;
        private System.Windows.Forms.Button btnLogout;
    }
}