<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Login_Signup.Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Login</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;600&display=swap" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css">
    
    <style>
        body {
            font-family: 'Poppins', sans-serif;
            background-color: #1a1a1d;
            background-image: radial-gradient(circle at 50% 50%, #4e4376 0%, #2b5876 100%);
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #fff;
        }

        .login-card {
            background: rgba(255, 255, 255, 0.1);
            backdrop-filter: blur(15px);
            border: 1px solid rgba(255, 255, 255, 0.1);
            border-radius: 15px;
            padding: 50px 40px;
            width: 100%;
            max-width: 400px;
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.5);
            text-align: center;
        }

        .avatar {
            width: 80px;
            height: 80px;
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border-radius: 50%;
            margin: 0 auto 20px;
            display: flex;
            align-items: center;
            justify-content: center;
            font-size: 40px;
            box-shadow: 0 5px 15px rgba(245, 87, 108, 0.4);
        }

        h3 {
            margin-bottom: 30px;
            font-weight: 600;
        }

        .input-group-custom {
            position: relative;
            margin-bottom: 25px;
        }

        .input-group-custom i {
            position: absolute;
            top: 15px;
            left: 15px;
            color: rgba(255,255,255,0.7);
        }

        .form-control-custom {
            width: 100%;
            background: transparent;
            border: none;
            border-bottom: 2px solid rgba(255,255,255,0.2);
            padding: 10px 10px 10px 45px;
            color: #fff;
            font-size: 1rem;
            outline: none;
            transition: 0.3s;
        }

        .form-control-custom:focus {
            border-bottom-color: #f5576c;
        }

        .btn-login {
            background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%);
            border: none;
            border-radius: 50px;
            padding: 12px 30px;
            color: white;
            font-weight: bold;
            width: 100%;
            margin-top: 10px;
            box-shadow: 0 5px 15px rgba(245, 87, 108, 0.3);
            transition: 0.3s;
        }

        .btn-login:hover {
            transform: scale(1.05);
            box-shadow: 0 8px 20px rgba(245, 87, 108, 0.5);
        }

        .footer-link {
            margin-top: 20px;
            font-size: 0.85rem;
            color: rgba(255,255,255,0.6);
        }
        .footer-link a {
            color: #f093fb;
            text-decoration: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <div class="avatar">
                <i class="bi bi-person-fill"></i>
            </div>
            <h3>Welcome Back</h3>

            <div class="mb-3">
                 <asp:Label ID="lblMsg" runat="server" CssClass="text-danger small fw-bold" />
            </div>

            <div class="input-group-custom">
                <i class="bi bi-envelope"></i>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control-custom" placeholder="Username" />
            </div>

            <div class="input-group-custom">
                <i class="bi bi-lock-fill"></i>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control-custom" placeholder="Password" />
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="LOGIN" CssClass="btn-login" OnClick="btnLogin_Click" />

            <div class="footer-link">
                Don't have an account? <a href="SignUp.aspx">Sign Up</a>
            </div>
        </div>
    </form>
</body>
</html>