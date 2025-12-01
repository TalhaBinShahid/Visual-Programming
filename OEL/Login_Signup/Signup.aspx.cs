using BLL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Login_Signup
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["3_Tier_Architecture"].ConnectionString;
            var bll = new UserBLL(conn);

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string full = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();


            if (bll.RegisterUser(username, password, full, email, out string message))
            {
                Response.Redirect("Login.aspx");
            }
            else
            {
                lblMsg.Text = "Error: " + message;
                lblMsg.CssClass = "text-danger fw-bold";
            }
        }
    }
}
