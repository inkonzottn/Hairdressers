namespace Hairdressers
{
    partial class MastersControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlRightContainer = new System.Windows.Forms.Panel();
            this.dgvMasters = new System.Windows.Forms.DataGridView();
            this.spacer = new System.Windows.Forms.Panel();
            this.pnlLeftContainer = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.wrapSearch = new System.Windows.Forms.Panel();
            this.txtSearchMaster = new System.Windows.Forms.TextBox();
            this.btnSearchMaster = new System.Windows.Forms.Button();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.wrapFirstName = new System.Windows.Forms.Panel();
            this.txtMasterFirstName = new System.Windows.Forms.TextBox();
            this.wrapLastName = new System.Windows.Forms.Panel();
            this.txtMasterLastName = new System.Windows.Forms.TextBox();
            this.lblSpec = new System.Windows.Forms.Label();
            this.wrapSpec = new System.Windows.Forms.Panel();
            this.cmbMasterSpecialization = new System.Windows.Forms.ComboBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.wrapLogin = new System.Windows.Forms.Panel();
            this.txtMasterLogin = new System.Windows.Forms.TextBox();
            this.wrapPassword = new System.Windows.Forms.Panel();
            this.txtMasterPassword = new System.Windows.Forms.TextBox();
            this.lblServices = new System.Windows.Forms.Label();
            this.listWrap = new System.Windows.Forms.Panel();
            this.clbMasterServices = new System.Windows.Forms.CheckedListBox();
            this.btnAddMaster = new System.Windows.Forms.Button();
            this.btnUpdateMaster = new System.Windows.Forms.Button();
            this.btnDeleteMaster = new System.Windows.Forms.Button();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.pnlRightContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasters)).BeginInit();
            this.pnlLeftContainer.SuspendLayout();
            this.wrapSearch.SuspendLayout();
            this.wrapFirstName.SuspendLayout();
            this.wrapLastName.SuspendLayout();
            this.wrapSpec.SuspendLayout();
            this.wrapLogin.SuspendLayout();
            this.wrapPassword.SuspendLayout();
            this.listWrap.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRightContainer  (Fill додаємо першим)
            // 
            this.pnlRightContainer.BackColor = System.Drawing.Color.White;
            this.pnlRightContainer.Controls.Add(this.dgvMasters);
            this.pnlRightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightContainer.Location = new System.Drawing.Point(400, 20);
            this.pnlRightContainer.Name = "pnlRightContainer";
            this.pnlRightContainer.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRightContainer.Size = new System.Drawing.Size(580, 600);
            this.pnlRightContainer.TabIndex = 0;
            // 
            // dgvMasters
            // 
            this.dgvMasters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMasters.Location = new System.Drawing.Point(20, 20);
            this.dgvMasters.Name = "dgvMasters";
            this.dgvMasters.Size = new System.Drawing.Size(540, 560);
            this.dgvMasters.TabIndex = 0;
            this.dgvMasters.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMasters_CellClick);
            // 
            // spacer
            // 
            this.spacer.Dock = System.Windows.Forms.DockStyle.Left;
            this.spacer.Location = new System.Drawing.Point(380, 20);
            this.spacer.Name = "spacer";
            this.spacer.Size = new System.Drawing.Size(20, 600);
            this.spacer.TabIndex = 1;
            // 
            // pnlLeftContainer
            // 
            this.pnlLeftContainer.BackColor = System.Drawing.Color.White;
            this.pnlLeftContainer.Controls.Add(this.lblTitle);
            this.pnlLeftContainer.Controls.Add(this.wrapSearch);
            this.pnlLeftContainer.Controls.Add(this.btnSearchMaster);
            this.pnlLeftContainer.Controls.Add(this.lblFirstName);
            this.pnlLeftContainer.Controls.Add(this.lblLastName);
            this.pnlLeftContainer.Controls.Add(this.wrapFirstName);
            this.pnlLeftContainer.Controls.Add(this.wrapLastName);
            this.pnlLeftContainer.Controls.Add(this.lblSpec);
            this.pnlLeftContainer.Controls.Add(this.wrapSpec);
            this.pnlLeftContainer.Controls.Add(this.lblLogin);
            this.pnlLeftContainer.Controls.Add(this.lblPassword);
            this.pnlLeftContainer.Controls.Add(this.wrapLogin);
            this.pnlLeftContainer.Controls.Add(this.wrapPassword);
            this.pnlLeftContainer.Controls.Add(this.lblServices);
            this.pnlLeftContainer.Controls.Add(this.listWrap);
            this.pnlLeftContainer.Controls.Add(this.btnAddMaster);
            this.pnlLeftContainer.Controls.Add(this.btnUpdateMaster);
            this.pnlLeftContainer.Controls.Add(this.btnDeleteMaster);
            this.pnlLeftContainer.Controls.Add(this.btnSchedule);
            this.pnlLeftContainer.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftContainer.Location = new System.Drawing.Point(20, 20);
            this.pnlLeftContainer.Name = "pnlLeftContainer";
            this.pnlLeftContainer.Size = new System.Drawing.Size(360, 600);
            this.pnlLeftContainer.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblTitle.Location = new System.Drawing.Point(16, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(88, 28);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Майстри";
            // 
            // wrapSearch
            // 
            this.wrapSearch.Controls.Add(this.txtSearchMaster);
            this.wrapSearch.Location = new System.Drawing.Point(16, 56);
            this.wrapSearch.Name = "wrapSearch";
            this.wrapSearch.Size = new System.Drawing.Size(218, 36);
            this.wrapSearch.TabIndex = 1;
            // 
            // txtSearchMaster
            // 
            this.txtSearchMaster.Location = new System.Drawing.Point(14, 6);
            this.txtSearchMaster.Name = "txtSearchMaster";
            this.txtSearchMaster.Size = new System.Drawing.Size(190, 25);
            this.txtSearchMaster.TabIndex = 0;
            this.txtSearchMaster.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchMaster_KeyDown);
            // 
            // btnSearchMaster
            // 
            this.btnSearchMaster.Location = new System.Drawing.Point(244, 56);
            this.btnSearchMaster.Name = "btnSearchMaster";
            this.btnSearchMaster.Size = new System.Drawing.Size(100, 36);
            this.btnSearchMaster.TabIndex = 2;
            this.btnSearchMaster.Text = "Пошук";
            this.btnSearchMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSearchMaster.UseVisualStyleBackColor = false;
            this.btnSearchMaster.Click += new System.EventHandler(this.btnSearchMaster_Click);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(18, 106);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(34, 15);
            this.lblFirstName.TabIndex = 3;
            this.lblFirstName.Text = "Ім'я";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(188, 106);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(60, 15);
            this.lblLastName.TabIndex = 4;
            this.lblLastName.Text = "Прізвище";
            // 
            // wrapFirstName
            // 
            this.wrapFirstName.Controls.Add(this.txtMasterFirstName);
            this.wrapFirstName.Location = new System.Drawing.Point(16, 126);
            this.wrapFirstName.Name = "wrapFirstName";
            this.wrapFirstName.Size = new System.Drawing.Size(158, 36);
            this.wrapFirstName.TabIndex = 5;
            // 
            // txtMasterFirstName
            // 
            this.txtMasterFirstName.Location = new System.Drawing.Point(14, 6);
            this.txtMasterFirstName.Name = "txtMasterFirstName";
            this.txtMasterFirstName.Size = new System.Drawing.Size(130, 25);
            this.txtMasterFirstName.TabIndex = 0;
            this.txtMasterFirstName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // wrapLastName
            // 
            this.wrapLastName.Controls.Add(this.txtMasterLastName);
            this.wrapLastName.Location = new System.Drawing.Point(186, 126);
            this.wrapLastName.Name = "wrapLastName";
            this.wrapLastName.Size = new System.Drawing.Size(158, 36);
            this.wrapLastName.TabIndex = 6;
            // 
            // txtMasterLastName
            // 
            this.txtMasterLastName.Location = new System.Drawing.Point(14, 6);
            this.txtMasterLastName.Name = "txtMasterLastName";
            this.txtMasterLastName.Size = new System.Drawing.Size(130, 25);
            this.txtMasterLastName.TabIndex = 0;
            this.txtMasterLastName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // lblSpec
            // 
            this.lblSpec.AutoSize = true;
            this.lblSpec.Location = new System.Drawing.Point(18, 178);
            this.lblSpec.Name = "lblSpec";
            this.lblSpec.Size = new System.Drawing.Size(83, 15);
            this.lblSpec.TabIndex = 7;
            this.lblSpec.Text = "Спеціалізація";
            // 
            // wrapSpec
            // 
            this.wrapSpec.Controls.Add(this.cmbMasterSpecialization);
            this.wrapSpec.Location = new System.Drawing.Point(16, 198);
            this.wrapSpec.Name = "wrapSpec";
            this.wrapSpec.Size = new System.Drawing.Size(328, 36);
            this.wrapSpec.TabIndex = 8;
            // 
            // cmbMasterSpecialization
            // 
            this.cmbMasterSpecialization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMasterSpecialization.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMasterSpecialization.FormattingEnabled = true;
            this.cmbMasterSpecialization.Location = new System.Drawing.Point(14, 4);
            this.cmbMasterSpecialization.Name = "cmbMasterSpecialization";
            this.cmbMasterSpecialization.Size = new System.Drawing.Size(300, 28);
            this.cmbMasterSpecialization.TabIndex = 0;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(18, 250);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(37, 15);
            this.lblLogin.TabIndex = 9;
            this.lblLogin.Text = "Логін";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(188, 250);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(49, 15);
            this.lblPassword.TabIndex = 10;
            this.lblPassword.Text = "Пароль";
            // 
            // wrapLogin
            // 
            this.wrapLogin.Controls.Add(this.txtMasterLogin);
            this.wrapLogin.Location = new System.Drawing.Point(16, 270);
            this.wrapLogin.Name = "wrapLogin";
            this.wrapLogin.Size = new System.Drawing.Size(158, 36);
            this.wrapLogin.TabIndex = 11;
            // 
            // txtMasterLogin
            // 
            this.txtMasterLogin.Location = new System.Drawing.Point(14, 6);
            this.txtMasterLogin.Name = "txtMasterLogin";
            this.txtMasterLogin.Size = new System.Drawing.Size(130, 25);
            this.txtMasterLogin.TabIndex = 0;
            // 
            // wrapPassword
            // 
            this.wrapPassword.Controls.Add(this.txtMasterPassword);
            this.wrapPassword.Location = new System.Drawing.Point(186, 270);
            this.wrapPassword.Name = "wrapPassword";
            this.wrapPassword.Size = new System.Drawing.Size(158, 36);
            this.wrapPassword.TabIndex = 12;
            // 
            // txtMasterPassword
            // 
            this.txtMasterPassword.Location = new System.Drawing.Point(14, 6);
            this.txtMasterPassword.Name = "txtMasterPassword";
            this.txtMasterPassword.Size = new System.Drawing.Size(130, 25);
            this.txtMasterPassword.TabIndex = 0;
            this.txtMasterPassword.UseSystemPasswordChar = true;
            // 
            // lblServices
            // 
            this.lblServices.AutoSize = true;
            this.lblServices.Location = new System.Drawing.Point(18, 322);
            this.lblServices.Name = "lblServices";
            this.lblServices.Size = new System.Drawing.Size(104, 15);
            this.lblServices.TabIndex = 13;
            this.lblServices.Text = "Послуги майстра";
            // 
            // listWrap
            // 
            this.listWrap.Controls.Add(this.clbMasterServices);
            this.listWrap.Location = new System.Drawing.Point(16, 342);
            this.listWrap.Name = "listWrap";
            this.listWrap.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.listWrap.Size = new System.Drawing.Size(328, 130);
            this.listWrap.TabIndex = 14;
            // 
            // clbMasterServices
            // 
            this.clbMasterServices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbMasterServices.CheckOnClick = true;
            this.clbMasterServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbMasterServices.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clbMasterServices.FormattingEnabled = true;
            this.clbMasterServices.Location = new System.Drawing.Point(12, 10);
            this.clbMasterServices.Name = "clbMasterServices";
            this.clbMasterServices.Size = new System.Drawing.Size(304, 110);
            this.clbMasterServices.TabIndex = 0;
            // 
            // btnAddMaster
            // 
            this.btnAddMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddMaster.Location = new System.Drawing.Point(16, 490);
            this.btnAddMaster.Name = "btnAddMaster";
            this.btnAddMaster.Size = new System.Drawing.Size(158, 36);
            this.btnAddMaster.TabIndex = 15;
            this.btnAddMaster.Text = "Додати";
            this.btnAddMaster.UseVisualStyleBackColor = false;
            this.btnAddMaster.Click += new System.EventHandler(this.btnAddMaster_Click);
            // 
            // btnUpdateMaster
            // 
            this.btnUpdateMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUpdateMaster.Location = new System.Drawing.Point(186, 490);
            this.btnUpdateMaster.Name = "btnUpdateMaster";
            this.btnUpdateMaster.Size = new System.Drawing.Size(158, 36);
            this.btnUpdateMaster.TabIndex = 16;
            this.btnUpdateMaster.Text = "Редагувати";
            this.btnUpdateMaster.UseVisualStyleBackColor = false;
            this.btnUpdateMaster.Click += new System.EventHandler(this.btnUpdateMaster_Click);
            // 
            // btnDeleteMaster
            // 
            this.btnDeleteMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDeleteMaster.Location = new System.Drawing.Point(16, 536);
            this.btnDeleteMaster.Name = "btnDeleteMaster";
            this.btnDeleteMaster.Size = new System.Drawing.Size(158, 36);
            this.btnDeleteMaster.TabIndex = 17;
            this.btnDeleteMaster.Text = "Видалити";
            this.btnDeleteMaster.UseVisualStyleBackColor = false;
            this.btnDeleteMaster.Click += new System.EventHandler(this.btnDeleteMaster_Click);
            // 
            // btnSchedule
            // 
            this.btnSchedule.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSchedule.Location = new System.Drawing.Point(186, 536);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.Size = new System.Drawing.Size(158, 36);
            this.btnSchedule.TabIndex = 18;
            this.btnSchedule.Text = "Календар";
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // 
            // MastersControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.Controls.Add(this.pnlRightContainer);
            this.Controls.Add(this.spacer);
            this.Controls.Add(this.pnlLeftContainer);
            this.Name = "MastersControl";
            this.Padding = new System.Windows.Forms.Padding(20);
            this.Size = new System.Drawing.Size(1000, 640);
            this.Load += new System.EventHandler(this.MastersControl_Load);
            this.pnlRightContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasters)).EndInit();
            this.pnlLeftContainer.ResumeLayout(false);
            this.pnlLeftContainer.PerformLayout();
            this.wrapSearch.ResumeLayout(false);
            this.wrapSearch.PerformLayout();
            this.wrapFirstName.ResumeLayout(false);
            this.wrapFirstName.PerformLayout();
            this.wrapLastName.ResumeLayout(false);
            this.wrapLastName.PerformLayout();
            this.wrapSpec.ResumeLayout(false);
            this.wrapLogin.ResumeLayout(false);
            this.wrapLogin.PerformLayout();
            this.wrapPassword.ResumeLayout(false);
            this.wrapPassword.PerformLayout();
            this.listWrap.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlLeftContainer;
        private System.Windows.Forms.Panel pnlRightContainer;
        private System.Windows.Forms.Panel spacer;
        private System.Windows.Forms.DataGridView dgvMasters;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel wrapSearch;
        private System.Windows.Forms.TextBox txtSearchMaster;
        private System.Windows.Forms.Button btnSearchMaster;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Panel wrapFirstName;
        private System.Windows.Forms.TextBox txtMasterFirstName;
        private System.Windows.Forms.Panel wrapLastName;
        private System.Windows.Forms.TextBox txtMasterLastName;
        private System.Windows.Forms.Label lblSpec;
        private System.Windows.Forms.Panel wrapSpec;
        private System.Windows.Forms.ComboBox cmbMasterSpecialization;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel wrapLogin;
        private System.Windows.Forms.TextBox txtMasterLogin;
        private System.Windows.Forms.Panel wrapPassword;
        private System.Windows.Forms.TextBox txtMasterPassword;
        private System.Windows.Forms.Label lblServices;
        private System.Windows.Forms.Panel listWrap;
        private System.Windows.Forms.CheckedListBox clbMasterServices;
        private System.Windows.Forms.Button btnAddMaster;
        private System.Windows.Forms.Button btnUpdateMaster;
        private System.Windows.Forms.Button btnDeleteMaster;
        private System.Windows.Forms.Button btnSchedule;
    }
}