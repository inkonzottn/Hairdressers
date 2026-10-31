using MaterialSkin.Controls;

namespace Hairdressers
{
    partial class AdminMainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tcAdmin = new System.Windows.Forms.TabControl();
            this.tpSchedule = new System.Windows.Forms.TabPage();
            this.tpMasters = new System.Windows.Forms.TabPage();
            this.tpClients = new System.Windows.Forms.TabPage();
            this.tpServices = new System.Windows.Forms.TabPage();
            this.tpExit = new System.Windows.Forms.TabPage();
            this.tcAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcAdmin
            // 
            this.tcAdmin.Controls.Add(this.tpSchedule);
            this.tcAdmin.Controls.Add(this.tpMasters);
            this.tcAdmin.Controls.Add(this.tpClients);
            this.tcAdmin.Controls.Add(this.tpServices);
            this.tcAdmin.Controls.Add(this.tpExit);
            this.tcAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcAdmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tcAdmin.Location = new System.Drawing.Point(0, 0);
            this.tcAdmin.Name = "tcAdmin";
            this.tcAdmin.SelectedIndex = 0;
            this.tcAdmin.Size = new System.Drawing.Size(1507, 939);
            this.tcAdmin.TabIndex = 0;
            this.tcAdmin.SelectedIndexChanged += new System.EventHandler(this.tcAdmin_SelectedIndexChanged);
            // 
            // tpSchedule
            // 
            this.tpSchedule.Location = new System.Drawing.Point(8, 43);
            this.tpSchedule.Name = "tpSchedule";
            this.tpSchedule.Padding = new System.Windows.Forms.Padding(3);
            this.tpSchedule.Size = new System.Drawing.Size(1491, 888);
            this.tpSchedule.TabIndex = 0;
            this.tpSchedule.Text = "Розклад";
            this.tpSchedule.UseVisualStyleBackColor = true;
            // 
            // tpMasters
            // 
            this.tpMasters.Location = new System.Drawing.Point(8, 43);
            this.tpMasters.Name = "tpMasters";
            this.tpMasters.Padding = new System.Windows.Forms.Padding(3);
            this.tpMasters.Size = new System.Drawing.Size(1491, 888);
            this.tpMasters.TabIndex = 1;
            this.tpMasters.Text = "Майстри";
            this.tpMasters.UseVisualStyleBackColor = true;
            // 
            // tpClients
            // 
            this.tpClients.Location = new System.Drawing.Point(8, 43);
            this.tpClients.Name = "tpClients";
            this.tpClients.Size = new System.Drawing.Size(1491, 888);
            this.tpClients.TabIndex = 2;
            this.tpClients.Text = "Клієнти";
            this.tpClients.UseVisualStyleBackColor = true;
            // 
            // tpServices
            // 
            this.tpServices.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tpServices.Location = new System.Drawing.Point(8, 43);
            this.tpServices.Name = "tpServices";
            this.tpServices.Size = new System.Drawing.Size(1491, 888);
            this.tpServices.TabIndex = 3;
            this.tpServices.Text = "Послуги";
            this.tpServices.UseVisualStyleBackColor = true;
            // 
            // tpExit
            // 
            this.tpExit.BackColor = System.Drawing.Color.Transparent;
            this.tpExit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.tpExit.Location = new System.Drawing.Point(8, 43);
            this.tpExit.Name = "tpExit";
            this.tpExit.Size = new System.Drawing.Size(1491, 888);
            this.tpExit.TabIndex = 4;
            this.tpExit.Text = "Вийти";
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(22F, 42F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1507, 939);
            this.Controls.Add(this.tcAdmin);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "AdminMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminMainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tcAdmin.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcAdmin;
        private System.Windows.Forms.TabPage tpSchedule;
        private System.Windows.Forms.TabPage tpMasters;
        private System.Windows.Forms.TabPage tpClients;
        private System.Windows.Forms.TabPage tpServices;
        private System.Windows.Forms.TabPage tpExit;
    }
}