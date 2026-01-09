using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace NakliyemVar.NewFolder1
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private byte[] GetImageBytes(string filePath)
        {
            return System.IO.File.ReadAllBytes(filePath);
        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            int ISVEREN = rbtnOption2.Checked ? 1 : 0;

            conn.Open();

            // Kullanıcının girdiği telefon numarasının daha önce kayıtlı olup olmadığını kontrol ediyoruz
            SqlCommand kontrol = new SqlCommand("SELECT COUNT(*) FROM USERS WHERE TELEFON = @TELEFON", conn);
            kontrol.Parameters.AddWithValue("@TELEFON", SqlDbType.NVarChar).Value = TextBox3.Text;

            int count = (int)kontrol.ExecuteScalar();

            if (count > 0)
            {
                // Telefon numarası zaten kayıtlıysa bir alert göster
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Bu telefon numarası zaten kayıtlı!');", true);
            }
            else
            {
                string filePath = Server.MapPath("~/Images/Default.png");



                // Telefon numarası kayıtlı değilse kullanıcıyı kaydet
                SqlCommand kayit = new SqlCommand("INSERT INTO USERS (AD, SOYAD, TELEFON, SIFRE, ISVEREN, FOTO, DORSEID) VALUES (@AD, @SOYAD, @TELEFON, @SIFRE, @ISVEREN, @FOTO, @DORSEID)", conn);

                kayit.Parameters.AddWithValue("@AD", SqlDbType.NVarChar).Value = TextBox1.Text;
                kayit.Parameters.AddWithValue("@SOYAD", SqlDbType.NVarChar).Value = TextBox2.Text;
                kayit.Parameters.AddWithValue("@TELEFON", SqlDbType.NVarChar).Value = TextBox3.Text;
                kayit.Parameters.AddWithValue("@SIFRE", SqlDbType.NVarChar).Value = TextBox4.Text;
                kayit.Parameters.AddWithValue("@ISVEREN", ISVEREN);
                kayit.Parameters.AddWithValue("@DORSEID", 1);

                kayit.Parameters.AddWithValue("@FOTO", SqlDbType.Image).Value = GetImageBytes(filePath);

                kayit.ExecuteNonQuery();

                // Kayıt başarılı olduğunda bir alert göster ve ardından sayfayı yönlendir
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Kaydınız oluşturuldu'); window.location='Login.aspx';", true);
            }

            conn.Close();

        }
    }
}