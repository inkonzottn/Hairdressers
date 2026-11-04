namespace Hairdressers
{
    partial class ClientMainForm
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
            this.root = new System.Windows.Forms.Panel();
            this.host = new System.Windows.Forms.Panel();
            this.pageHome = new System.Windows.Forms.Panel();
            this.cardRecent = new System.Windows.Forms.Panel();
            this.dgvRecent = new System.Windows.Forms.DataGridView();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblRecentTitle = new System.Windows.Forms.Label();
            this.spacer = new System.Windows.Forms.Panel();
            this.hero = new System.Windows.Forms.Panel();
            this.heroInner = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.pageAppointments = new System.Windows.Forms.Panel();
            this.cardAll = new System.Windows.Forms.Panel();
            this.dgvAll = new System.Windows.Forms.DataGridView();
            this.lblAllTitle = new System.Windows.Forms.Label();
            this.navBar = new System.Windows.Forms.Panel();
            this.flowNav = new System.Windows.Forms.FlowLayoutPanel();
            this.navHome = new System.Windows.Forms.Button();
            this.navAppointments = new System.Windows.Forms.Button();
            this.navProfile = new System.Windows.Forms.Button();
            this.logoutHost = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAll)).BeginInit();
            this.root.SuspendLayout();
            this.host.SuspendLayout();
            this.pageHome.SuspendLayout();
            this.cardRecent.SuspendLayout();
            this.hero.SuspendLayout();
            this.heroInner.SuspendLayout();
            this.pageAppointments.SuspendLayout();
            this.cardAll.SuspendLayout();
            this.navBar.SuspendLayout();
            this.flowNav.SuspendLayout();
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
            this.root.Size = new System.Drawing.Size(1096, 629);
            this.root.TabIndex = 0;
            // 
            // host
            // 
            this.host.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.host.Controls.Add(this.pageHome);
            this.host.Controls.Add(this.pageAppointments);
            this.host.Dock = System.Windows.Forms.DockStyle.Fill;
            this.host.Name = "host";
            this.host.TabIndex = 0;
            // 
            // pageHome
            // 
            this.pageHome.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pageHome.Controls.Add(this.cardRecent);
            this.pageHome.Controls.Add(this.spacer);
            this.pageHome.Controls.Add(this.hero);
            this.pageHome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageHome.Name = "pageHome";
            this.pageHome.TabIndex = 0;
            // 
            // cardRecent
            // 
            this.cardRecent.BackColor = System.Drawing.Color.White;
            this.cardRecent.Controls.Add(this.dgvRecent);
            this.cardRecent.Controls.Add(this.lblEmpty);
            this.cardRecent.Controls.Add(this.lblRecentTitle);
            this.cardRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardRecent.Name = "cardRecent";
            this.cardRecent.Padding = new System.Windows.Forms.Padding(20);
            this.cardRecent.TabIndex = 0;
            // 
            // dgvRecent
            // 
            this.dgvRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecent.Name = "dgvRecent";
            this.dgvRecent.TabIndex = 0;
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(140, 144, 160);
            this.lblEmpty.Height = 44;
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblEmpty.TabIndex = 1;
            this.lblEmpty.Text = "Майбутніх записів поки немає. Час записатися!";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmpty.Visible = false;
            // 
            // lblRecentTitle
            // 
            this.lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRecentTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblRecentTitle.Height = 48;
            this.lblRecentTitle.Name = "lblRecentTitle";
            this.lblRecentTitle.TabIndex = 2;
            this.lblRecentTitle.Text = "Найближчі записи";
            this.lblRecentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // spacer
            // 
            this.spacer.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.spacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer.Height = 16;
            this.spacer.Name = "spacer";
            this.spacer.TabIndex = 1;
            // 
            // hero
            // 
            this.hero.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.hero.Controls.Add(this.heroInner);
            this.hero.Dock = System.Windows.Forms.DockStyle.Top;
            this.hero.Height = 165;
            this.hero.Name = "hero";
            this.hero.Padding = new System.Windows.Forms.Padding(14);
            this.hero.TabIndex = 2;
            // 
            // heroInner
            // 
            this.heroInner.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.heroInner.Controls.Add(this.lblWelcome);
            this.heroInner.Controls.Add(this.lblSub);
            this.heroInner.Controls.Add(this.btnBook);
            this.heroInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.heroInner.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.heroInner.Name = "heroInner";
            this.heroInner.Padding = new System.Windows.Forms.Padding(18, 8, 0, 0);
            this.heroInner.TabIndex = 0;
            this.heroInner.WrapContents = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI Semibold", 20F);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Вітаємо!";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(224, 225, 253);
            this.lblSub.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblSub.Name = "lblSub";
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Бажаєте зробити запис? Оберіть послугу, майстра та зручний час.";
            // 
            // btnBook
            // 
            this.btnBook.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnBook.Margin = new System.Windows.Forms.Padding(0);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(200, 44);
            this.btnBook.TabIndex = 2;
            this.btnBook.Text = "Записатися";
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            // 
            // pageAppointments
            // 
            this.pageAppointments.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pageAppointments.Controls.Add(this.cardAll);
            this.pageAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageAppointments.Name = "pageAppointments";
            this.pageAppointments.TabIndex = 1;
            this.pageAppointments.Visible = false;
            // 
            // cardAll
            // 
            this.cardAll.BackColor = System.Drawing.Color.White;
            this.cardAll.Controls.Add(this.dgvAll);
            this.cardAll.Controls.Add(this.lblAllTitle);
            this.cardAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAll.Name = "cardAll";
            this.cardAll.Padding = new System.Windows.Forms.Padding(20);
            this.cardAll.TabIndex = 0;
            // 
            // dgvAll
            // 
            this.dgvAll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAll.Name = "dgvAll";
            this.dgvAll.TabIndex = 0;
            // 
            // lblAllTitle
            // 
            this.lblAllTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAllTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblAllTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblAllTitle.Height = 48;
            this.lblAllTitle.Name = "lblAllTitle";
            this.lblAllTitle.TabIndex = 1;
            this.lblAllTitle.Text = "Усі записи";
            this.lblAllTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // navBar
            // 
            this.navBar.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.navBar.Controls.Add(this.flowNav);
            this.navBar.Controls.Add(this.logoutHost);
            this.navBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.navBar.Height = 60;
            this.navBar.Name = "navBar";
            this.navBar.TabIndex = 1;
            // 
            // flowNav
            // 
            this.flowNav.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.flowNav.Controls.Add(this.navHome);
            this.flowNav.Controls.Add(this.navAppointments);
            this.flowNav.Controls.Add(this.navProfile);
            this.flowNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowNav.Name = "flowNav";
            this.flowNav.TabIndex = 0;
            this.flowNav.WrapContents = false;
            // 
            // navHome
            // 
            this.navHome.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navHome.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navHome.Name = "navHome";
            this.navHome.Size = new System.Drawing.Size(160, 44);
            this.navHome.TabIndex = 0;
            this.navHome.Text = "Головна";
            this.navHome.Click += new System.EventHandler(this.navHome_Click);
            // 
            // navAppointments
            // 
            this.navAppointments.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navAppointments.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navAppointments.Name = "navAppointments";
            this.navAppointments.Size = new System.Drawing.Size(160, 44);
            this.navAppointments.TabIndex = 1;
            this.navAppointments.Text = "Мої записи";
            this.navAppointments.Click += new System.EventHandler(this.navAppointments_Click);
            // 
            // navProfile
            // 
            this.navProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.navProfile.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.navProfile.Name = "navProfile";
            this.navProfile.Size = new System.Drawing.Size(160, 44);
            this.navProfile.TabIndex = 2;
            this.navProfile.Text = "Мій профіль";
            this.navProfile.Click += new System.EventHandler(this.navProfile_Click);
            // 
            // logoutHost
            // 
            this.logoutHost.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.logoutHost.Controls.Add(this.btnLogout);
            this.logoutHost.Dock = System.Windows.Forms.DockStyle.Right;
            this.logoutHost.Name = "logoutHost";
            this.logoutHost.Size = new System.Drawing.Size(140, 60);
            this.logoutHost.TabIndex = 1;
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnLogout.Height = 44;
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Вийти";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // ClientMainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1096, 693);
            this.Controls.Add(this.root);
            this.Name = "ClientMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Перукарня";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAll)).EndInit();
            this.root.ResumeLayout(false);
            this.host.ResumeLayout(false);
            this.pageHome.ResumeLayout(false);
            this.cardRecent.ResumeLayout(false);
            this.hero.ResumeLayout(false);
            this.heroInner.ResumeLayout(false);
            this.heroInner.PerformLayout();
            this.pageAppointments.ResumeLayout(false);
            this.cardAll.ResumeLayout(false);
            this.navBar.ResumeLayout(false);
            this.flowNav.ResumeLayout(false);
            this.logoutHost.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel root;
        private System.Windows.Forms.Panel host;
        private System.Windows.Forms.Panel pageHome;
        private System.Windows.Forms.Panel cardRecent;
        private System.Windows.Forms.DataGridView dgvRecent;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblRecentTitle;
        private System.Windows.Forms.Panel spacer;
        private System.Windows.Forms.Panel hero;
        private System.Windows.Forms.FlowLayoutPanel heroInner;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Panel pageAppointments;
        private System.Windows.Forms.Panel cardAll;
        private System.Windows.Forms.DataGridView dgvAll;
        private System.Windows.Forms.Label lblAllTitle;
        private System.Windows.Forms.Panel navBar;
        private System.Windows.Forms.FlowLayoutPanel flowNav;
        private System.Windows.Forms.Button navHome;
        private System.Windows.Forms.Button navAppointments;
        private System.Windows.Forms.Button navProfile;
        private System.Windows.Forms.Panel logoutHost;
        private System.Windows.Forms.Button btnLogout;
    }
}