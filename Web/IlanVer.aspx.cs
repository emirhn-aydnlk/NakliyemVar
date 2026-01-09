using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using NakliyemVar.Models;
using System.Reflection.Emit;

namespace NakliyemVar.Web
{
    public partial class JobPosting : System.Web.UI.Page
    {
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
        string telefonNumarasi = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            //DropDownList'e dorselseri veritabanından alıp listeler ama sadece ilk yüklenmede
            if (!IsPostBack)
            {
                DorseGetir();
                TelefonNo();
            }            

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand ilan = new SqlCommand("INSERT INTO ILANLAR (YUK, AGIRLIK, NEREDEN, NEREYE, FIYAT, DORSE, ILETISIM, ISVERENID) VALUES (@YUK, @AGIRLIK, @NEREDEN, @NEREYE, @FIYAT, @DORSE, @ILETISIM, @ISVERENID)", connection);

            string selectedText = DropDownList1.SelectedItem.Text;
            int userID = Convert.ToInt32(Session["UserID"]);

            ilan.Parameters.AddWithValue("@YUK", SqlDbType.NVarChar).Value = TextBox1.Text;
            ilan.Parameters.AddWithValue("@AGIRLIK", SqlDbType.Int).Value = Convert.ToInt32(TextBox2.Text);
            ilan.Parameters.AddWithValue("@NEREDEN", SqlDbType.NVarChar).Value = TextBox3.Text;
            ilan.Parameters.AddWithValue("@NEREYE", SqlDbType.NVarChar).Value = TextBox4.Text;
            ilan.Parameters.AddWithValue("@FIYAT", SqlDbType.Money).Value = Convert.ToInt32(TextBox5.Text);
            ilan.Parameters.AddWithValue("@ILETISIM", SqlDbType.NVarChar).Value = TextBox6.Text;
            ilan.Parameters.AddWithValue("@DORSE", SqlDbType.NVarChar).Value = selectedText;
            ilan.Parameters.AddWithValue("@ISVERENID", SqlDbType.Int).Value = userID;

            ilan.ExecuteNonQuery();
            connection.Close();

            Response.Redirect("~/Web/Ilanlar.aspx");
        }      
        
        public void DorseGetir()
        {
            List<Dorseler> dorseList = null;
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM DORSELER", connection);
                SqlDataReader reader = cmd.ExecuteReader();
                dorseList = new List<Dorseler>();
                dorseList.Add(new Dorseler
                {
                    id = -1,
                    dorseAdi = "Dorse seçiniz"
                });
                while (reader.Read())
                {

                    dorseList.Add(new Dorseler
                    {
                        id = Convert.ToInt32(reader["Id"]),
                        dorseAdi = reader["DORSE"].ToString()
                    });
                }

                DropDownList1.DataSource = dorseList;
                DropDownList1.DataTextField = "dorseAdi";
                DropDownList1.DataValueField = "id";
                DropDownList1.DataBind();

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

        public void TelefonNo()
        {   
            try
            {
                connection.Open();

                int userID = Convert.ToInt32(Session["UserID"]); // Kullanıcının oturum ID'sini al

                SqlCommand cmd = new SqlCommand("SELECT TELEFON FROM USERS WHERE Id = @UserID", connection);
                cmd.Parameters.AddWithValue("@UserID", userID);

                object result = cmd.ExecuteScalar(); // Sadece bir değer döndüğü için ExecuteScalar kullanılır
                if (result != null)
                {
                    telefonNumarasi = result.ToString(); // Telefon numarasını string olarak ata
                    TextBox6.Text = telefonNumarasi; // TextBox'a ata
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
    }
}