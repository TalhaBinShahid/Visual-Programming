using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace A8Authentication_AuthCLA
{
    public partial class AdminPanel : System.Web.UI.Page
    {
        SqlConnection Conn = new SqlConnection("Data Source=BADCAPTAIN\\SQLEXPRESS;Initial Catalog=CompanyManSys_DB;Integrated Security=True;TrustServerCertificate=True");
        
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Check if user has Admin role (role = 1)
            int userRole = Int32.Parse(Session["UserRole"].ToString());
            if (userRole != 1)
            {
                Response.Write("<script>alert('Access Denied! You do not have permission to access this page.');</script>");
                
                // Redirect to appropriate page based on role
                switch (userRole)
                {
                    case 2:
                        Response.Redirect("~/ManagerPanel.aspx");
                        break;
                    case 3:
                        Response.Redirect("~/EmployeePanel.aspx");
                        break;
                    default:
                        Response.Redirect("~/Login.aspx");
                        break;
                }
                return;
            }

            if (!IsPostBack)
            {
                LoadUsersGrid();
                LoadUsersDDL();
            }
        }

        protected void LoadUsersGrid()
        {
            try
            {
                Conn.Open();
                String Qry = "SELECT * FROM Users WHERE role != 1";
                SqlDataAdapter sda = new SqlDataAdapter(Qry, Conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                Conn.Close();
                GridUsers.DataSource = dt;
                GridUsers.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error loading users: " + ex.Message + "');</script>");
            }
            finally
            {
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
        }

        protected void LoadUsersDDL()
        {
            try
            {
                Conn.Open();
                String Qry = "SELECT * FROM Users WHERE role != 1";
                SqlDataAdapter sda = new SqlDataAdapter(Qry, Conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                Conn.Close();
                DdlUsers.DataSource = dt;
                DdlUsers.DataTextField = "full_name";
                DdlUsers.DataValueField = "id";
                DdlUsers.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error loading dropdown: " + ex.Message + "');</script>");
            }
            finally
            {
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
        }

        protected void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                Conn.Open();
                String Qry = "SELECT * FROM Users WHERE id = @UserId";
                SqlDataAdapter sda = new SqlDataAdapter(Qry, Conn);
                sda.SelectCommand.Parameters.AddWithValue("@UserId", DdlUsers.SelectedValue);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                Conn.Close();
                
                if (dt.Rows.Count > 0)
                {
                    int Role = Int32.Parse(dt.Rows[0]["role"].ToString());
                    DdlRole.SelectedValue = Role.ToString();
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
            finally
            {
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Conn.Open();
                String Qry = "UPDATE Users SET role = @Role WHERE id = @UserId";
                SqlCommand cmd = new SqlCommand(Qry, Conn);
                cmd.Parameters.AddWithValue("@Role", DdlRole.SelectedValue);
                cmd.Parameters.AddWithValue("@UserId", DdlUsers.SelectedValue);
                
                bool check = cmd.ExecuteNonQuery() > 0;
                Conn.Close();
                
                if (check)
                {
                    LabResult.Text = "Role Updated Successfully!!!";
                    LabResult.CssClass = "text-success";
                }
                else
                {
                    LabResult.Text = "Error in updating Role!!!";
                    LabResult.CssClass = "text-danger";
                }
                
                LoadUsersDDL();
                LoadUsersGrid();
            }
            catch (Exception ex)
            {
                LabResult.Text = "Error: " + ex.Message;
                LabResult.CssClass = "text-danger";
            }
            finally
            {
                if (Conn.State == ConnectionState.Open)
                {
                    Conn.Close();
                }
            }
        }

        protected void BtnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx");
        }
    }
}