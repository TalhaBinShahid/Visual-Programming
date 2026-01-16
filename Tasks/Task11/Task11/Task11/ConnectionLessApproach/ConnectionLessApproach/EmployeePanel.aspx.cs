using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace A8Authentication_AuthCLA
{
    public partial class EmployeePanel : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            // Check if user has Employee role (role = 3)
            int userRole = Int32.Parse(Session["UserRole"].ToString());
            if (userRole != 3)
            {
                Response.Write("<script>alert('Access Denied! You do not have permission to access this page.');</script>");
                
                // Redirect to appropriate page based on role
                switch (userRole)
                {
                    case 1:
                        Response.Redirect("~/AdminPanel.aspx");
                        break;
                    case 2:
                        Response.Redirect("~/ManagerPanel.aspx");
                        break;
                    default:
                        Response.Redirect("~/Login.aspx");
                        break;
                }
                return;
            }

            if (!IsPostBack)
            {
                LabUsername.Text = Session["Username"].ToString();
                LabIdVal.Text = Session["UserId"].ToString();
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