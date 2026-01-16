using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace A8Authentication_AuthCLA
{
    public partial class Login : System.Web.UI.Page
    {
        SqlConnection Conn = new SqlConnection("Data Source=BADCAPTAIN\\SQLEXPRESS;Initial Catalog=CompanyManSys_DB;Integrated Security=True;TrustServerCertificate=True");
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                Conn.Open();
                String Qry = "SELECT * FROM Users WHERE username = @Username AND password = @Password";
                SqlDataAdapter sda = new SqlDataAdapter(Qry, Conn);
                
                sda.SelectCommand.Parameters.AddWithValue("@Username", TxtUsername.Text.Trim());
                sda.SelectCommand.Parameters.AddWithValue("@Password", TxtPassword.Text.Trim());
                
                DataTable dt = new DataTable();
                sda.Fill(dt);
                Conn.Close();

                if (dt.Rows.Count > 0)
                {
                    Session["UserId"] = dt.Rows[0]["id"].ToString();
                    Session["Username"] = dt.Rows[0]["username"].ToString();
                    Session["UserRole"] = dt.Rows[0]["role"].ToString();
                    
                    int Role = Int32.Parse(dt.Rows[0]["role"].ToString());

                    switch (Role)
                    {
                        case 1:
                            Response.Redirect("~/AdminPanel.aspx");
                            break;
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
                }
                else
                {
                    Response.Write("<script>alert('Invalid username or password!');</script>");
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
    }
}