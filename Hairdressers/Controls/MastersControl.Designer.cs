namespace Hairdressers
{
    partial class MastersControl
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
            this.pnlLeftContainer = new System.Windows.Forms.Panel();
            this.stack = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.searchRow = new System.Windows.Forms.TableLayoutPanel();
            this.wrapSearch = new System.Windows.Forms.Panel();
            this.txtSearchMaster = new System.Windows.Forms.TextBox();
            this.btnSearchMaster = new System.Windows.Forms.Button();
            this.pairName = new System.Windows.Forms.TableLayoutPanel();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.wrapFirstName = new System.Windows.Forms.Panel();
            this.txtMasterFirstName = new System.Windows.Forms.TextBox();
            this.wrapLastName = new System.Windows.Forms.Panel();
            this.txtMasterLastName = new System.Windows.Forms.TextBox();
            this.lblSpec = new System.Windows.Forms.Label();
            this.wrapSpec = new System.Windows.Forms.Panel();
            this.cmbMasterSpecialization = new System.Windows.Forms.ComboBox();
            this.pairLogin = new System.Windows.Forms.TableLayoutPanel();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.wrapLogin = new System.Windows.Forms.Panel();
            this.txtMasterLogin = new System.Windows.Forms.TextBox();
            this.wrapPassword = new System.Windows.Forms.Panel();
            this.txtMasterPassword = new System.Windows.Forms.TextBox();
            this.lblServices = new System.Windows.Forms.Label();
            this.listWrap = new System.Windows.Forms.Panel();
            this.clbMasterServices = new System.Windows.Forms.CheckedListBox();
            this.rowTop = new System.Windows.Forms.TableLayoutPanel();
            this.btnAddMaster = new System.Windows.Forms.Button();
            this.btnUpdateMaster = new System.Windows.Forms.Button();
            this.rowBottom = new System.Windows.Forms.TableLayoutPanel();
            this.btnDeleteMaster = new System.Windows.Forms.Button();
            this.btnSchedule = new System.Windows.Forms.Button();
            this.pnlRightContainer = new System.Windows.Forms.Panel();
            this.dgvMasters = new System.Windows.Forms.DataGridView();
            this.pnlLeftContainer.SuspendLayout();
            this.stack.SuspendLayout();
            this.searchRow.SuspendLayout();
            this.wrapSearch.SuspendLayout();
            this.pairName.SuspendLayout();
            this.wrapFirstName.SuspendLayout();
            this.wrapLastName.SuspendLayout();
            this.wrapSpec.SuspendLayout();
            this.pairLogin.SuspendLayout();
            this.wrapLogin.SuspendLayout();
            this.wrapPassword.SuspendLayout();
            this.listWrap.SuspendLayout();
            this.rowTop.SuspendLayout();
            this.rowBottom.SuspendLayout();
            this.pnlRightContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasters)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeftContainer
            // 
            this.pnlLeftContainer.BackColor = System.Drawing.Color.White;
            this.pnlLeftContainer.Controls.Add(this.stack);
            this.pnlLeftContainer.Location = new System.Drawing.Point(20, 20);
            this.pnlLeftContainer.Name = "pnlLeftContainer";
            this.pnlLeftContainer.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlLeftContainer.Size = new System.Drawing.Size(360, 560);
            this.pnlLeftContainer.TabIndex = 0;
            // 
            // stack
            // 
            this.stack.BackColor = System.Drawing.Color.White;
            this.stack.ColumnCount = 1;
            this.stack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stack.Controls.Add(this.lblTitle, 0, 0);
            this.stack.Controls.Add(this.searchRow, 0, 1);
            this.stack.Controls.Add(this.pairName, 0, 2);
            this.stack.Controls.Add(this.lblSpec, 0, 3);
            this.stack.Controls.Add(this.wrapSpec, 0, 4);
            this.stack.Controls.Add(this.pairLogin, 0, 5);
            this.stack.Controls.Add(this.lblServices, 0, 6);
            this.stack.Controls.Add(this.listWrap, 0, 7);
            this.stack.Controls.Add(this.rowTop, 0, 8);
            this.stack.Controls.Add(this.rowBottom, 0, 9);
            this.stack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stack.Name = "stack";
            this.stack.RowCount = 10;
            for (int i = 0; i < 10; i++)
                this.stack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.stack.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Майстри";
            // 
            // searchRow
            // 
            this.searchRow.BackColor = System.Drawing.Color.White;
            this.searchRow.ColumnCount = 2;
            this.searchRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.searchRow.Controls.Add(this.wrapSearch, 0, 0);
            this.searchRow.Controls.Add(this.btnSearchMaster, 1, 0);
            this.searchRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this.searchRow.Name = "searchRow";
            this.searchRow.RowCount = 1;
            this.searchRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchRow.Size = new System.Drawing.Size(320, 36);
            this.searchRow.TabIndex = 1;
            // 
            // wrapSearch
            // 
            this.wrapSearch.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapSearch.Controls.Add(this.txtSearchMaster);
            this.wrapSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wrapSearch.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.wrapSearch.Name = "wrapSearch";
            this.wrapSearch.Size = new System.Drawing.Size(200, 36);
            this.wrapSearch.TabIndex = 0;
            // 
            // txtSearchMaster
            // 
            this.txtSearchMaster.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtSearchMaster.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchMaster.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearchMaster.Location = new System.Drawing.Point(14, 7);
            this.txtSearchMaster.Name = "txtSearchMaster";
            this.txtSearchMaster.Size = new System.Drawing.Size(172, 20);
            this.txtSearchMaster.TabIndex = 0;
            this.txtSearchMaster.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchMaster_KeyDown);
            // 
            // btnSearchMaster
            // 
            this.btnSearchMaster.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnSearchMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearchMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSearchMaster.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnSearchMaster.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearchMaster.Name = "btnSearchMaster";
            this.btnSearchMaster.Size = new System.Drawing.Size(110, 36);
            this.btnSearchMaster.TabIndex = 1;
            this.btnSearchMaster.Text = "Пошук";
            this.btnSearchMaster.UseVisualStyleBackColor = false;
            this.btnSearchMaster.Click += new System.EventHandler(this.btnSearchMaster_Click);
            // 
            // pairName
            // 
            this.pairName.AutoSize = true;
            this.pairName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pairName.BackColor = System.Drawing.Color.White;
            this.pairName.ColumnCount = 2;
            this.pairName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pairName.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pairName.Controls.Add(this.lblFirstName, 0, 0);
            this.pairName.Controls.Add(this.lblLastName, 1, 0);
            this.pairName.Controls.Add(this.wrapFirstName, 0, 1);
            this.pairName.Controls.Add(this.wrapLastName, 1, 1);
            this.pairName.Dock = System.Windows.Forms.DockStyle.Top;
            this.pairName.Margin = new System.Windows.Forms.Padding(0);
            this.pairName.Name = "pairName";
            this.pairName.RowCount = 2;
            this.pairName.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.pairName.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.pairName.Size = new System.Drawing.Size(320, 70);
            this.pairName.TabIndex = 2;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblFirstName.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.TabIndex = 0;
            this.lblFirstName.Text = "Ім\'я";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblLastName.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.TabIndex = 1;
            this.lblLastName.Text = "Прізвище";
            // 
            // wrapFirstName
            // 
            this.wrapFirstName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapFirstName.Controls.Add(this.txtMasterFirstName);
            this.wrapFirstName.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapFirstName.Margin = new System.Windows.Forms.Padding(0, 0, 6, 10);
            this.wrapFirstName.Name = "wrapFirstName";
            this.wrapFirstName.Size = new System.Drawing.Size(154, 36);
            this.wrapFirstName.TabIndex = 2;
            // 
            // txtMasterFirstName
            // 
            this.txtMasterFirstName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtMasterFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMasterFirstName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMasterFirstName.Location = new System.Drawing.Point(14, 7);
            this.txtMasterFirstName.Name = "txtMasterFirstName";
            this.txtMasterFirstName.Size = new System.Drawing.Size(126, 20);
            this.txtMasterFirstName.TabIndex = 0;
            this.txtMasterFirstName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // wrapLastName
            // 
            this.wrapLastName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapLastName.Controls.Add(this.txtMasterLastName);
            this.wrapLastName.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapLastName.Margin = new System.Windows.Forms.Padding(6, 0, 0, 10);
            this.wrapLastName.Name = "wrapLastName";
            this.wrapLastName.Size = new System.Drawing.Size(154, 36);
            this.wrapLastName.TabIndex = 3;
            // 
            // txtMasterLastName
            // 
            this.txtMasterLastName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtMasterLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMasterLastName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMasterLastName.Location = new System.Drawing.Point(14, 7);
            this.txtMasterLastName.Name = "txtMasterLastName";
            this.txtMasterLastName.Size = new System.Drawing.Size(126, 20);
            this.txtMasterLastName.TabIndex = 0;
            this.txtMasterLastName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // lblSpec
            // 
            this.lblSpec.AutoSize = true;
            this.lblSpec.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSpec.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblSpec.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblSpec.Name = "lblSpec";
            this.lblSpec.TabIndex = 3;
            this.lblSpec.Text = "Спеціалізація";
            // 
            // wrapSpec
            // 
            this.wrapSpec.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapSpec.Controls.Add(this.cmbMasterSpecialization);
            this.wrapSpec.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapSpec.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.wrapSpec.Name = "wrapSpec";
            this.wrapSpec.Size = new System.Drawing.Size(320, 36);
            this.wrapSpec.TabIndex = 4;
            // 
            // cmbMasterSpecialization
            // 
            this.cmbMasterSpecialization.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.cmbMasterSpecialization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMasterSpecialization.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbMasterSpecialization.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbMasterSpecialization.FormattingEnabled = true;
            this.cmbMasterSpecialization.Location = new System.Drawing.Point(14, 3);
            this.cmbMasterSpecialization.Name = "cmbMasterSpecialization";
            this.cmbMasterSpecialization.Size = new System.Drawing.Size(292, 28);
            this.cmbMasterSpecialization.TabIndex = 0;
            // 
            // pairLogin
            // 
            this.pairLogin.AutoSize = true;
            this.pairLogin.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pairLogin.BackColor = System.Drawing.Color.White;
            this.pairLogin.ColumnCount = 2;
            this.pairLogin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pairLogin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pairLogin.Controls.Add(this.lblLogin, 0, 0);
            this.pairLogin.Controls.Add(this.lblPassword, 1, 0);
            this.pairLogin.Controls.Add(this.wrapLogin, 0, 1);
            this.pairLogin.Controls.Add(this.wrapPassword, 1, 1);
            this.pairLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.pairLogin.Margin = new System.Windows.Forms.Padding(0);
            this.pairLogin.Name = "pairLogin";
            this.pairLogin.RowCount = 2;
            this.pairLogin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.pairLogin.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.pairLogin.Size = new System.Drawing.Size(320, 70);
            this.pairLogin.TabIndex = 5;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblLogin.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.TabIndex = 0;
            this.lblLogin.Text = "Логін";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.TabIndex = 1;
            this.lblPassword.Text = "Пароль";
            // 
            // wrapLogin
            // 
            this.wrapLogin.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapLogin.Controls.Add(this.txtMasterLogin);
            this.wrapLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapLogin.Margin = new System.Windows.Forms.Padding(0, 0, 6, 10);
            this.wrapLogin.Name = "wrapLogin";
            this.wrapLogin.Size = new System.Drawing.Size(154, 36);
            this.wrapLogin.TabIndex = 2;
            // 
            // txtMasterLogin
            // 
            this.txtMasterLogin.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtMasterLogin.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMasterLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMasterLogin.Location = new System.Drawing.Point(14, 7);
            this.txtMasterLogin.Name = "txtMasterLogin";
            this.txtMasterLogin.Size = new System.Drawing.Size(126, 20);
            this.txtMasterLogin.TabIndex = 0;
            // 
            // wrapPassword
            // 
            this.wrapPassword.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapPassword.Controls.Add(this.txtMasterPassword);
            this.wrapPassword.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapPassword.Margin = new System.Windows.Forms.Padding(6, 0, 0, 10);
            this.wrapPassword.Name = "wrapPassword";
            this.wrapPassword.Size = new System.Drawing.Size(154, 36);
            this.wrapPassword.TabIndex = 3;
            // 
            // txtMasterPassword
            // 
            this.txtMasterPassword.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtMasterPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMasterPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtMasterPassword.Location = new System.Drawing.Point(14, 7);
            this.txtMasterPassword.Name = "txtMasterPassword";
            this.txtMasterPassword.Size = new System.Drawing.Size(126, 20);
            this.txtMasterPassword.TabIndex = 0;
            this.txtMasterPassword.UseSystemPasswordChar = true;
            // 
            // lblServices
            // 
            this.lblServices.AutoSize = true;
            this.lblServices.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblServices.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblServices.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblServices.Name = "lblServices";
            this.lblServices.TabIndex = 6;
            this.lblServices.Text = "Послуги майстра";
            // 
            // listWrap
            // 
            this.listWrap.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.listWrap.Controls.Add(this.clbMasterServices);
            this.listWrap.Dock = System.Windows.Forms.DockStyle.Top;
            this.listWrap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.listWrap.Name = "listWrap";
            this.listWrap.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.listWrap.Size = new System.Drawing.Size(320, 112);
            this.listWrap.TabIndex = 7;
            // 
            // clbMasterServices
            // 
            this.clbMasterServices.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.clbMasterServices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbMasterServices.CheckOnClick = true;
            this.clbMasterServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbMasterServices.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clbMasterServices.FormattingEnabled = true;
            this.clbMasterServices.Name = "clbMasterServices";
            this.clbMasterServices.TabIndex = 0;
            // 
            // rowTop
            // 
            this.rowTop.BackColor = System.Drawing.Color.White;
            this.rowTop.ColumnCount = 2;
            this.rowTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rowTop.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rowTop.Controls.Add(this.btnAddMaster, 0, 0);
            this.rowTop.Controls.Add(this.btnUpdateMaster, 1, 0);
            this.rowTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowTop.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.rowTop.Name = "rowTop";
            this.rowTop.RowCount = 1;
            this.rowTop.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowTop.Size = new System.Drawing.Size(320, 36);
            this.rowTop.TabIndex = 8;
            // 
            // btnAddMaster
            // 
            this.btnAddMaster.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnAddMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAddMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddMaster.ForeColor = System.Drawing.Color.White;
            this.btnAddMaster.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnAddMaster.Name = "btnAddMaster";
            this.btnAddMaster.TabIndex = 0;
            this.btnAddMaster.Text = "Додати";
            this.btnAddMaster.UseVisualStyleBackColor = false;
            this.btnAddMaster.Click += new System.EventHandler(this.btnAddMaster_Click);
            // 
            // btnUpdateMaster
            // 
            this.btnUpdateMaster.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnUpdateMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnUpdateMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUpdateMaster.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnUpdateMaster.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnUpdateMaster.Name = "btnUpdateMaster";
            this.btnUpdateMaster.TabIndex = 1;
            this.btnUpdateMaster.Text = "Редагувати";
            this.btnUpdateMaster.UseVisualStyleBackColor = false;
            this.btnUpdateMaster.Click += new System.EventHandler(this.btnUpdateMaster_Click);
            // 
            // rowBottom
            // 
            this.rowBottom.BackColor = System.Drawing.Color.White;
            this.rowBottom.ColumnCount = 2;
            this.rowBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rowBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.rowBottom.Controls.Add(this.btnDeleteMaster, 0, 0);
            this.rowBottom.Controls.Add(this.btnSchedule, 1, 0);
            this.rowBottom.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowBottom.Margin = new System.Windows.Forms.Padding(0);
            this.rowBottom.Name = "rowBottom";
            this.rowBottom.RowCount = 1;
            this.rowBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowBottom.Size = new System.Drawing.Size(320, 36);
            this.rowBottom.TabIndex = 9;
            // 
            // btnDeleteMaster
            // 
            this.btnDeleteMaster.BackColor = System.Drawing.Color.FromArgb(254, 238, 238);
            this.btnDeleteMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteMaster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteMaster.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDeleteMaster.ForeColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.btnDeleteMaster.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnDeleteMaster.Name = "btnDeleteMaster";
            this.btnDeleteMaster.TabIndex = 0;
            this.btnDeleteMaster.Text = "Видалити";
            this.btnDeleteMaster.UseVisualStyleBackColor = false;
            this.btnDeleteMaster.Click += new System.EventHandler(this.btnDeleteMaster_Click);
            // 
            // btnSchedule
            // 
            this.btnSchedule.BackColor = System.Drawing.Color.FromArgb(232, 246, 238);
            this.btnSchedule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSchedule.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSchedule.ForeColor = System.Drawing.Color.FromArgb(34, 139, 84);
            this.btnSchedule.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnSchedule.Name = "btnSchedule";
            this.btnSchedule.TabIndex = 1;
            this.btnSchedule.Text = "Календар";
            this.btnSchedule.UseVisualStyleBackColor = false;
            this.btnSchedule.Click += new System.EventHandler(this.btnSchedule_Click);
            // 
            // pnlRightContainer
            // 
            this.pnlRightContainer.BackColor = System.Drawing.Color.White;
            this.pnlRightContainer.Controls.Add(this.dgvMasters);
            this.pnlRightContainer.Location = new System.Drawing.Point(400, 20);
            this.pnlRightContainer.Name = "pnlRightContainer";
            this.pnlRightContainer.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRightContainer.Size = new System.Drawing.Size(676, 560);
            this.pnlRightContainer.TabIndex = 1;
            // 
            // dgvMasters
            // 
            this.dgvMasters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMasters.Name = "dgvMasters";
            this.dgvMasters.TabIndex = 0;
            this.dgvMasters.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMasters_CellClick);
            // 
            // MastersControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.Controls.Add(this.pnlLeftContainer);
            this.Controls.Add(this.pnlRightContainer);
            this.Name = "MastersControl";
            this.Size = new System.Drawing.Size(1096, 600);
            this.Load += new System.EventHandler(this.MastersControl_Load);
            this.pnlLeftContainer.ResumeLayout(false);
            this.stack.ResumeLayout(false);
            this.stack.PerformLayout();
            this.searchRow.ResumeLayout(false);
            this.wrapSearch.ResumeLayout(false);
            this.wrapSearch.PerformLayout();
            this.pairName.ResumeLayout(false);
            this.pairName.PerformLayout();
            this.wrapFirstName.ResumeLayout(false);
            this.wrapFirstName.PerformLayout();
            this.wrapLastName.ResumeLayout(false);
            this.wrapLastName.PerformLayout();
            this.wrapSpec.ResumeLayout(false);
            this.pairLogin.ResumeLayout(false);
            this.pairLogin.PerformLayout();
            this.wrapLogin.ResumeLayout(false);
            this.wrapLogin.PerformLayout();
            this.wrapPassword.ResumeLayout(false);
            this.wrapPassword.PerformLayout();
            this.listWrap.ResumeLayout(false);
            this.rowTop.ResumeLayout(false);
            this.rowBottom.ResumeLayout(false);
            this.pnlRightContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMasters)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeftContainer, pnlRightContainer;
        private System.Windows.Forms.TableLayoutPanel stack, searchRow, pairName, pairLogin, rowTop, rowBottom;
        private System.Windows.Forms.DataGridView dgvMasters;
        private System.Windows.Forms.Label lblTitle, lblFirstName, lblLastName, lblSpec, lblLogin, lblPassword, lblServices;
        private System.Windows.Forms.Panel wrapSearch, wrapFirstName, wrapLastName, wrapSpec, wrapLogin, wrapPassword, listWrap;
        private System.Windows.Forms.TextBox txtSearchMaster, txtMasterFirstName, txtMasterLastName, txtMasterLogin, txtMasterPassword;
        private System.Windows.Forms.ComboBox cmbMasterSpecialization;
        private System.Windows.Forms.CheckedListBox clbMasterServices;
        private System.Windows.Forms.Button btnSearchMaster, btnAddMaster, btnUpdateMaster, btnDeleteMaster, btnSchedule;
    }
}