<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm6.aspx.cs" Inherits="WebApplication2.WebForm6" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login Page</title>
    <style type="text/css">
        /* Background */
        body {
            background: url('https://images.unsplash.com/photo-1522202176988-66273c2fd55f') no-repeat center center/cover;
            margin: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        /* Glassmorphism Card */
        .login-card {
            background: rgba(255, 255, 255, 0.15);
            backdrop-filter: blur(12px);
            border: 1px solid rgba(255, 255, 255, 0.3);
            border-radius: 20px;
            padding: 40px 30px;
            width: 320px;
            text-align: center;
            box-shadow: 0 8px 25px rgba(0,0,0,0.4);
        }

        .login-card h2 {
            color: #fff;
            margin-bottom: 25px;
            font-size: 2rem;
            letter-spacing: 1px;
        }

        /* Input Fields */
        .login-input {
            width: 100%;
            padding: 12px 15px;
            margin: 12px 0;
            border: none;
            border-radius: 10px;
            outline: none;
            font-size: 1rem;
            background: rgba(255,255,255,0.9);
            transition: 0.3s;
        }

        .login-input:focus {
            box-shadow: 0 0 10px rgba(255,255,255,0.8);
        }

        /* Button */
        .login-btn {
            width: 100%;
            padding: 12px;
            background: linear-gradient(135deg, #00c6ff, #0072ff);
            color: #fff;
            font-weight: bold;
            border: none;
            border-radius: 10px;
            cursor: pointer;
            margin-top: 15px;
            transition: all 0.3s ease;
        }

        .login-btn:hover {
            background: linear-gradient(135deg, #ff512f, #dd2476);
            transform: scale(1.05);
        }

        /* Link */
        .extra-link {
            margin-top: 15px;
            color: #eee;
            font-size: 0.9rem;
        }
        .extra-link a {
            color: #00c6ff;
            text-decoration: none;
            font-weight: bold;
        }
        .extra-link a:hover {
            color: #ff512f;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-card">
            <h2>Welcome</h2>

            <asp:TextBox ID="TextBox1" runat="server" CssClass="login-input" placeholder="Username"></asp:TextBox>
            <asp:TextBox ID="TextBox2" runat="server" CssClass="login-input" TextMode="Password" placeholder="Password"></asp:TextBox>

            <asp:Button ID="Button1" runat="server" Text="Login" CssClass="login-btn" OnClick="Button1_Click" />

            <div class="extra-link">
                Don’t have an account? <a href="Register.aspx">Register</a>
            </div>
        </div>
    </form>
</body>
</html>
