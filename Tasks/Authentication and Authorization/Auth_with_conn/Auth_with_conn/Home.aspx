<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Auth_with_conn.Home" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Home - Welcome</title>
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
            border-bottom: 2px solid #007bff;
            padding-bottom: 15px;
            margin-bottom: 20px;
        }
        h1 {
            color: #333;
            margin: 0;
        }
        .user-info {
            background-color: #e9ecef;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
        }
        .user-info p {
            margin: 5px 0;
        }
        .navigation {
            margin: 20px 0;
        }
        .btn {
            display: inline-block;
            padding: 10px 20px;
            margin: 5px;
            text-decoration: none;
            border-radius: 4px;
            font-weight: bold;
        }
        .btn-primary {
            background-color: #007bff;
            color: white;
        }
        .btn-success {
            background-color: #28a745;
            color: white;
        }
        .btn-danger {
            background-color: #dc3545;
            color: white;
            border: none;
            cursor: pointer;
        }
        .btn:hover {
            opacity: 0.9;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Welcome to the Dashboard</h1>
            </div>
            <div class="user-info">
                <h3>User Information</h3>
                <p><strong>Username:</strong> <asp:Label ID="lblUsername" runat="server"></asp:Label></p>
                <p><strong>Access Level:</strong> <asp:Label ID="lblAccessLevel" runat="server"></asp:Label></p>
            </div>
            <div class="navigation">
                <h3>Quick Navigation</h3>
                <asp:Panel ID="pnlAdminLink" runat="server" Visible="false">
                    <a href="AdminPage.aspx" class="btn btn-primary">Admin Dashboard</a>
                </asp:Panel>
                <asp:Panel ID="pnlUserLink" runat="server" Visible="false">
                    <a href="UserPage.aspx" class="btn btn-success">User Dashboard</a>
                </asp:Panel>
            </div>
            <div>
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn btn-danger" OnClick="btnLogout_Click" />
            </div>
        </div>
    </form>
</body>
</html>
