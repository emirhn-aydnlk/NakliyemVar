using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Web.Security;

namespace NakliyemVar.NewFolder1
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserPhone"] == null)
            {
                // Session sonlandırılmış, kullanıcı login formunu doldurmalı
                // Burada herhangi bir mesaj göstermek yerine, login formunun çalışmasına izin veriyoruz
            }
            else
            {
                // Session hala aktif, kullanıcıyı başka bir sayfaya yönlendiriyoruz
                Response.Redirect("Signup.aspx");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string TELEFON = TextBox1.Text;
            string SIFRE = TextBox2.Text;

            string conn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            using (SqlConnection connection = new SqlConnection(conn))
            {
                // Sorguyu artık ID sütununu getirecek şekilde güncelledik.
                string query = "SELECT ID FROM USERS WHERE TELEFON=@TELEFON AND SIFRE=@SIFRE";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TELEFON", TELEFON);
                command.Parameters.AddWithValue("@SIFRE", SIFRE);

                connection.Open();
                object result = command.ExecuteScalar();
                connection.Close();

                if (result != null)
                {
                    // SELECT sorgusu başarılı oldu, yani:
                    int userID = Convert.ToInt32(result);

                    // Oturumdaki kullanıcı kimliği artık telefon yerine ID üzerinden belirleniyor.
                    FormsAuthentication.SetAuthCookie(userID.ToString(), false);
                    Session["UserID"] = userID;
                    Response.Redirect("~/Web/Ilanlar.aspx");
                }
                else
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Kayıt Bulunamadı!'); window.location='Login.aspx';", true);
                }
            }

        }
    }
}