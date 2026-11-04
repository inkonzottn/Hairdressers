namespace Hairdressers
{
    partial class AdminMasterScheduleForm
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
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblMasterName = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.calendar = new Hairdressers.MiniCalendar();
            this.chkIsWorking = new System.Windows.Forms.CheckBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.lblEnd = new System.Windows.Forms.Label();
            this.wrapStart = new System.Windows.Forms.Panel();
            this.txtStart = new System.Windows.Forms.MaskedTextBox();
            this.wrapEnd = new System.Windows.Forms.Panel();
            this.txtEnd = new System.Windows.Forms.MaskedTextBox();
            this.btnSaveDay = new System.Windows.Forms.Button();
            this.btnGenerateMonth = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.lblSelectedDate = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.pnlRoot.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.wrapStart.SuspendLayout();
            this.wrapEnd.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.Controls.Add(this.pnlLeft);
            this.pnlRoot.Controls.Add(this.pnlRight);
            this.pnlRoot.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pnlRoot.Location = new System.Drawing.Point(0, 64);
            this.pnlRoot.Size = new System.Drawing.Size(900, 656);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlLeft
            // 
            this.pnlLeft.Controls.Add(this.lblMasterName);
            this.pnlLeft.Controls.Add(this.lblSubtitle);
            this.pnlLeft.Controls.Add(this.calendar);
            this.pnlLeft.Controls.Add(this.chkIsWorking);
            this.pnlLeft.Controls.Add(this.lblStart);
            this.pnlLeft.Controls.Add(this.lblEnd);
            this.pnlLeft.Controls.Add(this.wrapStart);
            this.pnlLeft.Controls.Add(this.wrapEnd);
            this.pnlLeft.Controls.Add(this.btnSaveDay);
            this.pnlLeft.Controls.Add(this.btnGenerateMonth);
            this.pnlLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Location = new System.Drawing.Point(20, 20);
            this.pnlLeft.Size = new System.Drawing.Size(300, 616);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.TabIndex = 0;
            // 
            // lblMasterName
            // 
            this.lblMasterName.AutoSize = true;
            this.lblMasterName.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblMasterName.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblMasterName.Location = new System.Drawing.Point(20, 16);
            this.lblMasterName.Text = "Майстер";
            this.lblMasterName.Name = "lblMasterName";
            this.lblMasterName.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblSubtitle.Location = new System.Drawing.Point(22, 48);
            this.lblSubtitle.Text = "Графік роботи";
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 1;
            // 
            // calendar
            // 
            this.calendar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.calendar.BackColor = System.Drawing.Color.White;
            this.calendar.Location = new System.Drawing.Point(20, 72);
            this.calendar.Size = new System.Drawing.Size(260, 300);
            this.calendar.Name = "calendar";
            this.calendar.TabIndex = 2;
            // 
            // chkIsWorking
            // 
            this.chkIsWorking.AutoSize = true;
            this.chkIsWorking.BackColor = System.Drawing.Color.White;
            this.chkIsWorking.Checked = true;
            this.chkIsWorking.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsWorking.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkIsWorking.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.chkIsWorking.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.chkIsWorking.Location = new System.Drawing.Point(22, 384);
            this.chkIsWorking.Text = "Робочий день";
            this.chkIsWorking.Name = "chkIsWorking";
            this.chkIsWorking.TabIndex = 3;
            this.chkIsWorking.CheckedChanged += new System.EventHandler(this.chkIsWorking_CheckedChanged);
            // 
            // lblStart
            // 
            this.lblStart.AutoSize = true;
            this.lblStart.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStart.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblStart.Location = new System.Drawing.Point(22, 414);
            this.lblStart.Text = "Початок";
            this.lblStart.Name = "lblStart";
            this.lblStart.TabIndex = 4;
            // 
            // lblEnd
            // 
            this.lblEnd.AutoSize = true;
            this.lblEnd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEnd.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblEnd.Location = new System.Drawing.Point(158, 414);
            this.lblEnd.Text = "Кінець";
            this.lblEnd.Name = "lblEnd";
            this.lblEnd.TabIndex = 5;
            // 
            // wrapStart
            // 
            this.wrapStart.Controls.Add(this.txtStart);
            this.wrapStart.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.wrapStart.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapStart.Location = new System.Drawing.Point(20, 436);
            this.wrapStart.Size = new System.Drawing.Size(124, 44);
            this.wrapStart.Name = "wrapStart";
            this.wrapStart.TabIndex = 6;
            // 
            // txtStart
            // 
            this.txtStart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtStart.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtStart.Location = new System.Drawing.Point(14, 12);
            this.txtStart.Mask = "00:00";
            this.txtStart.Size = new System.Drawing.Size(96, 20);
            this.txtStart.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtStart.Name = "txtStart";
            this.txtStart.TabIndex = 0;
            this.txtStart.TextChanged += new System.EventHandler(this.txtTime_TextChanged);
            // 
            // wrapEnd
            // 
            this.wrapEnd.Controls.Add(this.txtEnd);
            this.wrapEnd.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.wrapEnd.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapEnd.Location = new System.Drawing.Point(156, 436);
            this.wrapEnd.Size = new System.Drawing.Size(124, 44);
            this.wrapEnd.Name = "wrapEnd";
            this.wrapEnd.TabIndex = 7;
            // 
            // txtEnd
            // 
            this.txtEnd.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEnd.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEnd.Location = new System.Drawing.Point(14, 12);
            this.txtEnd.Mask = "00:00";
            this.txtEnd.Size = new System.Drawing.Size(96, 20);
            this.txtEnd.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEnd.Name = "txtEnd";
            this.txtEnd.TabIndex = 0;
            this.txtEnd.TextChanged += new System.EventHandler(this.txtTime_TextChanged);
            // 
            // btnSaveDay
            // 
            this.btnSaveDay.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnSaveDay.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSaveDay.Location = new System.Drawing.Point(20, 492);
            this.btnSaveDay.Size = new System.Drawing.Size(260, 44);
            this.btnSaveDay.Text = "Зберегти день";
            this.btnSaveDay.Name = "btnSaveDay";
            this.btnSaveDay.TabIndex = 8;
            this.btnSaveDay.UseVisualStyleBackColor = false;
            this.btnSaveDay.Click += new System.EventHandler(this.BtnSaveDay_Click);
            // 
            // btnGenerateMonth
            // 
            this.btnGenerateMonth.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnGenerateMonth.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnGenerateMonth.Location = new System.Drawing.Point(20, 546);
            this.btnGenerateMonth.Size = new System.Drawing.Size(260, 44);
            this.btnGenerateMonth.Text = "Згенерувати графік на місяць";
            this.btnGenerateMonth.Name = "btnGenerateMonth";
            this.btnGenerateMonth.TabIndex = 9;
            this.btnGenerateMonth.UseVisualStyleBackColor = false;
            this.btnGenerateMonth.Click += new System.EventHandler(this.BtnGenerateMonth_Click);
            // 
            // pnlRight
            // 
            this.pnlRight.Controls.Add(this.dgvAppointments);
            this.pnlRight.Controls.Add(this.lblEmpty);
            this.pnlRight.Controls.Add(this.lblSelectedDate);
            this.pnlRight.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Location = new System.Drawing.Point(340, 20);
            this.pnlRight.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlRight.Size = new System.Drawing.Size(540, 616);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.TabIndex = 1;
            // 
            // dgvAppointments
            // 
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToResizeRows = false;
            this.dgvAppointments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.Size = new System.Drawing.Size(500, 528);
            this.dgvAppointments.Name = "dgvAppointments";
            this.dgvAppointments.TabIndex = 0;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            // 
            // lblEmpty
            // 
            this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(140, 144, 160);
            this.lblEmpty.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblEmpty.Size = new System.Drawing.Size(500, 44);
            this.lblEmpty.Text = "Записів на цей день немає";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEmpty.Visible = false;
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.TabIndex = 1;
            // 
            // lblSelectedDate
            // 
            this.lblSelectedDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedDate.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblSelectedDate.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblSelectedDate.Size = new System.Drawing.Size(500, 48);
            this.lblSelectedDate.Text = "Записи";
            this.lblSelectedDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSelectedDate.Name = "lblSelectedDate";
            this.lblSelectedDate.TabIndex = 2;
            // 
            // AdminMasterScheduleForm
            // 
            this.Controls.Add(this.pnlRoot);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 720);
            this.KeyPreview = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Розклад майстра";
            this.Name = "AdminMasterScheduleForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AdminMasterScheduleForm_KeyDown);
            this.pnlRight.ResumeLayout(false);
            this.wrapEnd.ResumeLayout(false);
            this.wrapStart.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlRoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblMasterName;
        private System.Windows.Forms.Label lblSubtitle;
        private Hairdressers.MiniCalendar calendar;
        private System.Windows.Forms.CheckBox chkIsWorking;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblEnd;
        private System.Windows.Forms.Panel wrapStart;
        private System.Windows.Forms.MaskedTextBox txtStart;
        private System.Windows.Forms.Panel wrapEnd;
        private System.Windows.Forms.MaskedTextBox txtEnd;
        private System.Windows.Forms.Button btnSaveDay;
        private System.Windows.Forms.Button btnGenerateMonth;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.Label lblSelectedDate;
    }
}