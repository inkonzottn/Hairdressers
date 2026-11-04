namespace Hairdressers
{
    partial class ProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.wrapFirstName = new System.Windows.Forms.Panel();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.wrapLastName = new System.Windows.Forms.Panel();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.wrapPhone = new System.Windows.Forms.Panel();
            this.txtPhone = new System.Windows.Forms.MaskedTextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlRoot.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.wrapFirstName.SuspendLayout();
            this.wrapLastName.SuspendLayout();
            this.wrapPhone.SuspendLayout();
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
            this.pnlRoot.Size = new System.Drawing.Size(420, 302);
            this.pnlRoot.TabIndex = 0;
            //
            // pnlCard
            //
            this.pnlCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Controls.Add(this.lblFirstName);
            this.pnlCard.Controls.Add(this.wrapFirstName);
            this.pnlCard.Controls.Add(this.lblLastName);
            this.pnlCard.Controls.Add(this.wrapLastName);
            this.pnlCard.Controls.Add(this.lblPhone);
            this.pnlCard.Controls.Add(this.wrapPhone);
            this.pnlCard.Controls.Add(this.btnSave);
            this.pnlCard.Location = new System.Drawing.Point(16, 16);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(388, 270);
            this.pnlCard.TabIndex = 0;
            //
            // lblFirstName
            //
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Location = new System.Drawing.Point(22, 16);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Text = "Ім\'я";
            //
            // wrapFirstName
            //
            this.wrapFirstName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapFirstName.Controls.Add(this.txtFirstName);
            this.wrapFirstName.Location = new System.Drawing.Point(20, 38);
            this.wrapFirstName.Name = "wrapFirstName";
            this.wrapFirstName.Size = new System.Drawing.Size(348, 36);
            this.wrapFirstName.TabIndex = 1;
            //
            // txtFirstName
            //
            this.txtFirstName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right))));
            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFirstName.Location = new System.Drawing.Point(14, 9);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(320, 19);
            this.txtFirstName.TabIndex = 0;
            //
            // lblLastName
            //
            this.lblLastName.AutoSize = true;
            this.lblLastName.Location = new System.Drawing.Point(22, 78);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Text = "Прізвище";
            //
            // wrapLastName
            //
            this.wrapLastName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapLastName.Controls.Add(this.txtLastName);
            this.wrapLastName.Location = new System.Drawing.Point(20, 100);
            this.wrapLastName.Name = "wrapLastName";
            this.wrapLastName.Size = new System.Drawing.Size(348, 36);
            this.wrapLastName.TabIndex = 3;
            //
            // txtLastName
            //
            this.txtLastName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right))));
            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLastName.Location = new System.Drawing.Point(14, 9);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(320, 19);
            this.txtLastName.TabIndex = 0;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(22, 140);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Телефон";
            //
            // wrapPhone
            //
            this.wrapPhone.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapPhone.Controls.Add(this.txtPhone);
            this.wrapPhone.Location = new System.Drawing.Point(20, 162);
            this.wrapPhone.Name = "wrapPhone";
            this.wrapPhone.Size = new System.Drawing.Size(348, 36);
            this.wrapPhone.TabIndex = 5;
            //
            // txtPhone
            //
            this.txtPhone.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right))));
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPhone.Location = new System.Drawing.Point(14, 9);
            this.txtPhone.Mask = "+38 (000) 000-00-00";
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(320, 19);
            this.txtPhone.TabIndex = 0;
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnSave.Location = new System.Drawing.Point(20, 214);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(348, 36);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Зберегти зміни";
            //
            // ProfileForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(420, 366);
            this.Controls.Add(this.pnlRoot);
            this.Name = "ProfileForm";
            this.ShowInTaskbar = false;
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Мій профіль";
            this.pnlRoot.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.wrapFirstName.ResumeLayout(false);
            this.wrapFirstName.PerformLayout();
            this.wrapLastName.ResumeLayout(false);
            this.wrapLastName.PerformLayout();
            this.wrapPhone.ResumeLayout(false);
            this.wrapPhone.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlRoot, pnlCard, wrapFirstName, wrapLastName, wrapPhone;
        private System.Windows.Forms.Label lblFirstName, lblLastName, lblPhone;
        private System.Windows.Forms.TextBox txtFirstName, txtLastName;
        private System.Windows.Forms.MaskedTextBox txtPhone;
        private System.Windows.Forms.Button btnSave;
    }
}