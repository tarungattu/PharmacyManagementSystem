using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyMSytem.AdministratorUC
{
    public partial class UCProfile : UserControl
    {
        function fn = new function();
        string query;

        public UCProfile()
        {
            InitializeComponent();
        }

        public string id
        {
            set { usernamelabel1.Text = value; }
        }
        /*private void usernamelabel_Click(object sender, EventArgs e)
        {

        }*/

        private void UCProfile_Enter(object sender, EventArgs e)
        {
            query = "Select * from users where username ='" + usernamelabel1.Text + "'";
            DataSet ds = fn.getData(query);
            txtuserrole.Text = ds.Tables[0].Rows[0][1].ToString();
            txtname.Text = ds.Tables[0].Rows[0][2].ToString();
            txtdob.Text = ds.Tables[0].Rows[0][3].ToString();
            txtmobile.Text = ds.Tables[0].Rows[0][4].ToString();
            txtemail.Text = ds.Tables[0].Rows[0][5].ToString();
            txtpassword.Text = ds.Tables[0].Rows[0][7].ToString();

        }

        private void btnreset_Click(object sender, EventArgs e)
        {
            UCProfile_Enter(this, null);
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            String role = txtuserrole.Text;
            String name = txtname.Text;
            String dob = txtdob.Text;
            Int64 mobile = Int64.Parse(txtmobile.Text);
            String email = txtemail.Text;
            String username = usernamelabel1.Text;
            String pass = txtpassword.Text;

            query = "update users set userRole = '" + role + "',name = '" + name + "',dob = '" + dob + "',mobile = '" + mobile + "',email = '" + email + "',pass = '" + pass + "' where username = '" + username + "'";
            fn.setData(query, "Profile Updation Successful.");
        }
    }
    
}
