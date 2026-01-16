<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeleteEmployee.aspx.cs" Inherits="LabExamQ2.WebForm1" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Manage Employees</title>
    <style>
        table { border-collapse: collapse; width: 50%; margin-top: 20px; }
        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        th { background-color: #f2f2f2; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style="font-family: Arial; margin: 20px;">
            <h2>Delete Employee Record</h2>

            <label>Enter Employee ID:</label>
            <asp:TextBox ID="txtEmpID" runat="server"></asp:TextBox>
            <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" 
                OnClientClick="return confirm('Are you sure you want to delete this record?');" BackColor="#FF3300" ForeColor="White" />
            
            <br /><br />
            <asp:Label ID="lblMessage" runat="server"></asp:Label>

            <hr />

            <h3>Current Employee List</h3>
            <asp:GridView ID="gvEmployees" runat="server" AutoGenerateColumns="true" EmptyDataText="No records found">
            </asp:GridView>
        </div>
    </form>
</body>
</html>