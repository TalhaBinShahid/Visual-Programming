using AppProps;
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
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["3_Tier_Architecture"].ConnectionString;
            var bll = new UserBLL(conn);

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (bll.ValidateLogin(username, password, out User user, out string message))
            {
                lblMsg.Text = "Login successful. Welcome, " + (user.FullName ?? user.Username);
                // set session or redirect
                Session["User"] = user.Username;
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMsg.Text = "Login failed: " + message;
            }
        }
    }
}
