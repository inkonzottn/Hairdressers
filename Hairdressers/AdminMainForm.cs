using HairdressersApp;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Drawing;
//using MaterialSkin;
//using MaterialSkin.Controls;

namespace Hairdressers
{
    public partial class AdminMainForm : MaterialForm
    {
        public AdminMainForm()
        {
            InitializeComponent();
            this.Text = "Перукарня";
            MaterialSkinManager materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Indigo500, Primary.Indigo500,
                Primary.Indigo100, Accent.Indigo200,
                TextShade.WHITE
            );


            tabSelector.Dock = DockStyle.None;
            tabSelector.Location = new Point(0, 64);
            tabSelector.Size = new Size(this.ClientSize.Width, 48);
            tabSelector.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            tcAdmin.Dock = DockStyle.None;
            tcAdmin.Location = new Point(0, 112);
            tcAdmin.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 112);
            tcAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            tabSelector.BringToFront();

            ScheduleControl scheduleTab = new ScheduleControl { Dock = DockStyle.Fill };
            tpSchedule.Controls.Add(scheduleTab);
        }

        private void tcAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tcAdmin.SelectedTab == tpServices)
            {
                ServicesControl servicesTab = new ServicesControl();
                servicesTab.Dock = DockStyle.Fill;
                tpServices.Controls.Add(servicesTab);
            }
            else if (tcAdmin.SelectedTab == tpClients)
            {
                ClientsControl clientsTab = new ClientsControl { Dock = DockStyle.Fill };
                tpClients.Controls.Add(clientsTab);
            }
            else if (tcAdmin.SelectedTab == tpMasters)
            {
                MastersControl mastersTab = new MastersControl { Dock = DockStyle.Fill };
                tpMasters.Controls.Add(mastersTab);
            }
            else if (tcAdmin.SelectedTab == tpSchedule)
            {
                ScheduleControl scheduleTab = new ScheduleControl { Dock = DockStyle.Fill };
                tpSchedule.Controls.Add(scheduleTab);
            }
            else if (tcAdmin.SelectedTab == tpExit)
            {
                DialogResult result = MessageBox.Show("Ви дійсно хочете вийти?", "Вихід", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
                else
                {
                    tcAdmin.SelectedIndex = 0;
                }
            }
        }
    }
}
