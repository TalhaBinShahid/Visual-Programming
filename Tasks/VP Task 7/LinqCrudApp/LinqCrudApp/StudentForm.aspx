<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentForm.aspx.cs" Inherits="LinqCrudApp.StudentForm" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Management System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background: #f5f5f5;
            min-height: 100vh;
            padding: 20px 0;
        }
        .main-card {
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
        }
        .form-card {
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
        }
        .page-title {
            color: #333;
            font-weight: 600;
            margin-bottom: 30px;
        }
        .form-label {
            font-weight: 500;
            color: #555;
        }
        .btn-custom {
            background: #0d6efd;
            color: white;
            border: none;
            padding: 10px 30px;
            border-radius: 5px;
        }
        .btn-custom:hover {
            background: #0b5ed7;
            color: white;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1 class="text-center page-title">Student Management System</h1>

            <div class="row justify-content-center mb-4">
                <div class="col-lg-8">
                    <div class="form-card p-4">
                        <h5 class="mb-4">Add New Student</h5>

                        <div class="row">
                            <div class="col-md-6 mb-3">
                                <label class="form-label">ID</label>
                                <asp:TextBox ID="txtId" runat="server" CssClass="form-control" placeholder="Enter ID"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter name"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Email</label>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Phone</label>
                                <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Enter phone"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">City</label>
                                <asp:TextBox ID="txtCity" runat="server" CssClass="form-control" placeholder="Enter city"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Age</label>
                                <asp:TextBox ID="txtAge" runat="server" CssClass="form-control" placeholder="Enter age"></asp:TextBox>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label">Course</label>
                                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Select Course" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Computer Science" Value="Computer Science"></asp:ListItem>
                                    <asp:ListItem Text="Software Engineering" Value="Software Engineering"></asp:ListItem>
                                    <asp:ListItem Text="Information Technology" Value="Information Technology"></asp:ListItem>
                                    <asp:ListItem Text="Data Science" Value="Data Science"></asp:ListItem>
                                    <asp:ListItem Text="Cyber Security" Value="Cyber Security"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-md-6 mb-3">
                                <label class="form-label d-block">Gender</label>
                                <asp:RadioButtonList ID="rbGender" runat="server" RepeatDirection="Horizontal" CssClass="d-flex gap-3">
                                    <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div class="text-center mt-3">
                            <asp:Button ID="btnAdd" runat="server" Text="Add Student" OnClick="btnAdd_Click" CssClass="btn btn-custom" />
                        </div>

                        <div class="mt-3 text-center">
                            <asp:Label ID="lblMessage" runat="server" CssClass="text-success fw-bold"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="main-card p-4">
                        <h5 class="mb-4">Student List</h5>
                        <div class="table-responsive">
                            <asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="False" 
                                CssClass="table table-hover text-center align-middle"
                                DataKeyNames="ID"
                                OnRowEditing="gvStudents_RowEditing"
                                OnRowCancelingEdit="gvStudents_RowCancelingEdit"
                                OnRowUpdating="gvStudents_RowUpdating"
                                OnRowDeleting="gvStudents_RowDeleting">

                                <Columns>
                                    <asp:BoundField DataField="ID" HeaderText="ID" ReadOnly="True" />
                                    <asp:BoundField DataField="Name" HeaderText="Name" />
                                    <asp:BoundField DataField="Email" HeaderText="Email" />
                                    <asp:BoundField DataField="City" HeaderText="City" />
                                    <asp:BoundField DataField="Age" HeaderText="Age" />
                                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                                    <asp:BoundField DataField="Course" HeaderText="Course" />
                                    <asp:BoundField DataField="Gender" HeaderText="Gender" />
                                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" ButtonType="Button" 
                                        ControlStyle-CssClass="btn btn-sm btn-primary me-1" />
                                </Columns>

                                <HeaderStyle BackColor="#0d6efd" ForeColor="White" Font-Bold="True" />
                                <RowStyle BackColor="White" />
                                <AlternatingRowStyle BackColor="#f8f9fa" />
                                <EditRowStyle BackColor="#e3f2fd" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>