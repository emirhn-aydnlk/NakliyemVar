<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="NakliyemVar.NewFolder1.WebForm2" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Kayıt Ekranı</title>
    <link rel="stylesheet" href="../Css/LoginAndSignup.css">
</head>
<body>
    <div class="container">
        <div class="form">
            <header>Kayıt Ol</header>
            <form runat="server" class="signup-form">
                <asp:TextBox ID="TextBox1" runat="server" placeholder="Ad"></asp:TextBox>
                <asp:TextBox ID="TextBox2" runat="server" placeholder="Soyad"></asp:TextBox>
                <asp:TextBox ID="TextBox3" runat="server" placeholder="Telefon" TextMode="Phone"></asp:TextBox>
                <asp:TextBox ID="TextBox4" runat="server" placeholder="Şifre" TextMode="Password"></asp:TextBox>
                    <div>
                        <asp:RadioButton ID="rbtnOption1" runat="server" GroupName="Options" Text="Nakliyeci"/>
                        <asp:RadioButton ID="rbtnOption2" runat="server" GroupName="Options" Text="İşveren"/>
                        
                    </div>
                <asp:Button ID="Button1" runat="server" Text="Kayıt" CssClass="button" OnClick="Button1_Click"/>                    
            </form>
            <div class="signup">
                <span class="signup">
                    Zaten bir hesabın var mı? 
                    <asp:HyperLink runat="server" NavigateUrl="~/Web/Login.aspx" Text="Giriş Yap"></asp:HyperLink>
                </span>
            </div>
        </div>
    </div>
   
</body>
</html>

