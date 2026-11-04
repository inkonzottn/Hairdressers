namespace Hairdressers
{
    partial class ServicesControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.stack = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.wrapName = new System.Windows.Forms.Panel();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblDuration = new System.Windows.Forms.Label();
            this.wrapDuration = new System.Windows.Forms.Panel();
            this.txtDuration = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.wrapPrice = new System.Windows.Forms.Panel();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.dgvServices = new System.Windows.Forms.DataGridView();
            this.pnlLeft.SuspendLayout();
            this.stack.SuspendLayout();
            this.wrapName.SuspendLayout();
            this.wrapDuration.SuspendLayout();
            this.wrapPrice.SuspendLayout();
            this.pnlRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).BeginInit();
            this.SuspendLayout();
            //
            // pnlLeft
            //
            this.pnlLeft.BackColor = System.Drawing.Color.White;
            this.pnlLeft.Controls.Add(this.stack);
            this.pnlLeft.Location = new System.Drawing.Point(20, 20);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.pnlLeft.Size = new System.Drawing.Size(360, 560);
            this.pnlLeft.TabIndex = 0;
            //
            // stack
            //
            this.stack.BackColor = System.Drawing.Color.White;
            this.stack.ColumnCount = 1;
            this.stack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.stack.Controls.Add(this.lblTitle, 0, 0);
            this.stack.Controls.Add(this.lblName, 0, 1);
            this.stack.Controls.Add(this.wrapName, 0, 2);
            this.stack.Controls.Add(this.lblDuration, 0, 3);
            this.stack.Controls.Add(this.wrapDuration, 0, 4);
            this.stack.Controls.Add(this.lblPrice, 0, 5);
            this.stack.Controls.Add(this.wrapPrice, 0, 6);
            this.stack.Controls.Add(this.btnAdd, 0, 7);
            this.stack.Controls.Add(this.btnUpdate, 0, 8);
            this.stack.Controls.Add(this.btnDelete, 0, 9);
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
            this.lblTitle.Text = "Керування послугами";
            //
            // lblName
            //
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblName.Name = "lblName";
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Назва послуги";
            //
            // wrapName
            //
            this.wrapName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapName.Controls.Add(this.txtName);
            this.wrapName.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.wrapName.Name = "wrapName";
            this.wrapName.Size = new System.Drawing.Size(320, 36);
            this.wrapName.TabIndex = 2;
            //
            // txtName
            //
            this.txtName.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtName.Location = new System.Drawing.Point(14, 7);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(292, 20);
            this.txtName.TabIndex = 0;
            //
            // lblDuration
            //
            this.lblDuration.AutoSize = true;
            this.lblDuration.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDuration.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblDuration.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.TabIndex = 3;
            this.lblDuration.Text = "Тривалість (хв)";
            //
            // wrapDuration
            //
            this.wrapDuration.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapDuration.Controls.Add(this.txtDuration);
            this.wrapDuration.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapDuration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.wrapDuration.Name = "wrapDuration";
            this.wrapDuration.Size = new System.Drawing.Size(320, 36);
            this.wrapDuration.TabIndex = 4;
            //
            // txtDuration
            //
            this.txtDuration.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtDuration.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDuration.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtDuration.Location = new System.Drawing.Point(14, 7);
            this.txtDuration.Name = "txtDuration";
            this.txtDuration.Size = new System.Drawing.Size(292, 20);
            this.txtDuration.TabIndex = 0;
            //
            // lblPrice
            //
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(110, 114, 130);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2, 0, 0, 6);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.TabIndex = 5;
            this.lblPrice.Text = "Ціна (грн)";
            //
            // wrapPrice
            //
            this.wrapPrice.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.wrapPrice.Controls.Add(this.txtPrice);
            this.wrapPrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.wrapPrice.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.wrapPrice.Name = "wrapPrice";
            this.wrapPrice.Size = new System.Drawing.Size(320, 36);
            this.wrapPrice.TabIndex = 6;
            //
            // txtPrice
            //
            this.txtPrice.BackColor = System.Drawing.Color.FromArgb(243, 244, 249);
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPrice.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPrice.Location = new System.Drawing.Point(14, 7);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(292, 20);
            this.txtPrice.TabIndex = 0;
            //
            // btnAdd
            //
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnAdd.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(320, 36);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Зберегти послугу";
            this.btnAdd.UseVisualStyleBackColor = false;
            //
            // btnUpdate
            //
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(238, 239, 253);
            this.btnUpdate.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(99, 102, 241);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(320, 36);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "Редагувати";
            this.btnUpdate.UseVisualStyleBackColor = false;
            //
            // btnDelete
            //
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(254, 238, 238);
            this.btnDelete.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(320, 36);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Видалити";
            this.btnDelete.UseVisualStyleBackColor = false;
            //
            // pnlRight
            //
            this.pnlRight.BackColor = System.Drawing.Color.White;
            this.pnlRight.Controls.Add(this.dgvServices);
            this.pnlRight.Location = new System.Drawing.Point(400, 20);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(20);
            this.pnlRight.Size = new System.Drawing.Size(676, 560);
            this.pnlRight.TabIndex = 1;
            //
            // dgvServices
            //
            this.dgvServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvServices.Name = "dgvServices";
            this.dgvServices.TabIndex = 0;
            //
            // ServicesControl
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 245, 250);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlRight);
            this.Name = "ServicesControl";
            this.Size = new System.Drawing.Size(1096, 600);
            this.pnlLeft.ResumeLayout(false);
            this.stack.ResumeLayout(false);
            this.stack.PerformLayout();
            this.wrapName.ResumeLayout(false);
            this.wrapName.PerformLayout();
            this.wrapDuration.ResumeLayout(false);
            this.wrapDuration.PerformLayout();
            this.wrapPrice.ResumeLayout(false);
            this.wrapPrice.PerformLayout();
            this.pnlRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvServices)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlLeft, pnlRight, wrapName, wrapDuration, wrapPrice;
        private System.Windows.Forms.TableLayoutPanel stack;
        private System.Windows.Forms.Label lblTitle, lblName, lblDuration, lblPrice;
        private System.Windows.Forms.TextBox txtName, txtDuration, txtPrice;
        private System.Windows.Forms.DataGridView dgvServices;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete;
    }
}