namespace Hairdressers
{
    partial class ClientAppointmentsForm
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlRoot.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.Controls.Add(this.pnlCard);
            this.pnlRoot.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.pnlRoot.Location = new System.Drawing.Point(0, 64);
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(16, 16, 16, 16);
            this.pnlRoot.Size = new System.Drawing.Size(780, 456);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlCard
            // 
            this.pnlCard.Controls.Add(this.dgv);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlCard.Size = new System.Drawing.Size(748, 424);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.TabIndex = 0;
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToResizeRows = false;
            this.dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.Size = new System.Drawing.Size(708, 336);
            this.dgv.Name = "dgv";
            this.dgv.TabIndex = 0;
            this.dgv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_CellClick);
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 32, 40);
            this.lblTitle.Size = new System.Drawing.Size(708, 48);
            this.lblTitle.Text = "Записи клієнта";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 1;
            // 
            // ClientAppointmentsForm
            // 
            this.Controls.Add(this.pnlRoot);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 520);
            this.KeyPreview = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Записи клієнта";
            this.Name = "ClientAppointmentsForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ClientAppointmentsForm_KeyDown);
            this.pnlCard.ResumeLayout(false);
            this.pnlRoot.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblTitle;
    }
}