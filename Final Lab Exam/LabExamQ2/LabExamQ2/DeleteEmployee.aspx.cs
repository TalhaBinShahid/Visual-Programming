using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LabExamQ2
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        string connString = "Data Source=Talha-ZBook\\SQLEXPRESS;Initial Catalog=EmployeeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                // We use a simple query to get all data. 
                // Alternatively, you could create a stored procedure 'sp_GetAllEmployees'
                string query = "SELECT * FROM Employee";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        gvEmployees.DataSource = dt;
                        gvEmployees.DataBind();
                    }
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int empId;

            if (!int.TryParse(txtEmpID.Text, out empId))
            {
                lblMessage.Text = "Please enter a valid numeric ID.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmpID", empId);

                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = "Record deleted successfully.";
                        lblMessage.ForeColor = System.Drawing.Color.Green;

                        // CLEAR the text box
                        txtEmpID.Text = "";

                        // REFRESH the grid to show the record is gone
                        BindGrid();
                    }
                    else
                    {
                        lblMessage.Text = "Employee ID not found.";
                        lblMessage.ForeColor = System.Drawing.Color.Red;
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}
