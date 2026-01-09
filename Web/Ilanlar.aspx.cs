using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;

namespace NakliyemVar
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
        int sessionDorseID;
        protected void Page_Load(object sender, EventArgs e)
        {
            ButtonVisibility();
            if (!IsPostBack) 
            {
                TumIlanlariGetir();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/IlanVer.aspx");
        }

        public void ButtonVisibility()
        {
            //session oluşturan kişinin işveren değeri 1 ise (true) ilan ekle ve ilanlarım butonu gözükür, deilse gözükmez
            int isveren = 0;
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("SELECT ISVEREN FROM USERS WHERE Id = @UserID", connection);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);  // Session'dan ID çekiliyor

                object result = cmd.ExecuteScalar();  // Tek bir değer çekiyoruz

                if (result != null)
                {
                    isveren = Convert.ToInt32(result);
                }

                if (!IsPostBack)
                {
                    if (isveren == 1)
                    {
                        Button1.Visible = true;
                        Button2.Visible = true;
                        CheckBox1.Visible = false;
                        CheckBox2.Visible = false;
                    }
                    else
                    {
                        Button1.Visible = false;
                        Button2.Visible = false;
                        CheckBox1.Visible = true;
                        CheckBox2.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
            finally
            {
                connection.Close();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Web/Ilanlarım.aspx");
        }

        protected void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            //Dorseme uygun ilanları listele kısmı
            if (CheckBox1.Checked)
            {
                // Checkbox işaretlendi – kullanıcıya uygun ilanları getir
                DorsemeUygunIlanlar();
            }
            else
            {
                // Checkbox işareti kaldırıldı – tüm ilanları getir
                TumIlanlariGetir();
            }
        }     
        public void DorsemeUygunIlanlar()
        {
            //Dorseme uygun ilanları listele butonu tıklandığında çalışacak kodlar
            int UserID = Convert.ToInt32(Session["UserID"]);
            try
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT DORSEID FROM USERS WHERE Id = @UserID", connection);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                object sessionDorseID = cmd.ExecuteScalar();  // Tek bir değer çekiyoruz
                
                // 2. GridView'e uygun verileri çek
                SqlCommand ilanCmd = new SqlCommand("SELECT Id, YUK,AGIRLIK,NEREDEN,NEREYE,FIYAT,DORSE,ILETISIM FROM ILANLAR WHERE DORSEID=@DorseID", connection);
                ilanCmd.Parameters.AddWithValue("@DorseID", sessionDorseID);

                SqlDataAdapter da = new SqlDataAdapter(ilanCmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
            catch (Exception ex)
            {
                string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
            finally
            {
                connection.Close();
            }
        }

        protected void CheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            //yakınımdaki ilanları listele kısmı

            string sehir = hiddenCity.Value;

            if (!string.IsNullOrEmpty(sehir))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT Id, YUK, AGIRLIK, NEREDEN, NEREYE, FIYAT, DORSE, ILETISIM FROM ILANLAR WHERE NEREDEN = @Sehir", connection);
                    cmd.Parameters.AddWithValue("@Sehir", sehir);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                }
                catch (Exception ex)
                {
                    string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
                }
                finally
                {
                    connection.Close();
                }
            }
            else
            {
                TumIlanlariGetir();
                string script = "alert('Konum alınamadı. Lütfen konum erişimine izin verin.');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "KonumHatasi", script, true);
            }
        }

        private void TumIlanlariGetir()
        {
            SqlCommand cmd = new SqlCommand("SELECT Id, YUK,AGIRLIK,NEREDEN,NEREYE,FIYAT,DORSE,ILETISIM FROM ILANLAR", connection);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }      
    }
}