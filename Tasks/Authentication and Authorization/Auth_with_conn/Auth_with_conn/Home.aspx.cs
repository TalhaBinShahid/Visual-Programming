using System;
using System.Web.Security;
using System.Web.UI;

namespace Auth_with_conn
{
    public partial class Home : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!User.Identity.IsAuthenticated)
                {
                    Response.Redirect("~/Login.aspx");
                }

                if (Session["Username"] != null && Session["AccessLevel"] != null)
                {
                    lblUsername.Text = Session["Username"].ToString();
                    
                    int accessLevel = Convert.ToInt32(Session["AccessLevel"]);
                    lblAccessLevel.Text = DatabaseHelper.GetAccessLevelName(accessLevel);
                    
                    if (accessLevel == 1)
                    {
                        pnlAdminLink.Visible = true;
                    }
                    else if (accessLevel == 2)
                    {
                        pnlUserLink.Visible = true;
                    }
                }
                else
                {
                    Response.Redirect("~/Login.aspx");
                }
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect("~/Login.aspx");
        }
    }
}
