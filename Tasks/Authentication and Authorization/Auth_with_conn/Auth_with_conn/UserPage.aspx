<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserPage.aspx.cs" Inherits="Auth_with_conn.UserPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Dashboard</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 20px;
            background-color: #f4f4f4;
        }
        .container {
            max-width: 1000px;
            margin: 0 auto;
            background-color: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .header {
            border-bottom: 3px solid #28a745;
            padding-bottom: 15px;
            margin-bottom: 20px;
        }
        h1 {
            color: #28a745;
            margin: 0;
        }
        .user-info {
            background-color: #d4edda;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
            border-left: 4px solid #28a745;
        }
        .content-section {
            margin: 20px 0;
            padding: 20px;
            background-color: #f8f9fa;
            border-radius: 5px;
        }
        .btn {
            display: inline-block;
            padding: 10px 20px;
            margin: 5px;
            text-decoration: none;
            border-radius: 4px;
            font-weight: bold;
            border: none;
            cursor: pointer;
        }
        .btn-secondary {
            background-color: #6c757d;
            color: white;
        }
        .btn-danger {
            background-color: #dc3545;
            color: white;
        }
        .btn:hover {
            opacity: 0.9;
        }
        .access-denied {
            background-color: #f8d7da;
            color: #721c24;
            padding: 20px;
            border-radius: 5px;
            text-align: center;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>User Dashboard</h1>
            </div>
            
            <asp:Panel ID="pnlAccessDenied" runat="server" Visible="false">
                <div class="access-denied">
                    <h2>Access Denied</h2>
                    <p>You do not have permission to access this page.</p>
                    <a href="Home.aspx" class="btn btn-secondary">Go to Home</a>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlUserContent" runat="server" Visible="false">
                <div class="user-info">
                    <h3>User Profile</h3>
                    <p><strong>Username:</strong> <asp:Label ID="lblUsername" runat="server"></asp:Label></p>
                    <p><strong>Access Level:</strong> <asp:Label ID="lblAccessLevel" runat="server"></asp:Label></p>
                </div>

                <div class="content-section">
                    <h3>Welcome to Your Dashboard</h3>
                    <p>This is your personal user dashboard. You have standard user access privileges.</p>
                    <p>Here you can view your profile information and access user-level features.</p>
                </div>

                <div class="content-section">
                    <h3>Your Activities</h3>
                    <ul>
                        <li>View your profile</li>
                        <li>Update your settings</li>
                        <li>Access user resources</li>
                    </ul>
                </div>

                <div>
                    <a href="Home.aspx" class="btn btn-secondary">Back to Home</a>
                    <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-danger" OnClick="btnLogout_Click" />
                </div>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
