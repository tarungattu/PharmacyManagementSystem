using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PharmacyMSytem.PharmacistUC
{
    public partial class UC_P_ModifyMedicine : UserControl
    {
        function fn = new function();
        String query;
        public UC_P_ModifyMedicine()
        {
            InitializeComponent();
        }

        private void UC_P_ModifyMedicine_Load(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if(txtMediId.Text!="")
            {
                query = "select * from medic where mid = '" + txtMediId.Text + "'";
                DataSet ds = fn.getData(query);
                if(ds.Tables[0].Rows.Count!= 0)
                {
                    txtMediName.Text = ds.Tables[0].Rows[0][2].ToString();
                    txtMediNumber.Text = ds.Tables[0].Rows[0][3].ToString();
                    txtManufacturingDate.Text = ds.Tables[0].Rows[0][4].ToString();
                    txtExpireDate.Text = ds.Tables[0].Rows[0][5].ToString();
                    txtAvailableQuantity.Text = ds.Tables[0].Rows[0][6].ToString();
                    txtPricePerUnit.Text = ds.Tables[0].Rows[0][7].ToString();
                }
                else
                {
                    MessageBox.Show("No Medicine with such ID found");
                }
            }
            else
            {
                ClearAll();
            }

        }

        private void ClearAll()
        {
            txtMediId.Clear();
            txtMediName.Clear();
            txtMediNumber.Clear();
            txtManufacturingDate.ResetText();
            txtExpireDate.ResetText();
            txtAvailableQuantity.Clear();
            txtPricePerUnit.Clear();
            if(txtAddQuantity.Text != "0")
            {
                txtAddQuantity.Text = "0";
            }
            else
            {
                txtAddQuantity.Text = "0";
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearAll();
        }
        Int64 totalQuantity;

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            String mname = txtMediName.Text;
            String mnumber = txtMediNumber.Text;
            String mdate = txtManufacturingDate.Text;
            String edate = txtExpireDate.Text;
            Int64 quantity = Int64.Parse(txtAvailableQuantity.Text);
            Int64 addQuantity = Int64.Parse(txtAddQuantity.Text);
            Int64 unitprice = Int64.Parse(txtPricePerUnit.Text);

            totalQuantity = quantity + addQuantity;

            query = "update medic set mname = '" + mname + "',mnumber = '" + mnumber + "',mDate = '" + mdate + "',eDate = '" + edate + "',quantity = " + totalQuantity + ", perunit = " + unitprice + "where mid = '"+txtMediId.Text+"'";
            fn.setData(query, "Medicine Details updated");


        }
    }
}
