using System;
using System.Web.Security;
using System.Web.UI;

namespace Auth_with_conn
{
    public partial class UserPage : Page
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
                    int accessLevel = Convert.ToInt32(Session["AccessLevel"]);

                    if (accessLevel == 2) // 2 = User
                    {
                        pnlUserContent.Visible = true;
                        pnlAccessDenied.Visible = false;

                        lblUsername.Text = Session["Username"].ToString();
                        lblAccessLevel.Text = DatabaseHelper.GetAccessLevelName(accessLevel);
                    }
                    else
                    {
                        pnlUserContent.Visible = false;
                        pnlAccessDenied.Visible = true;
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
