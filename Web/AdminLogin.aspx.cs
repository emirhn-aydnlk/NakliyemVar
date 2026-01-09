using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NakliyemVar.Admin
{
    public partial class AdminLogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text == "admin" && TextBox2.Text == "admin123")
            {
                // Giriş başarılı, admin paneline yönlendir
                Response.Redirect("~/Web/AdminPanel.aspx");
            }
            else
            {
                // Giriş başarısız, hata mesajı göster
                string script = "alert('Hata oluştu: Kullanıcı adı veya şifre yanlış" + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
        }
    }
}