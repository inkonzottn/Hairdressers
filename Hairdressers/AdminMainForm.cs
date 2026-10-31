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
//using MaterialSkin;
//using MaterialSkin.Controls;

namespace Hairdressers
{
    public partial class AdminMainForm : MaterialForm
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\chorobish\source\repos\izvp\Hairdressers\Hairdressers\HairdressersDB.mdf;Integrated Security=True";

        public AdminMainForm()
        {
            InitializeComponent();
            MaterialSkinManager materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue600, Primary.Blue700,
                Primary.Blue200, Accent.LightBlue200,
                TextShade.WHITE
            );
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
