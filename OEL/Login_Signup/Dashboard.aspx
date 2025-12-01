<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Login_Signup.Dashboard" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <title>User Dashboard</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;700&display=swap" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css">

    <style>
        body {
            background-color: #f4f6f9;
            font-family: 'Poppins', sans-serif;
        }

        .navbar-custom {
            background: #ffffff;
            box-shadow: 0 2px 15px rgba(0,0,0,0.05);
            padding: 15px 0;
        }

        .brand-logo {
            font-weight: 700;
            color: #333;
            font-size: 1.5rem;
        }
        
        .brand-logo span { color: #4e54c8; }

        .main-container {
            margin-top: 50px;
        }

        .welcome-card {
            background: linear-gradient(to right, #4e54c8, #8f94fb);
            color: white;
            border-radius: 20px;
            padding: 40px;
            border: none;
            position: relative;
            overflow: hidden;
            box-shadow: 0 10px 30px rgba(78, 84, 200, 0.3);
        }

        .welcome-card h1 {
            font-weight: 700;
        }

        /* Decorative circle on dashboard */
        .deco-circle {
            position: absolute;
            background: rgba(255,255,255,0.1);
            border-radius: 50%;
            width: 200px;
            height: 200px;
            top: -50px;
            right: -50px;
        }

        .status-badge {
            background: rgba(255,255,255,0.2);
            padding: 5px 15px;
            border-radius: 50px;
            font-size: 0.9rem;
            display: inline-block;
            margin-bottom: 20px;
        }

        .btn-logout-custom {
            background-color: #ffe5e5;
            color: #d63031;
            border: none;
            padding: 8px 20px;
            border-radius: 10px;
            font-weight: 600;
            transition: 0.3s;
        }
        .btn-logout-custom:hover {
            background-color: #d63031;
            color: white;
        }

        .info-grid {
            margin-top: 30px;
        }
        
        .info-card {
            background: white;
            padding: 20px;
            border-radius: 15px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.02);
            text-align: center;
            height: 100%;
        }
        .icon-box {
            font-size: 2rem;
            color: #4e54c8;
            margin-bottom: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Navbar -->
        <nav class="navbar navbar-expand-lg navbar-custom sticky-top">
            <div class="container">
                <a class="navbar-brand brand-logo" href="#">Secure<span>App</span></a>
                <div class="d-flex align-items-center gap-3">
                    <div class="d-none d-md-block text-muted small me-2">
                        Signed in as <asp:Label ID="lblUserNav" runat="server" Text="User" Font-Bold="true"></asp:Label>
                    </div>
                    <asp:Button ID="btnLogout" runat="server" Text="Log Out" CssClass="btn-logout-custom" OnClick="btnLogout_Click" />
                </div>
            </div>
        </nav>

        <!-- Main Content -->
        <div class="container main-container">
            <div class="row">
                <div class="col-12">
                    <div class="welcome-card">
                        <div class="deco-circle"></div>
                        <div class="status-badge"><i class="bi bi-shield-check me-2"></i>Authenticated Session</div>
                        <h1>Hello, <asp:Label ID="lblUser" runat="server" Text="Guest"></asp:Label>!</h1>
                        <p class="lead" style="opacity: 0.9;">Welcome to your secure dashboard area.</p>
                    </div>
                </div>
            </div>

            <!-- Dashboard Widgets -->
            <div class="row info-grid g-4">
                <div class="col-md-4">
                    <div class="info-card">
                        <div class="icon-box"><i class="bi bi-person-circle"></i></div>
                        <h5>Profile</h5>
                        <p class="text-muted small">Manage your personal settings.</p>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="info-card">
                        <div class="icon-box"><i class="bi bi-activity"></i></div>
                        <h5>Activity</h5>
                        <p class="text-muted small">View your recent login history.</p>
                    </div>
                </div>
                <div class="col-md-4">
                    <div class="info-card">
                        <div class="icon-box"><i class="bi bi-gear-fill"></i></div>
                        <h5>Settings</h5>
                        <p class="text-muted small">Configure application preferences.</p>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>