namespace Hairdressers
{
    partial class ClientsControl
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
            this.txtSearchClient = new System.Windows.Forms.TextBox();
            this.btnSearchClient = new System.Windows.Forms.Button();
            this.lblFirst = new System.Windows.Forms.Label();
            this.wrapFirst = new System.Windows.Forms.Panel();
            this.txtClientFirstName = new System.Windows.Forms.TextBox();
            this.lblLast = new System.Windows.Forms.Label();
            this.wrapLast = new System.Windows.Forms.Panel();
            this.txtClientLastName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.wrapPhone = new System.Windows.Forms.Panel();
            this.txtClientPhoneNumber = new System.Windows.Forms.MaskedTextBox();
            this.btnAddClient = new System.Windows.Forms.Button();
            this.btnUpdateClient = new System.Windows.Forms.Button();
            this.btnViewAppointments = new System.Windows.Forms.Button();
            this.bottomRow = new System.Windows.Forms.TableLayoutPanel();
            this.btnDeleteClient = new System.Windows.Forms.Button();
            this.btnCreateAppointment = new System.Windows.Forms.Button();
            this.pnlRightContainer = new System.Windows.Forms.Panel();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.pnlLeftContainer.SuspendLayout();
            this.stack.SuspendLayout();
            this.searchRow.SuspendLayout();
            this.wrapSearch.SuspendLayout();
            this.wrapFirst.SuspendLayout();
            this.wrapLast.SuspendLayout();
            this.wrapPhone.SuspendLayout();
            this.bottomRow.SuspendLayout();
            this.pnlRightContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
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
            this.stack.Controls.Add(this.lblFirst, 0, 2);
            this.stack.Controls.Add(this.wrapFirst, 0, 3);
            this.stack.Controls.Add(this.lblLast, 0, 4);
            this.stack.Controls.Add(this.wrapLast, 0, 5);
            this.stack.Controls.Add(this.lblPhone, 0, 6);
            this.stack.Controls.Add(this.wrapPhone, 0, 7);
            this.stack.Controls.Add(this.btnAddClient, 0, 8);
            this.stack.Controls.Add(this.btnUpdateClient, 0, 9);
            this.stack.Controls.Add(this.btnViewAppointments, 0, 10);
            this.stack.Controls.Add(this.bottomRow, 0, 11);
            this.stack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stack.Location = new System.Drawing.Point(20, 16);
            this.stack.Name = "stack";
            this.stack.RowCount = 12;
            for (int i = 0; i < 12; i++)
                this.stack.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.stack.Size = new System.Drawing.Size(320, 528);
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
            this.lblTitle.Text = "Клієнти";
            // 
            // searchRow
            // 
            this.searchRow.BackColor = System.Drawing.Color.White;
            this.searchRow.ColumnCount = 2;
            this.searchRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.searchRow.Controls.Add(this.wrapSearch, 0, 0);
            this.searchRow.Controls.Add(this.btnSearchClient, 1, 0);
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
            this.wrapSearch.Controls.Add(this.txtSearchClient);
            this.wrapSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.wrapSearch.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.wrapSearch.Name = "wrapSearch";
            this.wrapSearch.Size = new System.Drawing.Size(200, 36);
            this.wrapSearch.TabIndex = 0;
            // 
            // txtSearchClient
            // 
            this.txtSearchClient.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtSearchClient.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchClient.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearchClient.Location = new System.Drawing.Point(14, 7);
            this.txtSearchClient.Name = "txtSearchClient";
            this.txtSearchClient.Size = new System.Drawing.Size(172, 20);
            this.txtSearchClient.TabIndex = 0;
            this.txtSearchClient.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearchClient_KeyDown);
            // 
            // btnSearchClient
            // 
            this.btnSearchClient.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnSearchClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSearchClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchClient.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSearchClient.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnSearchClient.Margin = new System.Windows.Forms.Padding(0);
            this.btnSearchClient.Name = "btnSearchClient";
            this.btnSearchClient.Size = new System.Drawing.Size(110, 36);
            this.btnSearchClient.TabIndex = 1;
            this.btnSearchClient.Text = "Пошук";
            this.btnSearchClient.UseVisualStyleBackColor = false;
            this.btnSearchClient.Click += new System.EventHandler(this.btnSearchClient_Click);
            // 
            // lblFirst
            // 
            this.lblFirst.AutoSize = true;
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFirst.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblFirst.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.TabIndex = 2;
            this.lblFirst.Text = "Ім\'я";
            // 
            // wrapFirst
            // 
            this.wrapFirst.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapFirst.Controls.Add(this.txtClientFirstName);
            this.wrapFirst.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapFirst.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.wrapFirst.Name = "wrapFirst";
            this.wrapFirst.Size = new System.Drawing.Size(320, 36);
            this.wrapFirst.TabIndex = 3;
            // 
            // txtClientFirstName
            // 
            this.txtClientFirstName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtClientFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClientFirstName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClientFirstName.Location = new System.Drawing.Point(14, 7);
            this.txtClientFirstName.Name = "txtClientFirstName";
            this.txtClientFirstName.Size = new System.Drawing.Size(292, 20);
            this.txtClientFirstName.TabIndex = 0;
            this.txtClientFirstName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // lblLast
            // 
            this.lblLast.AutoSize = true;
            this.lblLast.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblLast.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblLast.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblLast.Name = "lblLast";
            this.lblLast.TabIndex = 4;
            this.lblLast.Text = "Прізвище";
            // 
            // wrapLast
            // 
            this.wrapLast.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapLast.Controls.Add(this.txtClientLastName);
            this.wrapLast.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapLast.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.wrapLast.Name = "wrapLast";
            this.wrapLast.Size = new System.Drawing.Size(320, 36);
            this.wrapLast.TabIndex = 5;
            // 
            // txtClientLastName
            // 
            this.txtClientLastName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtClientLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClientLastName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClientLastName.Location = new System.Drawing.Point(14, 7);
            this.txtClientLastName.Name = "txtClientLastName";
            this.txtClientLastName.Size = new System.Drawing.Size(292, 20);
            this.txtClientLastName.TabIndex = 0;
            this.txtClientLastName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.OnlyLetters_KeyPress);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.TabIndex = 6;
            this.lblPhone.Text = "Телефон";
            // 
            // wrapPhone
            // 
            this.wrapPhone.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapPhone.Controls.Add(this.txtClientPhoneNumber);
            this.wrapPhone.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapPhone.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.wrapPhone.Name = "wrapPhone";
            this.wrapPhone.Size = new System.Drawing.Size(320, 36);
            this.wrapPhone.TabIndex = 7;
            // 
            // txtClientPhoneNumber
            // 
            this.txtClientPhoneNumber.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtClientPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtClientPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClientPhoneNumber.Location = new System.Drawing.Point(14, 7);
            this.txtClientPhoneNumber.Mask = "+38 (000) 000-00-00";
            this.txtClientPhoneNumber.Name = "txtClientPhoneNumber";
            this.txtClientPhoneNumber.Size = new System.Drawing.Size(292, 20);
            this.txtClientPhoneNumber.TabIndex = 0;
            // 
            // btnAddClient
            // 
            this.btnAddClient.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnAddClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClient.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAddClient.ForeColor = System.Drawing.Color.White;
            this.btnAddClient.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(320, 36);
            this.btnAddClient.TabIndex = 8;
            this.btnAddClient.Text = "Додати";
            this.btnAddClient.UseVisualStyleBackColor = false;
            this.btnAddClient.Click += new System.EventHandler(this.btnAddClient_Click);
            // 
            // btnUpdateClient
            // 
            this.btnUpdateClient.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnUpdateClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUpdateClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateClient.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUpdateClient.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnUpdateClient.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnUpdateClient.Name = "btnUpdateClient";
            this.btnUpdateClient.Size = new System.Drawing.Size(320, 36);
            this.btnUpdateClient.TabIndex = 9;
            this.btnUpdateClient.Text = "Редагувати";
            this.btnUpdateClient.UseVisualStyleBackColor = false;
            this.btnUpdateClient.Click += new System.EventHandler(this.btnUpdateClient_Click);
            // 
            // btnViewAppointments
            // 
            this.btnViewAppointments.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.btnViewAppointments.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnViewAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewAppointments.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnViewAppointments.ForeColor = System.Drawing.Color.FromArgb(60, 64, 80);
            this.btnViewAppointments.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnViewAppointments.Name = "btnViewAppointments";
            this.btnViewAppointments.Size = new System.Drawing.Size(320, 36);
            this.btnViewAppointments.TabIndex = 10;
            this.btnViewAppointments.Text = "Записи клієнта";
            this.btnViewAppointments.UseVisualStyleBackColor = false;
            this.btnViewAppointments.Click += new System.EventHandler(this.btnViewAppointments_Click);
            // 
            // bottomRow
            // 
            this.bottomRow.BackColor = System.Drawing.Color.White;
            this.bottomRow.ColumnCount = 2;
            this.bottomRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.bottomRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.bottomRow.Controls.Add(this.btnDeleteClient, 0, 0);
            this.bottomRow.Controls.Add(this.btnCreateAppointment, 1, 0);
            this.bottomRow.Dock = System.Windows.Forms.DockStyle.Top;
            this.bottomRow.Margin = new System.Windows.Forms.Padding(0);
            this.bottomRow.Name = "bottomRow";
            this.bottomRow.RowCount = 1;
            this.bottomRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bottomRow.Size = new System.Drawing.Size(320, 36);
            this.bottomRow.TabIndex = 11;
            // 
            // btnDeleteClient
            // 
            this.btnDeleteClient.BackColor = System.Drawing.Color.FromArgb(254, 238, 238);
            this.btnDeleteClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDeleteClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteClient.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDeleteClient.ForeColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.btnDeleteClient.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.btnDeleteClient.Name = "btnDeleteClient";
            this.btnDeleteClient.Size = new System.Drawing.Size(155, 36);
            this.btnDeleteClient.TabIndex = 0;
            this.btnDeleteClient.Text = "Видалити";
            this.btnDeleteClient.UseVisualStyleBackColor = false;
            this.btnDeleteClient.Click += new System.EventHandler(this.btnDeleteClient_Click);
            // 
            // btnCreateAppointment
            // 
            this.btnCreateAppointment.BackColor = System.Drawing.Color.FromArgb(232, 246, 238);
            this.btnCreateAppointment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCreateAppointment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateAppointment.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCreateAppointment.ForeColor = System.Drawing.Color.FromArgb(34, 139, 84);
            this.btnCreateAppointment.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.btnCreateAppointment.Name = "btnCreateAppointment";
            this.btnCreateAppointment.Size = new System.Drawing.Size(155, 36);
            this.btnCreateAppointment.TabIndex = 1;
            this.btnCreateAppointment.Text = "Запис";
            this.btnCreateAppointment.UseVisualStyleBackColor = false;
            this.btnCreateAppointment.Click += new System.EventHandler(this.btnCreateAppointment_Click);
            // 
            // pnlRightContainer
            // 
            this.pnlRightContainer.BackColor = System.Drawing.Color.White;
            this.pnlRightContainer.Controls.Add(this.dgvClients);
            this.pnlRightContainer.Location = new System.Drawing.Point(400, 20);
            this.pnlRightContainer.Name = "pnlRightContainer";
            this.pnlRightContainer.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRightContainer.Size = new System.Drawing.Size(676, 560);
            this.pnlRightContainer.TabIndex = 1;
            // 
            // dgvClients
            // 
            this.dgvClients.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.TabIndex = 0;
            this.dgvClients.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClients_CellClick);
            this.dgvClients.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvClients_DataBindingComplete);
            // 
            // ClientsControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.Controls.Add(this.pnlLeftContainer);
            this.Controls.Add(this.pnlRightContainer);
            this.Name = "ClientsControl";
            this.Size = new System.Drawing.Size(1096, 600);
            this.pnlLeftContainer.ResumeLayout(false);
            this.stack.ResumeLayout(false);
            this.stack.PerformLayout();
            this.searchRow.ResumeLayout(false);
            this.wrapSearch.ResumeLayout(false);
            this.wrapSearch.PerformLayout();
            this.wrapFirst.ResumeLayout(false);
            this.wrapFirst.PerformLayout();
            this.wrapLast.ResumeLayout(false);
            this.wrapLast.PerformLayout();
            this.wrapPhone.ResumeLayout(false);
            this.wrapPhone.PerformLayout();
            this.bottomRow.ResumeLayout(false);
            this.pnlRightContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLeftContainer;
        private System.Windows.Forms.TableLayoutPanel stack;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel searchRow;
        private System.Windows.Forms.Panel wrapSearch;
        private System.Windows.Forms.TextBox txtSearchClient;
        private System.Windows.Forms.Button btnSearchClient;
        private System.Windows.Forms.Label lblFirst;
        private System.Windows.Forms.Panel wrapFirst;
        private System.Windows.Forms.TextBox txtClientFirstName;
        private System.Windows.Forms.Label lblLast;
        private System.Windows.Forms.Panel wrapLast;
        private System.Windows.Forms.TextBox txtClientLastName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Panel wrapPhone;
        private System.Windows.Forms.MaskedTextBox txtClientPhoneNumber;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnUpdateClient;
        private System.Windows.Forms.Button btnViewAppointments;
        private System.Windows.Forms.TableLayoutPanel bottomRow;
        private System.Windows.Forms.Button btnDeleteClient;
        private System.Windows.Forms.Button btnCreateAppointment;
        private System.Windows.Forms.Panel pnlRightContainer;
        private System.Windows.Forms.DataGridView dgvClients;
    }
}