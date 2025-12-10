<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="WebApplication2.WebForm2" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Student Management</title>
    <style>
        /* Body & Background */
        body {
            background-image: url('164cf7da7a066d6b879c7b80aa509044.jpg');
            background-size: cover;
            background-position: center;
            background-attachment: fixed;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            margin: 0;
        }

        /* Overlay */
        .overlay {
            min-height: 100vh;
            background-color: rgba(0,0,0,0.6);
            display: flex;
            justify-content: center;
            align-items: center;
            padding: 50px 20px;
        }

        /* Card Container */
        .card {
            background-color: rgba(255,255,255,0.95);
            border-radius: 20px;
            padding: 40px 30px;
            max-width: 600px;
            width: 100%;
            box-shadow: 0 8px 25px rgba(0,0,0,0.4);
            transition: transform 0.3s ease;
        }
        .card:hover { transform: translateY(-5px); }

        /* Heading */
        .heading {
            font-size: 2.8rem;
            color: #1e3c72;
            font-weight: bold;
            text-align: center;
            margin-bottom: 30px;
            text-shadow: 1px 1px 5px rgba(0,0,0,0.3);
            text-transform: uppercase;
            letter-spacing: 2px;
        }

        /* Input Fields */
        .input-table td {
            padding: 12px;
            text-align: left;
            font-weight: bold;
            color: #333;
        }
        .input-table input[type="text"] {
            padding: 10px 12px;
            border-radius: 10px;
            border: 1px solid #ccc;
            width: 100%;
            transition: all 0.3s ease;
        }
        .input-table input[type="text"]:focus {
            border-color: #1e3c72;
            box-shadow: 0 0 8px rgba(30,60,114,0.5);
            outline: none;
        }

        /* Buttons */
        .btn-table td {
            padding: 10px;
        }
        .styled-btn {
            background: linear-gradient(135deg, #1e3c72, #2a5298);
            color: #fff;
            font-weight: bold;
            border: none;
            border-radius: 12px;
            padding: 12px 20px;
            cursor: pointer;
            transition: all 0.3s ease;
            width: 100%;
            box-shadow: 0 4px 10px rgba(0,0,0,0.3);
        }
        .styled-btn:hover {
            background: linear-gradient(135deg, #ff7e5f, #feb47b);
            transform: translateY(-4px);
            box-shadow: 0 8px 20px rgba(0,0,0,0.4);
        }

        /* GridView Styling */
        .gridview-style {
            margin-top: 25px;
            overflow-x: auto;
        }
        .gridview-style table {
            width: 100%;
            border-collapse: collapse;
            border-radius: 10px;
            overflow: hidden;
        }
        .gridview-style th {
            background-color: #1e3c72;
            color: #fff;
            padding: 10px;
            text-align: left;
        }
        .gridview-style tr:nth-child(even) { background-color: #f2f2f2; }
        .gridview-style tr:hover { background-color: #ffebcd; }
        .gridview-style td { padding: 10px; border-bottom: 1px solid #ddd; }

        /* Responsive */
        @media (max-width: 768px) {
            .heading { font-size: 2rem; }
            .styled-btn { padding: 10px; font-size: 0.9rem; }
            .input-table input[type="text"] { width: 100%; }
        }
        @media (max-width: 480px) {
            .heading { font-size: 1.6rem; }
            .card { padding: 25px 20px; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="overlay">
            <div class="card">
                <!-- Heading -->
                <div class="heading">Student Management</div>

                <!-- Input Fields -->
                <table class="input-table">
                    <tr>
                        <td>NAME:</td>
                        <td><asp:TextBox ID="TextBox1" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>ID:</td>
                        <td><asp:TextBox ID="TextBox2" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>ROLL NO:</td>
                        <td><asp:TextBox ID="TextBox3" runat="server"></asp:TextBox></td>
                    </tr>
                    <tr>
                        <td>DEPARTMENT:</td>
                        <td><asp:TextBox ID="TextBox4" runat="server"></asp:TextBox></td>
                    </tr>
                </table>

                <!-- Buttons -->
                <table class="btn-table">
                    <tr>
                        <td><asp:Button ID="Button1" runat="server" Text="Display" CssClass="styled-btn" OnClick="Button1_Click" /></td>
                        <td><asp:Button ID="Button2" runat="server" Text="Add" CssClass="styled-btn" OnClick="Button2_Click" /></td>
                        <td><asp:Button ID="Button3" runat="server" Text="Update" CssClass="styled-btn" OnClick="Button3_Click" /></td>
                        <td><asp:Button ID="Button4" runat="server" Text="Delete" CssClass="styled-btn" OnClick="Button4_Click" /></td>
                        <td><asp:Button ID="Button5" runat="server" Text="Search" CssClass="styled-btn" OnClick="Button5_Click" /></td>
                    </tr>
                </table>

                <!-- GridView -->
                <div class="gridview-style">
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true"></asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
