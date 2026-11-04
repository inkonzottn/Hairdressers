namespace Hairdressers
{
    partial class LoginForm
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
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlToggle = new System.Windows.Forms.Panel();
            this.btnModeStaff = new System.Windows.Forms.Button();
            this.btnModeClient = new System.Windows.Forms.Button();
            this.panelStaff = new System.Windows.Forms.Panel();
            this.lblStaffLogin = new System.Windows.Forms.Label();
            this.wrapStaffLogin = new System.Windows.Forms.Panel();
            this.txtStaffLogin = new System.Windows.Forms.TextBox();
            this.lblStaffPassword = new System.Windows.Forms.Label();
            this.wrapStaffPassword = new System.Windows.Forms.Panel();
            this.txtStaffPassword = new System.Windows.Forms.TextBox();
            this.panelClient = new System.Windows.Forms.Panel();
            this.lblClientPhone = new System.Windows.Forms.Label();
            this.wrapClientPhone = new System.Windows.Forms.Panel();
            this.txtClientPhone = new System.Windows.Forms.MaskedTextBox();
            this.lblClientFirstName = new System.Windows.Forms.Label();
            this.wrapClientFirstName = new System.Windows.Forms.Panel();
            this.txtClientFirstName = new System.Windows.Forms.TextBox();
            this.lblClientLastName = new System.Windows.Forms.Label();
            this.wrapClientLastName = new System.Windows.Forms.Panel();
            this.txtClientLastName = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.pnlRoot.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlToggle.SuspendLayout();
            this.panelStaff.SuspendLayout();
            this.wrapStaffLogin.SuspendLayout();
            this.wrapStaffPassword.SuspendLayout();
            this.panelClient.SuspendLayout();
            this.wrapClientPhone.SuspendLayout();
            this.wrapClientFirstName.SuspendLayout();
            this.wrapClientLastName.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pnlRoot.Controls.Add(this.pnlCard);
            this.pnlRoot.Location = new System.Drawing.Point(0, 64);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(16);
            this.pnlRoot.Size = new System.Drawing.Size(460, 556);
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblSubtitle);
            this.pnlCard.Controls.Add(this.pnlToggle);
            this.pnlCard.Controls.Add(this.panelStaff);
            this.pnlCard.Controls.Add(this.panelClient);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(16, 16);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(428, 524);
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblTitle.Location = new System.Drawing.Point(26, 22);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Вхід для Персоналу";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblSubtitle.Location = new System.Drawing.Point(28, 58);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Ласкаво просимо до перукарні";
            // 
            // pnlToggle
            // 
            this.pnlToggle.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.pnlToggle.Controls.Add(this.btnModeStaff);
            this.pnlToggle.Controls.Add(this.btnModeClient);
            this.pnlToggle.Location = new System.Drawing.Point(26, 90);
            this.pnlToggle.Name = "pnlToggle";
            this.pnlToggle.Size = new System.Drawing.Size(376, 44);
            this.pnlToggle.TabIndex = 2;
            // 
            // btnModeStaff
            // 
            this.btnModeStaff.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnModeStaff.Location = new System.Drawing.Point(4, 4);
            this.btnModeStaff.Name = "btnModeStaff";
            this.btnModeStaff.Size = new System.Drawing.Size(184, 36);
            this.btnModeStaff.TabIndex = 0;
            this.btnModeStaff.Text = "Персонал";
            this.btnModeStaff.UseVisualStyleBackColor = false;
            this.btnModeStaff.Click += new System.EventHandler(this.btnModeStaff_Click);
            // 
            // btnModeClient
            // 
            this.btnModeClient.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnModeClient.Location = new System.Drawing.Point(188, 4);
            this.btnModeClient.Name = "btnModeClient";
            this.btnModeClient.Size = new System.Drawing.Size(184, 36);
            this.btnModeClient.TabIndex = 1;
            this.btnModeClient.Text = "Клієнт";
            this.btnModeClient.UseVisualStyleBackColor = false;
            this.btnModeClient.Click += new System.EventHandler(this.btnModeClient_Click);
            // 
            // panelStaff
            // 
            this.panelStaff.BackColor = System.Drawing.Color.White;
            this.panelStaff.Controls.Add(this.lblStaffLogin);
            this.panelStaff.Controls.Add(this.wrapStaffLogin);
            this.panelStaff.Controls.Add(this.lblStaffPassword);
            this.panelStaff.Controls.Add(this.wrapStaffPassword);
            this.panelStaff.Location = new System.Drawing.Point(26, 150);
            this.panelStaff.Name = "panelStaff";
            this.panelStaff.Size = new System.Drawing.Size(376, 144);
            this.panelStaff.TabIndex = 3;
            // 
            // lblStaffLogin
            // 
            this.lblStaffLogin.AutoSize = true;
            this.lblStaffLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStaffLogin.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblStaffLogin.Location = new System.Drawing.Point(2, 0);
            this.lblStaffLogin.Name = "lblStaffLogin";
            this.lblStaffLogin.TabIndex = 0;
            this.lblStaffLogin.Text = "Логін";
            // 
            // wrapStaffLogin
            // 
            this.wrapStaffLogin.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapStaffLogin.Controls.Add(this.txtStaffLogin);
            this.wrapStaffLogin.Location = new System.Drawing.Point(0, 22);
            this.wrapStaffLogin.Name = "wrapStaffLogin";
            this.wrapStaffLogin.Size = new System.Drawing.Size(376, 44);
            this.wrapStaffLogin.TabIndex = 1;
            // 
            // txtStaffLogin
            // 
            this.txtStaffLogin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStaffLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtStaffLogin.Location = new System.Drawing.Point(14, 12);
            this.txtStaffLogin.Name = "txtStaffLogin";
            this.txtStaffLogin.Size = new System.Drawing.Size(348, 20);
            this.txtStaffLogin.TabIndex = 0;
            // 
            // lblStaffPassword
            // 
            this.lblStaffPassword.AutoSize = true;
            this.lblStaffPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStaffPassword.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblStaffPassword.Location = new System.Drawing.Point(2, 78);
            this.lblStaffPassword.Name = "lblStaffPassword";
            this.lblStaffPassword.TabIndex = 2;
            this.lblStaffPassword.Text = "Пароль";
            // 
            // wrapStaffPassword
            // 
            this.wrapStaffPassword.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapStaffPassword.Controls.Add(this.txtStaffPassword);
            this.wrapStaffPassword.Location = new System.Drawing.Point(0, 100);
            this.wrapStaffPassword.Name = "wrapStaffPassword";
            this.wrapStaffPassword.Size = new System.Drawing.Size(376, 44);
            this.wrapStaffPassword.TabIndex = 3;
            // 
            // txtStaffPassword
            // 
            this.txtStaffPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStaffPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtStaffPassword.Location = new System.Drawing.Point(14, 12);
            this.txtStaffPassword.Name = "txtStaffPassword";
            this.txtStaffPassword.Size = new System.Drawing.Size(348, 20);
            this.txtStaffPassword.TabIndex = 0;
            this.txtStaffPassword.UseSystemPasswordChar = true;
            // 
            // panelClient
            // 
            this.panelClient.BackColor = System.Drawing.Color.White;
            this.panelClient.Controls.Add(this.lblClientPhone);
            this.panelClient.Controls.Add(this.wrapClientPhone);
            this.panelClient.Controls.Add(this.lblClientFirstName);
            this.panelClient.Controls.Add(this.wrapClientFirstName);
            this.panelClient.Controls.Add(this.lblClientLastName);
            this.panelClient.Controls.Add(this.wrapClientLastName);
            this.panelClient.Location = new System.Drawing.Point(26, 150);
            this.panelClient.Name = "panelClient";
            this.panelClient.Size = new System.Drawing.Size(376, 222);
            this.panelClient.TabIndex = 4;
            // 
            // lblClientPhone
            // 
            this.lblClientPhone.AutoSize = true;
            this.lblClientPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblClientPhone.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblClientPhone.Location = new System.Drawing.Point(2, 0);
            this.lblClientPhone.Name = "lblClientPhone";
            this.lblClientPhone.TabIndex = 0;
            this.lblClientPhone.Text = "Телефон";
            // 
            // wrapClientPhone
            // 
            this.wrapClientPhone.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapClientPhone.Controls.Add(this.txtClientPhone);
            this.wrapClientPhone.Location = new System.Drawing.Point(0, 22);
            this.wrapClientPhone.Name = "wrapClientPhone";
            this.wrapClientPhone.Size = new System.Drawing.Size(376, 44);
            this.wrapClientPhone.TabIndex = 1;
            // 
            // txtClientPhone
            // 
            this.txtClientPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClientPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClientPhone.Location = new System.Drawing.Point(14, 12);
            this.txtClientPhone.Mask = "+38 (000) 000-00-00";
            this.txtClientPhone.Name = "txtClientPhone";
            this.txtClientPhone.Size = new System.Drawing.Size(348, 20);
            this.txtClientPhone.TabIndex = 0;
            // 
            // lblClientFirstName
            // 
            this.lblClientFirstName.AutoSize = true;
            this.lblClientFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblClientFirstName.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblClientFirstName.Location = new System.Drawing.Point(2, 78);
            this.lblClientFirstName.Name = "lblClientFirstName";
            this.lblClientFirstName.TabIndex = 2;
            this.lblClientFirstName.Text = "Ім\'я";
            // 
            // wrapClientFirstName
            // 
            this.wrapClientFirstName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapClientFirstName.Controls.Add(this.txtClientFirstName);
            this.wrapClientFirstName.Location = new System.Drawing.Point(0, 100);
            this.wrapClientFirstName.Name = "wrapClientFirstName";
            this.wrapClientFirstName.Size = new System.Drawing.Size(376, 44);
            this.wrapClientFirstName.TabIndex = 3;
            // 
            // txtClientFirstName
            // 
            this.txtClientFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClientFirstName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClientFirstName.Location = new System.Drawing.Point(14, 12);
            this.txtClientFirstName.Name = "txtClientFirstName";
            this.txtClientFirstName.Size = new System.Drawing.Size(348, 20);
            this.txtClientFirstName.TabIndex = 0;
            this.txtClientFirstName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // lblClientLastName
            // 
            this.lblClientLastName.AutoSize = true;
            this.lblClientLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblClientLastName.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblClientLastName.Location = new System.Drawing.Point(2, 156);
            this.lblClientLastName.Name = "lblClientLastName";
            this.lblClientLastName.TabIndex = 4;
            this.lblClientLastName.Text = "Прізвище";
            // 
            // wrapClientLastName
            // 
            this.wrapClientLastName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapClientLastName.Controls.Add(this.txtClientLastName);
            this.wrapClientLastName.Location = new System.Drawing.Point(0, 178);
            this.wrapClientLastName.Name = "wrapClientLastName";
            this.wrapClientLastName.Size = new System.Drawing.Size(376, 44);
            this.wrapClientLastName.TabIndex = 5;
            // 
            // txtClientLastName
            // 
            this.txtClientLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClientLastName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClientLastName.Location = new System.Drawing.Point(14, 12);
            this.txtClientLastName.Name = "txtClientLastName";
            this.txtClientLastName.Size = new System.Drawing.Size(348, 20);
            this.txtClientLastName.TabIndex = 0;
            this.txtClientLastName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // btnLogin
            // 
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(26, 310);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(376, 44);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Увійти";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 620);
            this.Controls.Add(this.pnlRoot);
            this.Name = "LoginForm";
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Перукарня";
            this.pnlRoot.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlToggle.ResumeLayout(false);
            this.panelStaff.ResumeLayout(false);
            this.panelStaff.PerformLayout();
            this.wrapStaffLogin.ResumeLayout(false);
            this.wrapStaffLogin.PerformLayout();
            this.wrapStaffPassword.ResumeLayout(false);
            this.wrapStaffPassword.PerformLayout();
            this.panelClient.ResumeLayout(false);
            this.panelClient.PerformLayout();
            this.wrapClientPhone.ResumeLayout(false);
            this.wrapClientPhone.PerformLayout();
            this.wrapClientFirstName.ResumeLayout(false);
            this.wrapClientFirstName.PerformLayout();
            this.wrapClientLastName.ResumeLayout(false);
            this.wrapClientLastName.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlToggle;
        private System.Windows.Forms.Button btnModeStaff;
        private System.Windows.Forms.Button btnModeClient;
        private System.Windows.Forms.Panel panelStaff;
        private System.Windows.Forms.Label lblStaffLogin;
        private System.Windows.Forms.Panel wrapStaffLogin;
        private System.Windows.Forms.TextBox txtStaffLogin;
        private System.Windows.Forms.Label lblStaffPassword;
        private System.Windows.Forms.Panel wrapStaffPassword;
        private System.Windows.Forms.TextBox txtStaffPassword;
        private System.Windows.Forms.Panel panelClient;
        private System.Windows.Forms.Label lblClientPhone;
        private System.Windows.Forms.Panel wrapClientPhone;
        private System.Windows.Forms.MaskedTextBox txtClientPhone;
        private System.Windows.Forms.Label lblClientFirstName;
        private System.Windows.Forms.Panel wrapClientFirstName;
        private System.Windows.Forms.TextBox txtClientFirstName;
        private System.Windows.Forms.Label lblClientLastName;
        private System.Windows.Forms.Panel wrapClientLastName;
        private System.Windows.Forms.TextBox txtClientLastName;
        private System.Windows.Forms.Button btnLogin;
    }
}