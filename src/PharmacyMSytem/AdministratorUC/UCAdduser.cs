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
    public partial class UCAdduser : UserControl
    {
        function fn = new function();
        String query;
        public UCAdduser()
        {
            InitializeComponent();
        }

        private void emailaddress_TextChanged(object sender, EventArgs e)
        {

        }


        private void signup_Click(object sender, EventArgs e)
        {
            String userRole = userrole.Text;
            String name = txtname.Text;
            String dob = txtdob.Text;
            Int64 mobile = Int64.Parse(txtmobileno.Text);
            String email = emailaddress.Text;
            String username = txtusername.Text;
            String pass = txtpassword.Text;

            try
            {
                query = "insert into users (userRole,name,dob,mobile,email,username,pass) values ('"+userRole+"','"+name+"','"+dob+"',"+mobile+",'"+email+"','"+username+"','"+pass+"')";
                fn.setData(query, "Sign up Successful.");
            }
            catch(Exception)
            {
                MessageBox.Show("Username already exists.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);

            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            clearAll();
        }

        public void clearAll()
        {
            txtpassword.Clear();
            txtname.Clear();
            txtdob.ResetText();
            txtmobileno.Clear();
            emailaddress.Clear();
            txtusername.Clear();
            userrole.SelectedIndex = -1;
        }
    }
}
