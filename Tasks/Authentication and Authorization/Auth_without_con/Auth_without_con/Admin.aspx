<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Admin.aspx.cs" Inherits="Auth_without_con.Admin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Page</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f5f5f5;
            margin: 0;
            padding: 20px;
        }
        .container {
            max-width: 800px;
            margin: 0 auto;
            background-color: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        h1 {
            color: #d32f2f;
            border-bottom: 2px solid #d32f2f;
            padding-bottom: 10px;
        }
        .admin-badge {
            background-color: #ffebee;
            padding: 15px;
            border-left: 4px solid #d32f2f;
            margin-bottom: 20px;
        }
        .back-link, .btn-logout {
            display: inline-block;
            padding: 10px 20px;
            margin: 5px;
            color: white;
            text-decoration: none;
            border-radius: 4px;
            border: none;
            cursor: pointer;
            font-size: 14px;
        }
        .back-link {
            background-color: #2196F3;
        }
        .back-link:hover {
            background-color: #0b7dda;
        }
        .btn-logout {
            background-color: #f44336;
        }
        .btn-logout:hover {
            background-color: #da190b;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Admin Page</h1>
            
            <div class="admin-badge">
                <strong>?? Restricted Area - Admin Only</strong><br />
                This page is only accessible to users with Admin role.
            </div>

            <p>
                Welcome, <asp:Label ID="lblUsername" runat="server" Font-Bold="true" />!
            </p>

            <p>
                You have successfully accessed the Admin page. Only users with the Admin role can view this content.
            </p>

            <div>
                <a href="Default.aspx" class="back-link">Back to Home</a>
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn-logout" OnClick="btnLogout_Click" />
            </div>
        </div>
    </form>
</body>
</html>
