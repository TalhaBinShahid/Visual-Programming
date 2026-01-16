using System;
using System.Web.Security;

namespace Auth_without_con
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    Response.Redirect("Default.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            if (FormsAuthentication.Authenticate(username, password))
            {
                string[] roles = GetUserRoles(username);
                
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    1,
                    username,
                    DateTime.Now,
                    DateTime.Now.AddMinutes(30),
                    false,
                    string.Join(",", roles),
                    FormsAuthentication.FormsCookiePath
                );

                string encTicket = FormsAuthentication.Encrypt(ticket);
                System.Web.HttpCookie cookie = new System.Web.HttpCookie(FormsAuthentication.FormsCookieName, encTicket);
                Response.Cookies.Add(cookie);

                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    Response.Redirect(returnUrl);
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }

        private string[] GetUserRoles(string username)
        {
            if (username.ToLower() == "admin")
            {
                return new string[] { "Admin", "User" };
            }
            else if (username.ToLower() == "user")
            {
                return new string[] { "User" };
            }
            return new string[] { };
        }
    }
}
