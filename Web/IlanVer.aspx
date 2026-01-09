<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="IlanVer.aspx.cs" Inherits="NakliyemVar.Web.JobPosting" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" type="text/css" href="../Css/IlanVer.css" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="form">
        <asp:TextBox ID="TextBox1" runat="server" placeholder="Yük"></asp:TextBox>
        <asp:TextBox ID="TextBox2" runat="server" placeholder="Ağırlık (kg)" TextMode="Number"></asp:TextBox>
        <asp:TextBox ID="TextBox3" runat="server" placeholder="Nereden"></asp:TextBox>
        <asp:TextBox ID="TextBox4" runat="server" placeholder="Nereye"></asp:TextBox>
        <asp:TextBox ID="TextBox5" runat="server" placeholder="Fiyat" TextMode="Number"></asp:TextBox>
        <asp:TextBox ID="TextBox6" runat="server" placeholder="İletişim"></asp:TextBox>

        <asp:DropDownList ID="DropDownList1" runat="server" Style="width: 300px; height: 55px; border-radius: 6px;
         background-color: #dbdbdb; font-size: 17px">
        </asp:DropDownList>
        <br />
        <br />
    </div>

    <div style="margin: auto">
        <asp:Button ID="Button1" runat="server" Text="İlan Ekle" OnClick="Button1_Click" Style="background-color: #84ff3f;
        width: 150px; height: 50px; border-radius: 6px; border: 1px solid #ddd; font-size: 17px; text-align: center; margin: auto" />
    </div>

</asp:Content>
