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
    public partial class Form1 : Form
    {
        function fn = new function();
        String query;
        DataSet ds;
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void label2_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            query = "select * from users ";
            ds = fn.getData(query);
            if(ds.Tables[0].Rows.Count == 0)
            {
                if(textBox1.Text == "root" && textBox2.Text == "root")
                {
                    Administrator admin = new Administrator(textBox1.Text);
                    admin.Show();
                    this.Hide();
                }
            }
            else
            {
                query = "select * from users where username  = '" + textBox1.Text + "' and pass = '" + textBox2.Text + "'";
                ds = fn.getData(query);
                if(ds.Tables[0].Rows.Count != 0)
                {
                    String role = ds.Tables[0].Rows[0][1].ToString();
                    if(role == "Administrator")
                    {
                        Administrator admin = new Administrator();
                        admin.Show();
                        this.Hide();
                    }
                    else if (role == "Pharmacist")
                    {
                        Pharmacist pharm = new Pharmacist();
                        pharm.Show();
                        this.Hide();
                    }
                    

                }
                else
                {
                    MessageBox.Show("Wrong username or password", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }













           /*if(textBox1.Text == "a" && textBox2.Text == "a")
            {
                Administrator am = new Administrator();
                am.Show();
                this.Hide(); 
                //MessageBox.Show("LOGIN Successfull");
            }
            else
            {
                MessageBox.Show("Wrong username or password", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            query = "select * from users ";
            ds = fn.getData(query);
            if (ds.Tables[0].Rows.Count == 0)
            {
                if (textBox1.Text == "root" && textBox2.Text == "root")
                {
                    Administrator admin = new Administrator(textBox1.Text);
                    admin.Show();
                    this.Hide();
                }
            }
            else
            {
                query = "select * from users where username  = '" + textBox1.Text + "' and pass = '" + textBox2.Text + "'";
                ds = fn.getData(query);
                if (ds.Tables[0].Rows.Count != 0)
                {
                    String role = ds.Tables[0].Rows[0][1].ToString();
                    if (role == "Administrator")
                    {
                        Administrator admin = new Administrator();
                        admin.Show();
                        this.Hide();
                    }
                    else if (role == "Pharmacist")
                    {
                        Pharmacist pharm = new Pharmacist();
                        pharm.Show();
                        this.Hide();
                    }


                }
                else
                {
                    MessageBox.Show("Wrong username or password", "Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
