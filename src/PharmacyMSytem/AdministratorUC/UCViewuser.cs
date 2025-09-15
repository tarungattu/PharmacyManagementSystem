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
    public partial class UCViewuser : UserControl
    {
        function fn = new function();
        String query;
        String currentUser = "";
        public UCViewuser()
        {
            InitializeComponent();
        }
        public string id
        {
            set { currentUser = value; }
        }  

        private void UCViewuser_Load(object sender, EventArgs e)
        {
            query = "select * from users";
            DataSet ds = fn.getData(query);
            gunaDataGridView1.DataSource = ds.Tables[0];
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            query = "select * from users where username like'"+txtusername.Text+"%'";
            DataSet ds = fn.getData(query);
            gunaDataGridView1.DataSource = ds.Tables[0];
        }

        String userName;
        private void gunaDataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                userName = gunaDataGridView1.Rows[e.RowIndex].Cells[6].Value.ToString();
            }
            catch { }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Delete confirmation!", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (currentUser != userName)
                {

                    query = "delete from users where username = '" + userName + "'";
                    fn.setData(query, "User Record deleted.");
                    UCViewuser_Load(this, null);
                }
                else
                {
                    MessageBox.Show("You are trying to delete\n You own Profile", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
        }

        private void refresh_Click(object sender, EventArgs e)
        {
            UCViewuser_Load(this, null);
        }
    }
}