<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication2.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Library Management System</title>
    <style type="text/css">
        /* Body and background */
        body {
            background-image: url('premium_photo-1677567996070-68fa4181775a.jpg');
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
            background-attachment: fixed;
            margin: 0;
            padding: 0;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        /* Overlay for readability */
        .overlay {
            width: 100%;
            min-height: 100vh;
            background-color: rgba(0,0,0,0.6);
            display: flex;
            flex-direction: column;
            align-items: center;
            padding: 40px 20px;
        }

        /* Heading style */
        .heading {
            color: #fff;
            font-size: 3rem;
            font-weight: bold;
            text-align: center;
            margin-bottom: 50px;
            text-shadow: 3px 3px 8px rgba(0,0,0,0.7);
            letter-spacing: 3px;
            text-transform: uppercase;
            animation: fadeInDown 1.5s ease;
        }

        /* Heading animation */
        @keyframes fadeInDown {
            0% { opacity: 0; transform: translateY(-50px); }
            100% { opacity: 1; transform: translateY(0); }
        }

        /* Button table style */
        .button-table {
            margin-bottom: 40px;
        }

        .button-table td {
            padding: 10px;
        }

        /* Styled buttons */
        .styled-btn {
            background: linear-gradient(135deg, #1e3c72, #2a5298);
            color: white;
            border: none;
            border-radius: 12px;
            padding: 15px 25px;
            font-weight: bold;
            font-size: 1.1rem;
            cursor: pointer;
            transition: all 0.3s ease;
            width: 150px;
            box-shadow: 0 4px 10px rgba(0,0,0,0.3);
        }

        .styled-btn:hover {
            background: linear-gradient(135deg, #ff7e5f, #feb47b);
            transform: translateY(-5px);
            box-shadow: 0 10px 25px rgba(0,0,0,0.4);
        }

        /* GridView style */
        .gridview-style {
            background-color: rgba(255,255,255,0.95);
            border-radius: 12px;
            box-shadow: 0 6px 15px rgba(0,0,0,0.3);
            padding: 15px;
            width: 900px;
            max-width: 100%;
            overflow-x: auto;
        }

        /* Responsive */
        @media (max-width: 768px) {
            .heading { font-size: 2.2rem; }
            .styled-btn { font-size: 1rem; padding: 12px 20px; width: 130px; }
        }

        @media (max-width: 480px) {
            .heading { font-size: 1.8rem; }
            .gridview-style { width: 100%; }
            .styled-btn { width: 100px; font-size: 0.9rem; padding: 10px 15px; }
        }

        /* Table hover and alternate row color for GridView */
        .gridview-style table {
            width: 100%;
            border-collapse: collapse;
        }

        .gridview-style th {
            background-color: #1e3c72;
            color: white;
            padding: 10px;
            text-align: left;
        }

        .gridview-style tr:nth-child(even) {
            background-color: #f2f2f2;
        }

        .gridview-style tr:hover {
            background-color: #ffebcd;
        }

        .gridview-style td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="overlay">
            <!-- Heading -->
            <div class="heading">College Library Management System</div>

            <!-- Buttons -->
            <table class="button-table">
                <tr>
                    <td><asp:Button ID="Button1" runat="server" Text="Student" CssClass="styled-btn" OnClick="Button1_Click" /></td>
                    <td><asp:Button ID="Button2" runat="server" Text="Book" CssClass="styled-btn" OnClick="Button2_Click" /></td>
                    <td><asp:Button ID="Button3" runat="server" Text="Librarian" CssClass="styled-btn" OnClick="Button3_Click" /></td>
                    <td><asp:Button ID="Button4" runat="server" Text="Borrowing" CssClass="styled-btn" OnClick="Button4_Click" /></td>
                    <td><asp:Button ID="Button5" runat="server" Text="Exit" CssClass="styled-btn" OnClick="Button5_Click" /></td>
                </tr>
            </table>

            <!-- GridView -->
        </div>
    </form>
</body>
</html>
