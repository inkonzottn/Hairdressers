namespace Hairdressers
{
    partial class AppointmentStatusForm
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
            this.lblClientCap = new System.Windows.Forms.Label();
            this.lblClientVal = new System.Windows.Forms.Label();
            this.lblMasterCap = new System.Windows.Forms.Label();
            this.lblMasterVal = new System.Windows.Forms.Label();
            this.lblServiceCap = new System.Windows.Forms.Label();
            this.lblServiceVal = new System.Windows.Forms.Label();
            this.lblDateCap = new System.Windows.Forms.Label();
            this.lblDateVal = new System.Windows.Forms.Label();
            this.lblStatusCap = new System.Windows.Forms.Label();
            this.lblStatusVal = new System.Windows.Forms.Label();
            this.lblClosed = new System.Windows.Forms.Label();
            this.panelEdit = new System.Windows.Forms.Panel();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.pnlToggleStatus = new System.Windows.Forms.Panel();
            this.btnDone = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panelPay = new System.Windows.Forms.Panel();
            this.lblPayMethod = new System.Windows.Forms.Label();
            this.pnlTogglePay = new System.Windows.Forms.Panel();
            this.btnCash = new System.Windows.Forms.Button();
            this.btnCard = new System.Windows.Forms.Button();
            this.lblToPay = new System.Windows.Forms.Label();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnDoCancel = new System.Windows.Forms.Button();
            this.pnlRoot.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.panelEdit.SuspendLayout();
            this.pnlToggleStatus.SuspendLayout();
            this.panelPay.SuspendLayout();
            this.pnlTogglePay.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.Controls.Add(this.pnlCard);
            this.pnlRoot.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pnlRoot.Location = new System.Drawing.Point(0, 64);
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.pnlRoot.Size = new System.Drawing.Size(460, 576);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblClientCap);
            this.pnlCard.Controls.Add(this.lblClientVal);
            this.pnlCard.Controls.Add(this.lblMasterCap);
            this.pnlCard.Controls.Add(this.lblMasterVal);
            this.pnlCard.Controls.Add(this.lblServiceCap);
            this.pnlCard.Controls.Add(this.lblServiceVal);
            this.pnlCard.Controls.Add(this.lblDateCap);
            this.pnlCard.Controls.Add(this.lblDateVal);
            this.pnlCard.Controls.Add(this.lblStatusCap);
            this.pnlCard.Controls.Add(this.lblStatusVal);
            this.pnlCard.Controls.Add(this.lblClosed);
            this.pnlCard.Controls.Add(this.panelEdit);
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Size = new System.Drawing.Size(428, 544);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Text = "Деталі запису";
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 0;
            // 
            // lblClientCap
            // 
            this.lblClientCap.AutoSize = true;
            this.lblClientCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblClientCap.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblClientCap.Location = new System.Drawing.Point(26, 58);
            this.lblClientCap.Text = "Клієнт";
            this.lblClientCap.Name = "lblClientCap";
            this.lblClientCap.TabIndex = 1;
            // 
            // lblClientVal
            // 
            this.lblClientVal.AutoSize = true;
            this.lblClientVal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblClientVal.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblClientVal.Location = new System.Drawing.Point(26, 75);
            this.lblClientVal.Text = "-";
            this.lblClientVal.Name = "lblClientVal";
            this.lblClientVal.TabIndex = 2;
            // 
            // lblMasterCap
            // 
            this.lblMasterCap.AutoSize = true;
            this.lblMasterCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMasterCap.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblMasterCap.Location = new System.Drawing.Point(26, 104);
            this.lblMasterCap.Text = "Майстер";
            this.lblMasterCap.Name = "lblMasterCap";
            this.lblMasterCap.TabIndex = 3;
            // 
            // lblMasterVal
            // 
            this.lblMasterVal.AutoSize = true;
            this.lblMasterVal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblMasterVal.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblMasterVal.Location = new System.Drawing.Point(26, 121);
            this.lblMasterVal.Text = "-";
            this.lblMasterVal.Name = "lblMasterVal";
            this.lblMasterVal.TabIndex = 4;
            // 
            // lblServiceCap
            // 
            this.lblServiceCap.AutoSize = true;
            this.lblServiceCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblServiceCap.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblServiceCap.Location = new System.Drawing.Point(26, 150);
            this.lblServiceCap.Text = "Послуга";
            this.lblServiceCap.Name = "lblServiceCap";
            this.lblServiceCap.TabIndex = 5;
            // 
            // lblServiceVal
            // 
            this.lblServiceVal.AutoSize = true;
            this.lblServiceVal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblServiceVal.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblServiceVal.Location = new System.Drawing.Point(26, 167);
            this.lblServiceVal.Text = "-";
            this.lblServiceVal.Name = "lblServiceVal";
            this.lblServiceVal.TabIndex = 6;
            // 
            // lblDateCap
            // 
            this.lblDateCap.AutoSize = true;
            this.lblDateCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDateCap.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblDateCap.Location = new System.Drawing.Point(26, 196);
            this.lblDateCap.Text = "Дата і час";
            this.lblDateCap.Name = "lblDateCap";
            this.lblDateCap.TabIndex = 7;
            // 
            // lblDateVal
            // 
            this.lblDateVal.AutoSize = true;
            this.lblDateVal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblDateVal.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblDateVal.Location = new System.Drawing.Point(26, 213);
            this.lblDateVal.Text = "-";
            this.lblDateVal.Name = "lblDateVal";
            this.lblDateVal.TabIndex = 8;
            // 
            // lblStatusCap
            // 
            this.lblStatusCap.AutoSize = true;
            this.lblStatusCap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatusCap.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblStatusCap.Location = new System.Drawing.Point(26, 242);
            this.lblStatusCap.Text = "Поточний статус";
            this.lblStatusCap.Name = "lblStatusCap";
            this.lblStatusCap.TabIndex = 9;
            // 
            // lblStatusVal
            // 
            this.lblStatusVal.AutoSize = true;
            this.lblStatusVal.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.lblStatusVal.ForeColor = System.Drawing.Color.FromArgb(40, 42, 55);
            this.lblStatusVal.Location = new System.Drawing.Point(26, 259);
            this.lblStatusVal.Text = "-";
            this.lblStatusVal.Name = "lblStatusVal";
            this.lblStatusVal.TabIndex = 10;
            // 
            // lblClosed
            // 
            this.lblClosed.AutoSize = true;
            this.lblClosed.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblClosed.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblClosed.Location = new System.Drawing.Point(26, 292);
            this.lblClosed.Text = "Цей запис уже закрито, статус змінити не можна.";
            this.lblClosed.Name = "lblClosed";
            this.lblClosed.TabIndex = 11;
            // 
            // panelEdit
            // 
            this.panelEdit.Controls.Add(this.lblNewStatus);
            this.panelEdit.Controls.Add(this.pnlToggleStatus);
            this.panelEdit.Controls.Add(this.panelPay);
            this.panelEdit.Controls.Add(this.btnPay);
            this.panelEdit.Controls.Add(this.btnDoCancel);
            this.panelEdit.BackColor = System.Drawing.Color.White;
            this.panelEdit.Location = new System.Drawing.Point(24, 288);
            this.panelEdit.Size = new System.Drawing.Size(380, 244);
            this.panelEdit.Name = "panelEdit";
            this.panelEdit.TabIndex = 12;
            // 
            // lblNewStatus
            // 
            this.lblNewStatus.AutoSize = true;
            this.lblNewStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewStatus.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblNewStatus.Location = new System.Drawing.Point(2, 0);
            this.lblNewStatus.Text = "Новий статус";
            this.lblNewStatus.Name = "lblNewStatus";
            this.lblNewStatus.TabIndex = 0;
            // 
            // pnlToggleStatus
            // 
            this.pnlToggleStatus.Controls.Add(this.btnDone);
            this.pnlToggleStatus.Controls.Add(this.btnCancel);
            this.pnlToggleStatus.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.pnlToggleStatus.Location = new System.Drawing.Point(0, 22);
            this.pnlToggleStatus.Size = new System.Drawing.Size(380, 44);
            this.pnlToggleStatus.Name = "pnlToggleStatus";
            this.pnlToggleStatus.TabIndex = 1;
            // 
            // btnDone
            // 
            this.btnDone.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDone.Location = new System.Drawing.Point(4, 4);
            this.btnDone.Size = new System.Drawing.Size(186, 36);
            this.btnDone.Text = "Виконано";
            this.btnDone.Name = "btnDone";
            this.btnDone.TabIndex = 0;
            this.btnDone.UseVisualStyleBackColor = false;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCancel.Location = new System.Drawing.Point(190, 4);
            this.btnCancel.Size = new System.Drawing.Size(186, 36);
            this.btnCancel.Text = "Скасовано";
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 1;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panelPay
            // 
            this.panelPay.Controls.Add(this.lblPayMethod);
            this.panelPay.Controls.Add(this.pnlTogglePay);
            this.panelPay.Controls.Add(this.lblToPay);
            this.panelPay.BackColor = System.Drawing.Color.White;
            this.panelPay.Location = new System.Drawing.Point(0, 78);
            this.panelPay.Size = new System.Drawing.Size(380, 96);
            this.panelPay.Name = "panelPay";
            this.panelPay.TabIndex = 2;
            // 
            // lblPayMethod
            // 
            this.lblPayMethod.AutoSize = true;
            this.lblPayMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPayMethod.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblPayMethod.Location = new System.Drawing.Point(2, 0);
            this.lblPayMethod.Text = "Спосіб оплати";
            this.lblPayMethod.Name = "lblPayMethod";
            this.lblPayMethod.TabIndex = 0;
            // 
            // pnlTogglePay
            // 
            this.pnlTogglePay.Controls.Add(this.btnCash);
            this.pnlTogglePay.Controls.Add(this.btnCard);
            this.pnlTogglePay.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.pnlTogglePay.Location = new System.Drawing.Point(0, 22);
            this.pnlTogglePay.Size = new System.Drawing.Size(380, 44);
            this.pnlTogglePay.Name = "pnlTogglePay";
            this.pnlTogglePay.TabIndex = 1;
            // 
            // btnCash
            // 
            this.btnCash.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCash.Location = new System.Drawing.Point(4, 4);
            this.btnCash.Size = new System.Drawing.Size(186, 36);
            this.btnCash.Text = "Готівка";
            this.btnCash.Name = "btnCash";
            this.btnCash.TabIndex = 0;
            this.btnCash.UseVisualStyleBackColor = false;
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);
            // 
            // btnCard
            // 
            this.btnCard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnCard.Location = new System.Drawing.Point(190, 4);
            this.btnCard.Size = new System.Drawing.Size(186, 36);
            this.btnCard.Text = "Карта";
            this.btnCard.Name = "btnCard";
            this.btnCard.TabIndex = 1;
            this.btnCard.UseVisualStyleBackColor = false;
            this.btnCard.Click += new System.EventHandler(this.btnCard_Click);
            // 
            // lblToPay
            // 
            this.lblToPay.AutoSize = true;
            this.lblToPay.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblToPay.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.lblToPay.Location = new System.Drawing.Point(2, 72);
            this.lblToPay.Text = "До сплати: 0 грн";
            this.lblToPay.Name = "lblToPay";
            this.lblToPay.TabIndex = 2;
            // 
            // btnPay
            // 
            this.btnPay.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnPay.Location = new System.Drawing.Point(0, 186);
            this.btnPay.Size = new System.Drawing.Size(380, 44);
            this.btnPay.Text = "Виставити рахунок";
            this.btnPay.Name = "btnPay";
            this.btnPay.TabIndex = 3;
            this.btnPay.UseVisualStyleBackColor = false;
            this.btnPay.Click += new System.EventHandler(this.BtnPay_Click);
            // 
            // btnDoCancel
            // 
            this.btnDoCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDoCancel.Location = new System.Drawing.Point(0, 186);
            this.btnDoCancel.Size = new System.Drawing.Size(380, 44);
            this.btnDoCancel.Text = "Скасувати запис";
            this.btnDoCancel.Name = "btnDoCancel";
            this.btnDoCancel.TabIndex = 4;
            this.btnDoCancel.UseVisualStyleBackColor = false;
            this.btnDoCancel.Click += new System.EventHandler(this.BtnDoCancel_Click);
            // 
            // AppointmentStatusForm
            // 
            this.Controls.Add(this.pnlRoot);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 640);
            this.KeyPreview = true;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Статус запису";
            this.Name = "AppointmentStatusForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AppointmentStatusForm_KeyDown);
            this.pnlTogglePay.ResumeLayout(false);
            this.panelPay.ResumeLayout(false);
            this.pnlToggleStatus.ResumeLayout(false);
            this.panelEdit.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlRoot.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblClientCap;
        private System.Windows.Forms.Label lblClientVal;
        private System.Windows.Forms.Label lblMasterCap;
        private System.Windows.Forms.Label lblMasterVal;
        private System.Windows.Forms.Label lblServiceCap;
        private System.Windows.Forms.Label lblServiceVal;
        private System.Windows.Forms.Label lblDateCap;
        private System.Windows.Forms.Label lblDateVal;
        private System.Windows.Forms.Label lblStatusCap;
        private System.Windows.Forms.Label lblStatusVal;
        private System.Windows.Forms.Label lblClosed;
        private System.Windows.Forms.Panel panelEdit;
        private System.Windows.Forms.Label lblNewStatus;
        private System.Windows.Forms.Panel pnlToggleStatus;
        private System.Windows.Forms.Button btnDone;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panelPay;
        private System.Windows.Forms.Label lblPayMethod;
        private System.Windows.Forms.Panel pnlTogglePay;
        private System.Windows.Forms.Button btnCash;
        private System.Windows.Forms.Button btnCard;
        private System.Windows.Forms.Label lblToPay;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnDoCancel;
    }
}