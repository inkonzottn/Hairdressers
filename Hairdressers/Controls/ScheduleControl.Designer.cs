namespace Hairdressers
{
    partial class ScheduleControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.board = new Hairdressers.ScheduleBoard();
            this.pnlBar = new System.Windows.Forms.Panel();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPrev = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.lblHeader = new System.Windows.Forms.Label();
            this.tmrNow = new System.Windows.Forms.Timer(this.components);
            this.pnlCard.SuspendLayout();
            this.pnlBar.SuspendLayout();
            this.flowNav.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.board);
            this.pnlCard.Controls.Add(this.pnlBar);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(20);
            this.pnlCard.TabIndex = 0;
            // 
            // board
            // 
            this.board.BackColor = System.Drawing.Color.White;
            this.board.Dock = System.Windows.Forms.DockStyle.Fill;
            this.board.Name = "board";
            this.board.TabIndex = 0;
            // 
            // pnlBar
            // 
            this.pnlBar.BackColor = System.Drawing.Color.White;
            this.pnlBar.Controls.Add(this.flowNav);
            this.pnlBar.Controls.Add(this.lblHeader);
            this.pnlBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBar.Name = "pnlBar";
            this.pnlBar.Size = new System.Drawing.Size(960, 56);
            this.pnlBar.TabIndex = 1;
            // 
            // flowNav
            // 
            this.flowNav.AutoSize = true;
            this.flowNav.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flowNav.BackColor = System.Drawing.Color.White;
            this.flowNav.Controls.Add(this.btnPrev);
            this.flowNav.Controls.Add(this.lblDate);
            this.flowNav.Controls.Add(this.btnNext);
            this.flowNav.Controls.Add(this.btnToday);
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Right;
            this.flowNav.Name = "flowNav";
            this.flowNav.WrapContents = false;
            this.flowNav.TabIndex = 0;
            // 
            // btnPrev
            // 
            this.btnPrev.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.btnPrev.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnPrev.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(44, 36);
            this.btnPrev.TabIndex = 0;
            this.btnPrev.Text = "‹";
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblDate.Margin = new System.Windows.Forms.Padding(0, 10, 8, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(300, 36);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Сьогодні";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.btnNext.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnNext.Margin = new System.Windows.Forms.Padding(0, 10, 16, 0);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(44, 36);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "›";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnToday
            // 
            this.btnToday.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnToday.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnToday.ForeColor = System.Drawing.Color.White;
            this.btnToday.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(110, 36);
            this.btnToday.TabIndex = 3;
            this.btnToday.Text = "Сьогодні";
            this.btnToday.UseVisualStyleBackColor = false;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(200, 56);
            this.lblHeader.TabIndex = 1;
            this.lblHeader.Text = "Розклад";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tmrNow
            // 
            this.tmrNow.Enabled = true;
            this.tmrNow.Interval = 60000;
            this.tmrNow.Tick += new System.EventHandler(this.tmrNow_Tick);
            // 
            // ScheduleControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.Controls.Add(this.pnlCard);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "ScheduleControl";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Size = new System.Drawing.Size(1096, 600);
            this.Load += new System.EventHandler(this.ScheduleControl_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlBar.ResumeLayout(false);
            this.pnlBar.PerformLayout();
            this.flowNav.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCard, pnlBar;
        private Hairdressers.ScheduleBoard board;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Button btnPrev, btnNext, btnToday;
        private System.Windows.Forms.Label lblDate, lblHeader;
        private System.Windows.Forms.Timer tmrNow;
    }
}