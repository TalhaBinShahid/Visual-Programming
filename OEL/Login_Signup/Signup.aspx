<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="Login_Signup.Signup" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Join Us</title>
    <!-- Google Fonts -->
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;600&display=swap" rel="stylesheet">
    <!-- Bootstrap 5 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <!-- Icons -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css">
    
    <style>
        body {
            font-family: 'Poppins', sans-serif;
            background-color: #0f0c29;
            background-image: linear-gradient(315deg, #0f0c29 0%, #302b63 74%, #24243e 100%);
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #fff;
            overflow: hidden;
        }

        /* Glassmorphism Card */
        .glass-card {
            background: rgba(255, 255, 255, 0.05);
            backdrop-filter: blur(10px);
            border-top: 1px solid rgba(255, 255, 255, 0.2);
            border-left: 1px solid rgba(255, 255, 255, 0.2);
            border-radius: 20px;
            box-shadow: 20px 20px 50px rgba(0,0,0,0.5);
            padding: 40px;
            width: 100%;
            max-width: 450px;
            position: relative;
        }

        h3 {
            font-weight: 600;
            letter-spacing: 2px;
            text-transform: uppercase;
            background: linear-gradient(to right, #00f260, #0575E6);
            -webkit-background-clip: text;
            -webkit-text-fill-color: transparent;
        }

        /* Custom Input Styling */
        .form-control {
            background: rgba(0, 0, 0, 0.2);
            border: none;
            border-radius: 30px;
            padding: 15px 20px;
            color: #fff;
            margin-bottom: 15px;
            transition: 0.3s;
        }

        .form-control:focus {
            background: rgba(0, 0, 0, 0.4);
            box-shadow: 0 0 10px rgba(5, 117, 230, 0.5);
            color: #fff;
        }

        .form-control::placeholder {
            color: rgba(255, 255, 255, 0.5);
        }

        /* Labels hidden visually but kept for accessibility if needed, 
           or styled as small captions */
        label {
            display: none; 
        }

        /* Button Styling */
        .btn-custom {
            background: linear-gradient(to right, #00f260, #0575E6);
            border: none;
            border-radius: 30px;
            padding: 12px;
            font-weight: 600;
            width: 100%;
            transition: 0.4s;
            color: white;
            box-shadow: 0 4px 15px rgba(0, 242, 96, 0.4);
        }

        .btn-custom:hover {
            transform: translateY(-2px);
            box-shadow: 0 6px 20px rgba(0, 242, 96, 0.6);
            color: white;
        }

        .link-text {
            color: rgba(255, 255, 255, 0.6);
            text-decoration: none;
            font-size: 0.9rem;
        }
        
        .link-text a {
            color: #00f260;
            font-weight: bold;
        }

        /* Floating shapes for background */
        .circle {
            position: absolute;
            border-radius: 50%;
            background: linear-gradient(#00f260, #0575E6);
            z-index: -1;
        }
        .circle-1 { width: 200px; height: 200px; top: -50px; left: -50px; opacity: 0.4; }
        .circle-2 { width: 300px; height: 300px; bottom: -100px; right: -100px; opacity: 0.2; }

    </style>
</head>
<body>
    <!-- Decorative background blobs -->
    <div class="circle circle-1"></div>
    <div class="circle circle-2"></div>

    <form id="form1" runat="server">
        <div class="glass-card">
            <div class="text-center mb-5">
                <h3>Create Account</h3>
                <small class="text-white-50">Start your journey with us</small>
            </div>

            <div class="mb-3">
                <asp:Label ID="lblMsg" runat="server" CssClass="d-block text-center text-warning fw-bold small" />
            </div>

            <div class="mb-3">
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="Choose a Username" />
            </div>

            <div class="mb-3">
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" placeholder="Create Password" />
            </div>

            <div class="mb-3">
                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Full Name" />
            </div>

            <div class="mb-3">
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email Address" />
            </div>

            <div class="mt-4">
                <asp:Button ID="btnSignUp" runat="server" Text="REGISTER" CssClass="btn-custom" OnClick="btnSignUp_Click" />
            </div>

            <div class="text-center mt-4 link-text">
                Already a member? <a href="Login.aspx">Log In</a>
            </div>
        </div>
    </form>
</body>
</html>