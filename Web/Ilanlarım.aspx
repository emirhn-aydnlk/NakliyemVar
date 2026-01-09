<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Ilanlarım.aspx.cs" Inherits="NakliyemVar.Web.Ilanlarım" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h1>ilanlarim</h1>
    <br />

    <div>
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>
    </div>

    <br />
    <div>
        <asp:Label ID="Label1" runat="server" Text="Silmek istediğiniz ilanınızın ID'sini girin: "></asp:Label>
        <asp:TextBox ID="TextBox1" runat="server" ></asp:TextBox>
        <asp:Button ID="Button1" runat="server" Text="Sil" Style="width: 80px; height: 30px; border-radius: 8px; background-color: #00ff21; border: 1px; margin-left: 5px;" OnClick="Button1_Click" />
    </div>
</asp:Content>
