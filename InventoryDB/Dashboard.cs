using System;

namespace InventoryDB
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
        }

        public DashboardForm(string username) : this()
        {
            welcomeLabel.Text = "Welcome, " + username + "!";
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
