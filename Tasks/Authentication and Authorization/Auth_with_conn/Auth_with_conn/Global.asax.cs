using System;
using System.Web;
using System.Web.Security;

namespace Auth_with_conn
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
        }

        protected void Session_Start(object sender, EventArgs e)
        {
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
        }

        protected void Application_Error(object sender, EventArgs e)
        {
        }

        protected void Session_End(object sender, EventArgs e)
        {
            Session.Clear();
        }

        protected void Application_End(object sender, EventArgs e)
        {
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            string path = Request.Path.ToLower();
            
            if (!path.Contains("login.aspx") && !path.Contains(".axd") && !path.Contains(".css") && !path.Contains(".js"))
            {
                if (!Request.IsAuthenticated)
                {
                    Response.Redirect("~/Login.aspx");
                }
                else
                {
                    if (Session["AccessLevel"] == null)
                    {
                        FormsAuthentication.SignOut();
                        Session.Abandon();
                        Response.Redirect("~/Login.aspx");
                    }
                    else
                    {
                        int accessLevel = Convert.ToInt32(Session["AccessLevel"]);

                        // 1 = Admin, 2 = User
                        if (path.Contains("adminpage.aspx") && accessLevel != 1)
                        {
                            Response.Redirect("~/Home.aspx");
                        }
                        else if (path.Contains("userpage.aspx") && accessLevel != 2)
                        {
                            Response.Redirect("~/Home.aspx");
                        }
                    }
                }
            }
        }
    }
}
