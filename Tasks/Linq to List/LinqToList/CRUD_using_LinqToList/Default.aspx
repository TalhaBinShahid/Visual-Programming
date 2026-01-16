<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CRUD_using_LinqToList.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Management - LINQ to List CRUD</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
            background-color: #f4f4f4;
        }
        .container {
            max-width: 1200px;
            margin: 0 auto;
            background-color: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        h1 {
            color: #333;
            text-align: center;
        }
        .form-section {
            background-color: #f9f9f9;
            padding: 15px;
            margin-bottom: 20px;
            border-radius: 5px;
            border: 1px solid #ddd;
        }
        .form-group {
            margin-bottom: 10px;
        }
        label {
            display: inline-block;
            width: 100px;
            font-weight: bold;
        }
        input[type="text"] {
            width: 300px;
            padding: 5px;
            border: 1px solid #ccc;
            border-radius: 3px;
        }
        .btn {
            padding: 8px 15px;
            margin: 5px;
            border: none;
            border-radius: 3px;
            cursor: pointer;
            font-size: 14px;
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
        }
        .btn-warning {
            background-color: #ffc107;
            color: black;
        }
        .btn-secondary {
            background-color: #6c757d;
            color: white;
        }
        .btn:hover {
            opacity: 0.8;
        }
        .message {
            padding: 10px;
            margin: 10px 0;
            border-radius: 3px;
        }
        .success {
            background-color: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        .error {
            background-color: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        .grid-container {
            margin-top: 20px;
            overflow-x: auto;
        }
        table {
            width: 100%;
            border-collapse: collapse;
        }
        th {
            background-color: #007bff;
            color: white;
            padding: 10px;
            text-align: left;
        }
        td {
            padding: 8px;
            border-bottom: 1px solid #ddd;
        }
        tr:hover {
            background-color: #f5f5f5;
        }
        .search-section {
            margin-bottom: 15px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>User Management System</h1>
            <h3>CRUD Operations using LINQ to List</h3>
            
            <asp:Label ID="lblMessage" runat="server" CssClass="message" Visible="false"></asp:Label>
            
            <div class="form-section">
                <h3>User Details</h3>
                <asp:HiddenField ID="hfUserId" runat="server" Value="0" />
                
                <div class="form-group">
                    <label>Name:</label>
                    <asp:TextBox ID="txtName" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvName" runat="server" 
                        ControlToValidate="txtName" 
                        ErrorMessage="Name is required" 
                        ForeColor="Red" 
                        Display="Dynamic"
                        ValidationGroup="UserForm">*</asp:RequiredFieldValidator>
                </div>
                
                <div class="form-group">
                    <label>Email:</label>
                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" 
                        ControlToValidate="txtEmail" 
                        ErrorMessage="Email is required" 
                        ForeColor="Red" 
                        Display="Dynamic"
                        ValidationGroup="UserForm">*</asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" 
                        ControlToValidate="txtEmail" 
                        ErrorMessage="Invalid email format" 
                        ForeColor="Red" 
                        Display="Dynamic"
                        ValidationExpression="^\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,3}$"
                        ValidationGroup="UserForm">*</asp:RegularExpressionValidator>
                </div>
                
                <div class="form-group">
                    <label>Address:</label>
                    <asp:TextBox ID="txtAddress" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvAddress" runat="server" 
                        ControlToValidate="txtAddress" 
                        ErrorMessage="Address is required" 
                        ForeColor="Red" 
                        Display="Dynamic"
                        ValidationGroup="UserForm">*</asp:RequiredFieldValidator>
                </div>
                
                <div class="form-group">
                    <asp:Button ID="btnAdd" runat="server" Text="Add User" 
                        CssClass="btn btn-success" 
                        OnClick="btnAdd_Click" 
                        ValidationGroup="UserForm" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update User" 
                        CssClass="btn btn-primary" 
                        OnClick="btnUpdate_Click" 
                        Visible="false"
                        ValidationGroup="UserForm" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" 
                        CssClass="btn btn-secondary" 
                        OnClick="btnCancel_Click" 
                        CausesValidation="false" 
                        Visible="false" />
                    <asp:Button ID="btnLoadAPI" runat="server" Text="Load Users from API" 
                        CssClass="btn btn-warning" 
                        OnClick="btnLoadAPI_Click" 
                        CausesValidation="false" />
                </div>
            </div>
            
            <div class="search-section">
                <label>Search:</label>
                <asp:TextBox ID="txtSearch" runat="server" placeholder="Search by name, email, or address"></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" Text="Search" 
                    CssClass="btn btn-primary" 
                    OnClick="btnSearch_Click" 
                    CausesValidation="false" />
                <asp:Button ID="btnShowAll" runat="server" Text="Show All" 
                    CssClass="btn btn-secondary" 
                    OnClick="btnShowAll_Click" 
                    CausesValidation="false" />
            </div>
            
            <div class="grid-container">
                <asp:GridView ID="gvUsers" runat="server" 
                    AutoGenerateColumns="False" 
                    CellPadding="4"
                    OnRowCommand="gvUsers_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" 
                                    Text="Edit" 
                                    CommandName="EditUser" 
                                    CommandArgument='<%# Eval("Id") %>' 
                                    CssClass="btn btn-primary"
                                    CausesValidation="false" />
                                <asp:Button ID="btnDelete" runat="server" 
                                    Text="Delete" 
                                    CommandName="DeleteUser" 
                                    CommandArgument='<%# Eval("Id") %>' 
                                    CssClass="btn btn-danger"
                                    OnClientClick="return confirm('Are you sure you want to delete this user?');"
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
