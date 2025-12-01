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

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string ConnectionString = "Data Source=Talha-ZBook\\SQLEXPRESS;Initial Catalog=UserInputDB;Integrated Security=True;TrustServerCertificate=True";

        private void InsertBtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string qry = "INSERT INTO NewUsers (Username, Email) VALUES (@Username, @Email)";
                SqlCommand cmd = new SqlCommand(qry, con);

                cmd.Parameters.AddWithValue("@Username", usernameTxt.Text);
                cmd.Parameters.AddWithValue("@Email", emailTxt.Text);

                con.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Record Inserted Successfully!");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Insert Failed");
                }
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string qry = "UPDATE NewUsers SET Email=@Email WHERE Username=@Username";
                SqlCommand cmd = new SqlCommand(qry, con);

                cmd.Parameters.AddWithValue("@Username", usernameTxt.Text);
                cmd.Parameters.AddWithValue("@Email", emailTxt.Text);

                con.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Record Updated Successfully!");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Update Failed (User Not Found)");
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string qry = "DELETE FROM NewUsers WHERE Username=@Username";
                SqlCommand cmd = new SqlCommand(qry, con);

                cmd.Parameters.AddWithValue("@Username", usernameTxt.Text);

                con.Open();
                if (cmd.ExecuteNonQuery() > 0)
                {
                    MessageBox.Show("Record Deleted Successfully!");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Delete Failed (User Not Found)");
                }
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string qry = "SELECT * FROM NewUsers WHERE Username=@Username";
                SqlCommand cmd = new SqlCommand(qry, con);

                cmd.Parameters.AddWithValue("@Username", usernameTxt.Text);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    usernameTxt.Text = dr["Username"].ToString();
                    emailTxt.Text = dr["Email"].ToString();
                    MessageBox.Show("Record Found!");
                }
                else
                {
                    MessageBox.Show("No User Found!");
                }
            }
        }

        public void LoadDataGridView()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string qry = "SELECT * FROM NewUsers";
                SqlDataAdapter sda = new SqlDataAdapter(qry, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt;
            }

        }
    }
}
