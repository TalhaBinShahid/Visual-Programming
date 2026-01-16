using System;
using System.Web.Security;

namespace Auth_without_con
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (User.Identity.IsAuthenticated)
                {
                    lblUsername.Text = User.Identity.Name;
                    
                    string roles = string.Empty;
                    if (User.IsInRole("Admin"))
                        roles += "Admin ";
                    if (User.IsInRole("User"))
                        roles += "User ";
                    
                    lblRoles.Text = !string.IsNullOrEmpty(roles) ? roles : "No roles assigned";
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }
    }
}
