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
            this.tcAdmin = new MaterialSkin.Controls.MaterialTabControl();
            this.tcSchedule = new System.Windows.Forms.TabPage();
            this.tpMasters = new System.Windows.Forms.TabPage();
            this.tpClients = new System.Windows.Forms.TabPage();
            this.tpServices = new System.Windows.Forms.TabPage();
            this.tpExit = new System.Windows.Forms.TabPage();
            this.tabSelector = new MaterialSkin.Controls.MaterialTabSelector();
            this.tcAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // tcAdmin
            // 
            this.tcAdmin.Controls.Add(this.tcSchedule);
            this.tcAdmin.Controls.Add(this.tpMasters);
            this.tcAdmin.Controls.Add(this.tpClients);
            this.tcAdmin.Controls.Add(this.tpServices);
            this.tcAdmin.Controls.Add(this.tpExit);
            this.tcAdmin.Depth = 0;
            this.tcAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcAdmin.Location = new System.Drawing.Point(0, 0);
            this.tcAdmin.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tcAdmin.MouseState = MaterialSkin.MouseState.HOVER;
            this.tcAdmin.Name = "tcAdmin";
            this.tcAdmin.SelectedIndex = 0;
            this.tcAdmin.Size = new System.Drawing.Size(1096, 693);
            this.tcAdmin.TabIndex = 0;
            this.tcAdmin.SelectedIndexChanged += new System.EventHandler(this.tcAdmin_SelectedIndexChanged);
            // 
            // tcSchedule
            // 
            this.tcSchedule.Location = new System.Drawing.Point(8, 45);
            this.tcSchedule.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tcSchedule.Name = "tcSchedule";
            this.tcSchedule.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tcSchedule.Size = new System.Drawing.Size(1080, 640);
            this.tcSchedule.TabIndex = 0;
            this.tcSchedule.Text = "Розклад";
            this.tcSchedule.UseVisualStyleBackColor = true;
            // 
            // tpMasters
            // 
            this.tpMasters.Location = new System.Drawing.Point(8, 45);
            this.tpMasters.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpMasters.Name = "tpMasters";
            this.tpMasters.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tpMasters.Size = new System.Drawing.Size(1080, 640);
            this.tpMasters.TabIndex = 1;
            this.tpMasters.Text = "Майстри";
            this.tpMasters.UseVisualStyleBackColor = true;
            // 
            // tpClients
            // 
            this.tpClients.Location = new System.Drawing.Point(8, 45);
            this.tpClients.Name = "tpClients";
            this.tpClients.Size = new System.Drawing.Size(1080, 640);
            this.tpClients.TabIndex = 2;
            this.tpClients.Text = "Клієнти";
            this.tpClients.UseVisualStyleBackColor = true;
            // 
            // tpServices
            // 
            this.tpServices.Location = new System.Drawing.Point(8, 45);
            this.tpServices.Name = "tpServices";
            this.tpServices.Size = new System.Drawing.Size(1080, 640);
            this.tpServices.TabIndex = 3;
            this.tpServices.Text = "Послуги";
            this.tpServices.UseVisualStyleBackColor = true;
            // 
            // tpExit
            // 
            this.tpExit.Location = new System.Drawing.Point(8, 45);
            this.tpExit.Name = "tpExit";
            this.tpExit.Size = new System.Drawing.Size(1080, 640);
            this.tpExit.TabIndex = 4;
            this.tpExit.Text = "Вихід";
            this.tpExit.UseVisualStyleBackColor = true;
            // 
            // tabSelector
            // 
            this.tabSelector.BaseTabControl = this.tcAdmin;
            this.tabSelector.Depth = 0;
            this.tabSelector.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabSelector.Location = new System.Drawing.Point(0, 0);
            this.tabSelector.MouseState = MaterialSkin.MouseState.HOVER;
            this.tabSelector.Name = "tabSelector";
            this.tabSelector.Size = new System.Drawing.Size(1096, 0);
            this.tabSelector.TabIndex = 1;
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1096, 693);
            this.Controls.Add(this.tcAdmin);
            this.Controls.Add(this.tabSelector);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "AdminMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AdminMainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tcAdmin.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialTabControl tcAdmin;
        private System.Windows.Forms.TabPage tcSchedule;
        private System.Windows.Forms.TabPage tpMasters;
        private System.Windows.Forms.TabPage tpClients;
        private System.Windows.Forms.TabPage tpServices;
        private System.Windows.Forms.TabPage tpExit;
        private MaterialTabSelector tabSelector;
    }
}