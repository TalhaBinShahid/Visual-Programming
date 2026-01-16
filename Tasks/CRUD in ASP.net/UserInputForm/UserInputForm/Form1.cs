using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserInputForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void insertBtn_Click(object sender, EventArgs e)
        {
            if (new DBConn().UDI("Insert into users values('" + nameTxt.Text + "', '" + emailTxt.Text + "', '" + addressTxt.Text + "')"))
            {
                MessageBox.Show("Data Inserted!");
                nameTxt.Text = "";
                emailTxt.Text = "";
                addressTxt.Text = "";
                dgv.DataSource = new DBConn().search("SELECT TOP 10 * FROM users");
                loadGridViewAndComboBox();

            }
            else
            {
                MessageBox.Show("Some Error Occured!");
            }

        }

        private void delBtn_Click(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(comboUsers.SelectedValue.ToString()))
            {
                string qry = "Delete from users where id =" + comboUsers.SelectedValue.ToString();
                if (new DBConn().UDI(qry))
                {
                    MessageBox.Show("Record Deleted!");
                    loadGridViewAndComboBox();
                }
                else
                {
                    MessageBox.Show("Delete failed!");
                }
            }
            else
            {
                MessageBox.Show("Please select a user!");
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(comboUsers.SelectedValue.ToString()))
            {
                string qry = "Update users set name = '"+ nameTxt.Text +"', email = '"+emailTxt.Text+"', address = '"+addressTxt.Text+"' where id =" + comboUsers.SelectedValue.ToString();
                if(new DBConn().UDI(qry))
                {
                    MessageBox.Show("Record Updated!");
                    loadGridViewAndComboBox();
                }
                else
                {
                    MessageBox.Show("Update failed!");
                }
            }
            else
            {
                MessageBox.Show("Please select a user!");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            loadGridViewAndComboBox();
        }

        private void loadGridViewAndComboBox()
        {
            DBConn con = new DBConn();

            dgv.DataSource = con.search("SELECT * FROM users");

            //comboUsers.DataSource = con.search("Select * from users");
            //comboUsers.DisplayMember = "Name";
            ////comboUsers.ValueMember = "Id";
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(comboUsers.SelectedValue.ToString()))
                {
                    DataTable dt = new DBConn().search("Select * from users where id = " + comboUsers.SelectedValue.ToString());
                    nameTxt.Text = dt.Rows[0]["name"].ToString();
                    emailTxt.Text = dt.Rows[0]["email"].ToString();
                    addressTxt.Text = dt.Rows[0]["address"].ToString();
                }
                else
                {
                    MessageBox.Show("Please Select a user!");
                }
            }
            catch (Exception)
            {

            }
            
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            nameTxt.Text = "";
            emailTxt.Text = "";
            addressTxt.Text = "";
            comboUsers.SelectedIndex=-1;
        }

        private void comboUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(comboUsers.SelectedValue.ToString()))
            //if(comboUsers.SelectedValue != null)
            //{
            //    DBConn con = new DBConn();
            //    DataTable dt = con.search("Select * from users where id=" + comboUsers.SelectedValue.ToString());
            //    if(dt.Rows.Count > 0)
            //    {
            //        nameTxt.Text = dt.Rows[0]["name"].ToString();
            //        emailTxt.Text = dt.Rows[0]["email"].ToString();
            //        addressTxt.Text = dt.Rows[0]["address"].ToString();
            //        MessageBox.Show("Data Loaded!");
            //    }
            //    else
            //    {
            //        nameTxt.Text = "";
            //        emailTxt.Text = "";
            //        addressTxt.Text = "";
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Please select a user!");
            //}
        }
    }
}