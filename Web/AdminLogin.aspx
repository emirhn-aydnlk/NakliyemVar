<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="NakliyemVar.Admin.AdminLogin" %>

<!DOCTYPE html>
<html lang="tr">
<head>
    <meta charset="utf-8">
    <title>Admin Login Panel</title>
    <link rel="stylesheet" href="../Css/AdminLogin.css" />
</head>
<body>
    <div class="container">
        <div class="contact-form">
            <img src="../Images/AdminImg.png" class="admin-img" />
            <h2>Admin Paneli</h2>
            <form runat="server">
                <div class="txtb">
                    <asp:TextBox ID="TextBox1" runat="server" placeholder="kullanıcı adı"></asp:TextBox>
                </div>
                <div class="txtb">
                    <asp:TextBox ID="TextBox2" runat="server" placeholder="şifre" TextMode="Password"></asp:TextBox>
                </div>
                <asp:Button ID="Button1" runat="server" Text="Giriş" CssClass="logbtn" OnClick="Button1_Click"/>
            </form>
        </div>
    </div>
</body>
</html>

