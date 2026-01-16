using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using CRUD_using_LinqToList.Models;
using CRUD_using_LinqToList.Services;

namespace CRUD_using_LinqToList
{
    public partial class Default : System.Web.UI.Page
    {
        private static UserService userService = new UserService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGridView();
            }
        }

        protected void btnLoadAPI_Click(object sender, EventArgs e)
        {
            try
            {
                userService.LoadUsersFromAPI();
                BindGridView();
                ShowMessage("Users loaded successfully from API!", "success");
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading users from API: " + ex.Message, "error");
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    User newUser = new User
                    {
                        Name = txtName.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Address = txtAddress.Text.Trim()
                    };

                    userService.AddUser(newUser);
                    BindGridView();
                    ClearForm();
                    ShowMessage("User added successfully!", "success");
                }
                catch (Exception ex)
                {
                    ShowMessage("Error adding user: " + ex.Message, "error");
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    int userId = Convert.ToInt32(hfUserId.Value);
                    User user = new User
                    {
                        Id = userId,
                        Name = txtName.Text.Trim(),
                        Email = txtEmail.Text.Trim(),
                        Address = txtAddress.Text.Trim()
                    };

                    bool updated = userService.UpdateUser(user);
                    if (updated)
                    {
                        BindGridView();
                        ClearForm();
                        ShowMessage("User updated successfully!", "success");
                    }
                    else
                    {
                        ShowMessage("User not found!", "error");
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error updating user: " + ex.Message, "error");
                }
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditUser")
            {
                User user = userService.GetUserById(userId);
                if (user != null)
                {
                    hfUserId.Value = user.Id.ToString();
                    txtName.Text = user.Name;
                    txtEmail.Text = user.Email;
                    txtAddress.Text = user.Address;

                    btnAdd.Visible = false;
                    btnUpdate.Visible = true;
                    btnCancel.Visible = true;
                    btnLoadAPI.Enabled = false;
                }
            }
            else if (e.CommandName == "DeleteUser")
            {
                try
                {
                    bool deleted = userService.DeleteUser(userId);
                    if (deleted)
                    {
                        BindGridView();
                        ShowMessage("User deleted successfully!", "success");
                    }
                    else
                    {
                        ShowMessage("User not found!", "error");
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error deleting user: " + ex.Message, "error");
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            var results = userService.SearchUsers(searchTerm);
            gvUsers.DataSource = results;
            gvUsers.DataBind();

            if (results.Count == 0)
            {
                ShowMessage("No users found matching your search criteria.", "error");
            }
            else
            {
                ShowMessage($"Found {results.Count} user(s).", "success");
            }
        }

        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            BindGridView();
        }

        private void BindGridView()
        {
            var users = userService.GetAllUsers();
            gvUsers.DataSource = users;
            gvUsers.DataBind();
        }

        private void ClearForm()
        {
            hfUserId.Value = "0";
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtAddress.Text = string.Empty;

            btnAdd.Visible = true;
            btnUpdate.Visible = false;
            btnCancel.Visible = false;
            btnLoadAPI.Enabled = true;

            lblMessage.Visible = false;
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "message " + type;
            lblMessage.Visible = true;
        }
    }
}
