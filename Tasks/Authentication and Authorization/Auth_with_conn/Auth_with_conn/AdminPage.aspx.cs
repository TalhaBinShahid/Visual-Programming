using System;
using System.Web.Security;
using System.Web.UI;

namespace Auth_with_conn
{
    public partial class AdminPage : Page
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

                    if (accessLevel == 1) // 1 = Admin
                    {
                        pnlAdminContent.Visible = true;
                        pnlAccessDenied.Visible = false;

                        lblAdminName.Text = Session["Username"].ToString();
                        LoadUsers();
                    }
                    else
                    {
                        pnlAdminContent.Visible = false;
                        pnlAccessDenied.Visible = true;
                    }
                }
                else
                {
                    Response.Redirect("~/Login.aspx");
                }
            }
        }

        private void LoadUsers()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                gvUsers.DataSource = dbHelper.GetAllUsers();
                gvUsers.DataBind();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error loading users: " + ex.Message + "');</script>");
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
