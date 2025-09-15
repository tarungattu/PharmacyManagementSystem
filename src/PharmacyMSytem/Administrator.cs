using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyMSytem
{
    public partial class Administrator : Form
    {
        String user = "";
        

        public Administrator()
        {
            InitializeComponent();
        }

        public string id
        {
            get { return user.ToString(); }
        }

        public Administrator(String username)
        {
            InitializeComponent();
            usernamelabel.Text = username;
            user = username;
            ucViewuser1.id = id;
            ucProfile1.id = id;

        }

      


        private void EXIT_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Form1 fm = new Form1 ();
            fm.Show();
            this.Hide();
        }

        private void dashboard_Click(object sender, EventArgs e)
        {
            ucDashboard1.Visible = true;
            ucDashboard1.BringToFront();
            
        }

        private void Administrator_Load(object sender, EventArgs e)
        {
            ucDashboard1.Visible = false;
            ucAdduser1.Visible = false;
            ucViewuser1.Visible = false;
            ucProfile1.Visible = false;
            dashboard.PerformClick();
        }

        private void adduser_Click(object sender, EventArgs e)
        {
            ucAdduser1.Visible = true;
            ucAdduser1.BringToFront();
        }

        private void viewuser_Click(object sender, EventArgs e)
        {
            ucViewuser1.Visible = true;
            ucViewuser1.BringToFront();
        }

        private void profile_Click(object sender, EventArgs e)
        {
            ucProfile1.Visible = true;
            ucProfile1.BringToFront();
        }

        private void usernamelabel_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
