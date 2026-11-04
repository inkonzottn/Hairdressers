namespace Hairdressers
{
    partial class CreateAppointmentForm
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
            this.lblService = new System.Windows.Forms.Label();
            this.wrapService = new System.Windows.Forms.Panel();
            this.cmbServices = new System.Windows.Forms.ComboBox();
            this.lblServiceInfo = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.wrapDate = new System.Windows.Forms.Panel();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblMasters = new System.Windows.Forms.Label();
            this.wrapMasters = new System.Windows.Forms.Panel();
            this.pnlMasters = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSlots = new System.Windows.Forms.Label();
            this.wrapSlots = new System.Windows.Forms.Panel();
            this.lstAvailableSlots = new System.Windows.Forms.ListBox();
            this.btnBook = new System.Windows.Forms.Button();
            this.pnlRoot.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.wrapService.SuspendLayout();
            this.wrapDate.SuspendLayout();
            this.wrapMasters.SuspendLayout();
            this.wrapSlots.SuspendLayout();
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
            this.pnlRoot.Size = new System.Drawing.Size(460, 596);
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblService);
            this.pnlCard.Controls.Add(this.wrapService);
            this.pnlCard.Controls.Add(this.lblServiceInfo);
            this.pnlCard.Controls.Add(this.lblDate);
            this.pnlCard.Controls.Add(this.wrapDate);
            this.pnlCard.Controls.Add(this.lblMasters);
            this.pnlCard.Controls.Add(this.wrapMasters);
            this.pnlCard.Controls.Add(this.lblSlots);
            this.pnlCard.Controls.Add(this.wrapSlots);
            this.pnlCard.Controls.Add(this.btnBook);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Location = new System.Drawing.Point(16, 16);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(428, 564);
            this.pnlCard.TabIndex = 0;
            // 
            // lblService
            // 
            this.lblService.AutoSize = true;
            this.lblService.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblService.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblService.Location = new System.Drawing.Point(20, 14);
            this.lblService.Name = "lblService";
            this.lblService.TabIndex = 0;
            this.lblService.Text = "Послуга";
            // 
            // wrapService
            // 
            this.wrapService.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.wrapService.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapService.Controls.Add(this.cmbServices);
            this.wrapService.Location = new System.Drawing.Point(18, 36);
            this.wrapService.Name = "wrapService";
            this.wrapService.Size = new System.Drawing.Size(392, 44);
            this.wrapService.TabIndex = 1;
            // 
            // cmbServices
            // 
            this.cmbServices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbServices.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbServices.FormattingEnabled = true;
            this.cmbServices.Location = new System.Drawing.Point(14, 7);
            this.cmbServices.Name = "cmbServices";
            this.cmbServices.Size = new System.Drawing.Size(364, 28);
            this.cmbServices.TabIndex = 0;
            this.cmbServices.SelectedIndexChanged += new System.EventHandler(this.CmbServices_SelectedIndexChanged);
            // 
            // lblServiceInfo
            // 
            this.lblServiceInfo.AutoSize = true;
            this.lblServiceInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblServiceInfo.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.lblServiceInfo.Location = new System.Drawing.Point(20, 84);
            this.lblServiceInfo.Name = "lblServiceInfo";
            this.lblServiceInfo.TabIndex = 2;
            this.lblServiceInfo.Text = "Ціна: 0 грн | Тривалість: 0 хв";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblDate.Location = new System.Drawing.Point(20, 112);
            this.lblDate.Name = "lblDate";
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Дата";
            // 
            // wrapDate
            // 
            this.wrapDate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.wrapDate.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapDate.Controls.Add(this.dtpDate);
            this.wrapDate.Location = new System.Drawing.Point(18, 134);
            this.wrapDate.Name = "wrapDate";
            this.wrapDate.Size = new System.Drawing.Size(392, 44);
            this.wrapDate.TabIndex = 4;
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(14, 7);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(364, 27);
            this.dtpDate.TabIndex = 0;
            this.dtpDate.ValueChanged += new System.EventHandler(this.dtpDate_ValueChanged);
            // 
            // lblMasters
            // 
            this.lblMasters.AutoSize = true;
            this.lblMasters.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMasters.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblMasters.Location = new System.Drawing.Point(20, 190);
            this.lblMasters.Name = "lblMasters";
            this.lblMasters.TabIndex = 5;
            this.lblMasters.Text = "Доступні майстри";
            // 
            // wrapMasters
            // 
            this.wrapMasters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.wrapMasters.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapMasters.Controls.Add(this.pnlMasters);
            this.wrapMasters.Location = new System.Drawing.Point(18, 212);
            this.wrapMasters.Name = "wrapMasters";
            this.wrapMasters.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.wrapMasters.Size = new System.Drawing.Size(392, 64);
            this.wrapMasters.TabIndex = 6;
            // 
            // pnlMasters
            // 
            this.pnlMasters.AutoScroll = true;
            this.pnlMasters.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.pnlMasters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMasters.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlMasters.Location = new System.Drawing.Point(10, 6);
            this.pnlMasters.Name = "pnlMasters";
            this.pnlMasters.Size = new System.Drawing.Size(372, 52);
            this.pnlMasters.TabIndex = 0;
            this.pnlMasters.WrapContents = false;
            // 
            // lblSlots
            // 
            this.lblSlots.AutoSize = true;
            this.lblSlots.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSlots.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblSlots.Location = new System.Drawing.Point(20, 288);
            this.lblSlots.Name = "lblSlots";
            this.lblSlots.TabIndex = 7;
            this.lblSlots.Text = "Вільні години (крок 10 хв, буфер 15 хв)";
            // 
            // wrapSlots
            // 
            this.wrapSlots.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.wrapSlots.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapSlots.Controls.Add(this.lstAvailableSlots);
            this.wrapSlots.Location = new System.Drawing.Point(18, 310);
            this.wrapSlots.Name = "wrapSlots";
            this.wrapSlots.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.wrapSlots.Size = new System.Drawing.Size(392, 170);
            this.wrapSlots.TabIndex = 8;
            // 
            // lstAvailableSlots
            // 
            this.lstAvailableSlots.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.lstAvailableSlots.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstAvailableSlots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstAvailableSlots.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstAvailableSlots.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lstAvailableSlots.FormattingEnabled = true;
            this.lstAvailableSlots.ItemHeight = 32;
            this.lstAvailableSlots.Location = new System.Drawing.Point(8, 6);
            this.lstAvailableSlots.Name = "lstAvailableSlots";
            this.lstAvailableSlots.Size = new System.Drawing.Size(376, 158);
            this.lstAvailableSlots.TabIndex = 0;
            this.lstAvailableSlots.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstAvailableSlots_DrawItem);
            // 
            // btnBook
            // 
            this.btnBook.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right));
            this.btnBook.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnBook.Location = new System.Drawing.Point(18, 494);
            this.btnBook.Name = "btnBook";
            this.btnBook.Size = new System.Drawing.Size(392, 44);
            this.btnBook.TabIndex = 9;
            this.btnBook.Text = "Підтвердити запис";
            this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.BtnBook_Click);
            // 
            // CreateAppointmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 660);
            this.Controls.Add(this.pnlRoot);
            this.KeyPreview = true;
            this.Name = "CreateAppointmentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Новий запис";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CreateAppointmentForm_KeyDown);
            this.pnlRoot.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.wrapService.ResumeLayout(false);
            this.wrapDate.ResumeLayout(false);
            this.wrapMasters.ResumeLayout(false);
            this.wrapSlots.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.Panel wrapService;
        private System.Windows.Forms.ComboBox cmbServices;
        private System.Windows.Forms.Label lblServiceInfo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel wrapDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblMasters;
        private System.Windows.Forms.Panel wrapMasters;
        private System.Windows.Forms.FlowLayoutPanel pnlMasters;
        private System.Windows.Forms.Label lblSlots;
        private System.Windows.Forms.Panel wrapSlots;
        private System.Windows.Forms.ListBox lstAvailableSlots;
        private System.Windows.Forms.Button btnBook;
    }
}