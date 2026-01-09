<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="NakliyemVar.NewFolder1.WebForm1" %>

<!DOCTYPE html>

<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Giriş Ekranı</title>
    <link rel="stylesheet" href="../Css/LoginAndSignup.css">
</head>
<body>
    <div class="container">
        <div class="form">
            <header>Giriş Yap</header>
            <form runat="server">
                <asp:TextBox ID="TextBox1" runat="server" placeholder="Telefon" TextMode="Phone"></asp:TextBox>
                <asp:TextBox ID="TextBox2" runat="server" placeholder="Şifre" TextMode="Password"></asp:TextBox>

                <!-- Şifremi Unuttum (Yapılacak) -->
                <a href="#">Şifreni mi unuttun?</a>

                <asp:Button ID="Button1" runat="server" Text="Giriş" CssClass="button" OnClick="Button1_Click" />
            </form>
            <div class="signup">
                <span class="signup">
                    Hesabın yok mu? 
                    <asp:HyperLink runat="server" NavigateUrl="~/Web/Signup.aspx" Text="Kayıt Ol"></asp:HyperLink>                   
                </span>
            </div>
        </div>

    </div>
</body>
</html>
