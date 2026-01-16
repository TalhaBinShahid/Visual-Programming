<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminPage.aspx.cs" Inherits="Auth_with_conn.AdminPage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Dashboard</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 20px;
            background-color: #f4f4f4;
        }
        .container {
            max-width: 1200px;
            margin: 0 auto;
            background-color: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .header {
            border-bottom: 3px solid #dc3545;
            padding-bottom: 15px;
            margin-bottom: 20px;
        }
        h1 {
            color: #dc3545;
            margin: 0;
        }
        .admin-info {
            background-color: #fff3cd;
            padding: 15px;
            border-radius: 5px;
            margin-bottom: 20px;
            border-left: 4px solid #ffc107;
        }
        .grid-container {
            margin: 20px 0;
        }
        table {
            width: 100%;
            border-collapse: collapse;
        }
        table th {
            background-color: #dc3545;
            color: white;
            padding: 12px;
            text-align: left;
        }
        table td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
        }
        table tr:hover {
            background-color: #f5f5f5;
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
                <h1>Admin Dashboard</h1>
            </div>
            
            <asp:Panel ID="pnlAccessDenied" runat="server" Visible="false">
                <div class="access-denied">
                    <h2>Access Denied</h2>
                    <p>You do not have permission to access this page.</p>
                    <a href="Home.aspx" class="btn btn-secondary">Go to Home</a>
                </div>
            </asp:Panel>

            <asp:Panel ID="pnlAdminContent" runat="server" Visible="false">
                <div class="admin-info">
                    <h3>Administrator Access</h3>
                    <p><strong>Logged in as:</strong> <asp:Label ID="lblAdminName" runat="server"></asp:Label></p>
                    <p>You have full administrative privileges.</p>
                </div>

                <div class="grid-container">
                    <h3>All Users in System</h3>
                    <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="true" 
                        CssClass="table" GridLines="None">
                    </asp:GridView>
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
