<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminPanel.aspx.cs" Inherits="NakliyemVar.Web.AdminPanel" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Panel</title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="Users">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource1">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Id" InsertVisible="False" ReadOnly="True" SortExpression="Id" />
                    <asp:BoundField DataField="AD" HeaderText="AD" SortExpression="AD" />
                    <asp:BoundField DataField="SOYAD" HeaderText="SOYAD" SortExpression="SOYAD" />
                    <asp:BoundField DataField="TELEFON" HeaderText="TELEFON" SortExpression="TELEFON" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT [Id], [AD], [SOYAD], [TELEFON] FROM [USERS]"></asp:SqlDataSource>
            <asp:Label ID="Label1" runat="server" Text="Silmek istediğiniz kullanıcının ID'si: "></asp:Label>
            <asp:TextBox ID="UserID" runat="server"></asp:TextBox>
            <asp:Button ID="Button1" runat="server" Text="Sil" Width="115px" OnClick="Button1_Click" />
        </div>

        <br />
        <br />
        <br />
        <br />
        <br />

        <div class="Ilanlar">
            <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource2">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Id" InsertVisible="False" ReadOnly="True" SortExpression="Id" />
                    <asp:BoundField DataField="YUK" HeaderText="YUK" SortExpression="YUK" />
                    <asp:BoundField DataField="AGIRLIK" HeaderText="AGIRLIK" SortExpression="AGIRLIK" />
                    <asp:BoundField DataField="NEREDEN" HeaderText="NEREDEN" SortExpression="NEREDEN" />
                    <asp:BoundField DataField="NEREYE" HeaderText="NEREYE" SortExpression="NEREYE" />
                    <asp:BoundField DataField="FIYAT" HeaderText="FIYAT" SortExpression="FIYAT" />
                    <asp:BoundField DataField="DORSE" HeaderText="DORSE" SortExpression="DORSE" />
                    <asp:BoundField DataField="ISVERENID" HeaderText="ISVERENID" SortExpression="ISVERENID" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SqlDataSource2" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT [Id], [YUK], [AGIRLIK], [NEREDEN], [NEREYE], [FIYAT], [DORSE], [ISVERENID] FROM [ILANLAR]"></asp:SqlDataSource>
            <asp:Label ID="Label2" runat="server" Text="Silmek istediğiniz ilanın ID'si: "></asp:Label>
            <asp:TextBox ID="IlanID" runat="server"></asp:TextBox>
            <asp:Button ID="Button2" runat="server" Text="Sil" Width="115px" OnClick="Button2_Click" />
        </div>

        <br />
        <br />
        <br />
        <br />
        <br />

        <div class="Dorseler">
            <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" DataSourceID="SqlDataSource3">
                <Columns>
                    <asp:BoundField DataField="Id" HeaderText="Id" InsertVisible="False" ReadOnly="True" SortExpression="Id" />
                    <asp:BoundField DataField="DORSE" HeaderText="DORSE" SortExpression="DORSE" />
                </Columns>
            </asp:GridView>
            <asp:SqlDataSource ID="SqlDataSource3" runat="server" ConnectionString="<%$ ConnectionStrings:ConnectionString %>" SelectCommand="SELECT [Id], [DORSE] FROM [DORSELER]"></asp:SqlDataSource>
            <asp:Label ID="Label3" runat="server" Text="Silmek istediğiniz dorsenin ID'si: "></asp:Label>
            <asp:TextBox ID="DorseID" runat="server"></asp:TextBox>
            <asp:Button ID="Button3" runat="server" Text="Sil" Width="115px" OnClick="Button3_Click" />

            <br />

            <asp:Label ID="Label4" runat="server" Text="Eklemek istediğiniz dorsenin adını girin: "></asp:Label>
            <asp:TextBox ID="DorseAdı" runat="server"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Text="Ekle" OnClick="Button4_Click" Width="115px" />
        </div>
    </form>
</body>
</html>
