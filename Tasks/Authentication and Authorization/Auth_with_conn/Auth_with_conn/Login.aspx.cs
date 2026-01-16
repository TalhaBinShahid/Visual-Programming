using System;
using System.Web.Security;
using System.Web.UI;

namespace Auth_with_conn
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    Response.Redirect("~/Home.aspx");
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                UserInfo user = dbHelper.AuthenticateUser(txtUsername.Text.Trim(), txtPassword.Text.Trim());

                if (user != null)
                {
                    Session["UserId"] = user.Id;
                    Session["Username"] = user.Username;
                    Session["AccessLevel"] = user.AccessLevel;

                    FormsAuthentication.SetAuthCookie(user.Username, false);

                    // 1 = Admin, 2 = User
                    if (user.AccessLevel == 1)
                    {
                        Response.Redirect("~/AdminPage.aspx");
                    }
                    else if (user.AccessLevel == 2)
                    {
                        Response.Redirect("~/UserPage.aspx");
                    }
                    else
                    {
                        Response.Redirect("~/Home.aspx");
                    }
                }
                else
                {
                    lblMessage.Text = "Invalid username or password. Please try again.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }
    }
}
