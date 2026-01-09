<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Ilanlar.aspx.cs" Inherits="NakliyemVar.WebForm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="../Css/Ilanlar.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script>
    function getLocationAndSubmit() {
        if (navigator.geolocation) {
            navigator.geolocation.getCurrentPosition(sendPositionToServer, handleLocationError);
        } else {
            alert("Tarayıcınız konum almayı desteklemiyor.");
        }
    }

    function sendPositionToServer(position) {
        var lat = position.coords.latitude;
        var lon = position.coords.longitude;

        // Google veya OpenCage gibi servisle şehir bilgisi alınabilir:
        fetch(`https://api.bigdatacloud.net/data/reverse-geocode-client?latitude=${lat}&longitude=${lon}&localityLanguage=tr`)
            .then(response => response.json())
            .then(data => {
                var city = data.city;

                // Şehri gizli input'a yaz ve formu gönder
                document.getElementById('<%= hiddenCity.ClientID %>').value = city;
                __doPostBack('<%= CheckBox2.UniqueID %>', '');
            });
    }

    function handleLocationError(error) {
        alert("Konum alınamadı: " + error.message);
    }
    </script>

    <h1>İlanlar</h1>

    <div>
        <asp:CheckBox ID="CheckBox1" runat="server" AutoPostBack="true" Text="Dorseme uygun ilanları göster" OnCheckedChanged="CheckBox1_CheckedChanged" />
        <br />
        <asp:CheckBox ID="CheckBox2" runat="server" AutoPostBack="true" Text="Konumuma yakın ilanları göster" OnCheckedChanged="CheckBox2_CheckedChanged" onclick="getLocationAndSubmit" />
    </div>
    <div>
        <asp:HiddenField ID="hiddenCity" runat="server" />

    </div>
        <br />
    <div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="True" CssClass="ilanGrid">
        </asp:GridView>     
    </div>
        <br />
    <div>
        <asp:Button ID="Button1" runat="server" Text="İlan Ekle" CssClass="Button" Visible="true" OnClick="Button1_Click" />
        <asp:Button ID="Button2" runat="server" Text="İlanlarım" CssClass="Button" Visible="true" OnClick="Button2_Click" />
    </div>

</asp:Content>



