<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Ayarlar.aspx.cs" Inherits="NakliyemVar.Web.Ayarlar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="../Css/Settings.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="userInfo">
        <asp:Image ID="userPhoto" runat="server" Style="border-radius: 90px; width: 180px; height: 180px" />
        <asp:Label ID="userNameLabel" runat="server" Style="font-size: 30px"></asp:Label>
    </div>
    <br />
    <div class="settings">
        <div class="name">
            <asp:Label ID="nameLabel" runat="server" Text="Ad: " Style="color: #009579; font-size: 20px; font-family: 'Poppins', sans-serif; margin-right: 34px;"></asp:Label>
            <asp:TextBox ID="nameTextBox" runat="server" Style="width: 300px; height: 40px; font-size: large; border-radius: 10px; padding: 8px; margin-right: 20px;"></asp:TextBox>
            <asp:Button ID="nameButton" runat="server" Text="Kaydet" Style="width: 80px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px" OnClick="nameButton_Click" />
            <asp:Label ID="Label1" runat="server" Text=""></asp:Label>
        </div>
        <br />
        <div class="surname">
            <asp:Label ID="surnameLabel" runat="server" Text="Soyad: " Style="color: #009579; font-size: 20px; font-family: 'Poppins', sans-serif;"></asp:Label>
            <asp:TextBox ID="surnameTextBox" runat="server" Style="width: 300px; height: 40px; font-size: large; border-radius: 10px; padding: 8px; margin-right: 20px;"></asp:TextBox>
            <asp:Button ID="surnameButton" runat="server" Text="Kaydet" Style="width: 80px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px" OnClick="surnameButton_Click" />
        </div>
        <br />
        <div class="password">
            <asp:Label ID="passwordLabel" runat="server" Text="Şifre: " Style="color: #009579; font-size: 20px; font-family: 'Poppins', sans-serif; margin-right: 16px;"></asp:Label>
            <asp:TextBox ID="passwordTextBox" runat="server" Style="width: 300px; height: 40px; font-size: large; border-radius: 10px; padding: 8px; margin-right: 20px;"></asp:TextBox>
            <asp:Button ID="passwordButton" runat="server" Text="Kaydet" Style="width: 80px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px" OnClick="passwordButton_Click" />
        </div>
        <br />
        <div class="trailer">
            <asp:Label ID="trailerLabel" runat="server" Text="Dorse Seç: " Style="color: #009579; font-size: 20px; font-family: 'Poppins', sans-serif;"></asp:Label>
            <asp:DropDownList ID="DropDownList1" runat="server" Style="width: 260px; height: 40px; border-radius: 6px; background-color: #dbdbdb; font-size: 17px; margin-right: 20px;">
            </asp:DropDownList>
            <asp:Button ID="trailerButton" runat="server" Text="Kaydet" Style="width: 80px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px" OnClick="trailerButton_Click" />
        </div>
        <br />
        <div class="photo">
            <asp:Label ID="photoLabel" runat="server" Text="Fotoğraf: " Style="color: #009579; font-size: 20px; font-family: 'Poppins', sans-serif;"></asp:Label>
            <asp:Button ID="FotoSec" runat="server" Text="Fotoğraf Seç" Style="width: 130px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px; margin-right: 20px;" OnClick="FotoSec_Click"/>
            <asp:Button ID="Kaydet" runat="server" Text="Kaydet" Style="width: 80px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px"  />
            <asp:Label ID="Label2" runat="server" Text="Label"></asp:Label>
            <!-- File upload ekranı eklenecek!! -->
            <!-- Kaydet butonu eklenecek -->
        </div>
    </div>
</asp:Content>
