using NakliyemVar.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace NakliyemVar.Web
{
    public partial class Ayarlar : System.Web.UI.Page
    {
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
        string filePath;

        protected void Page_Load(object sender, EventArgs e)
        {

            LoadUserDetails();
            if (!IsPostBack)
            {
                DorseGetir();
            }
        }

        private void LoadUserDetails()
        {

            connection.Open();

            string query = "SELECT AD, SOYAD, SIFRE, KONUM, DORSEID, FOTO FROM USERS WHERE Id = @ID";

            SqlCommand command = new SqlCommand(query, connection);

            string userID = Session["UserID"].ToString();
            command.Parameters.AddWithValue("@ID", userID);

            SqlDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                string userName = reader["AD"].ToString() + " " + reader["SOYAD"].ToString();
                userNameLabel.Text = "        " + userName;

                byte[] photoBytes = (byte[])reader["FOTO"];

                if (photoBytes != null && photoBytes.Length > 0)
                {
                    string base64Photo = Convert.ToBase64String(photoBytes);

                    userPhoto.ImageUrl = $"data:image/jpeg;base64,{base64Photo}";
                }
                else
                {
                    // Eğer fotoğraf yoksa varsayılan bir görsel yükle
                    //userPhoto.ImageUrl = "~/Images/Default.png";
                }
                reader.Close();
            }
            connection.Close();
        }

        protected void trailerButton_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("UPDATE USERS SET DORSEID=@dorseId WHERE Id=@ID", connection);

                int userID = Convert.ToInt32(Session["UserID"]);
                int secilenDorseId = Convert.ToInt32(DropDownList1.SelectedValue);

                cmd.Parameters.AddWithValue("@ID", SqlDbType.Int).Value = userID;
                cmd.Parameters.AddWithValue("@dorseId", SqlDbType.Int).Value = secilenDorseId;

                cmd.ExecuteNonQuery();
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

        protected void surnameButton_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("UPDATE USERS SET SOYAD=@soyad WHERE Id=@ID", connection);

                int userID = Convert.ToInt32(Session["UserID"]);

                cmd.Parameters.AddWithValue("@ID", SqlDbType.Int).Value = userID;
                cmd.Parameters.AddWithValue("@soyad", SqlDbType.NVarChar).Value = surnameTextBox.Text;

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
            finally
            {
                connection.Close();
                Response.Redirect("~/Web/Ayarlar.aspx");
            }

        }

        protected void nameButton_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("UPDATE USERS SET AD=@ad WHERE Id=@ID", connection);

                int userID = Convert.ToInt32(Session["UserID"]);

                cmd.Parameters.AddWithValue("@ID", SqlDbType.Int).Value = userID;
                cmd.Parameters.AddWithValue("@ad", SqlDbType.NVarChar).Value = nameTextBox.Text;

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
            finally
            {
                connection.Close();
                Response.Redirect("~/Web/Ayarlar.aspx");
            }
        }

        protected void passwordButton_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("UPDATE USERS SET SIFRE=@sifre WHERE Id=@ID", connection);

                int userID = Convert.ToInt32(Session["UserID"]);

                cmd.Parameters.AddWithValue("@ID", SqlDbType.Int).Value = userID;
                cmd.Parameters.AddWithValue("@sifre", SqlDbType.NVarChar).Value = passwordTextBox.Text;

                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
            finally
            {
                connection.Close();
                Response.Redirect("~/Web/Ayarlar.aspx");
            }
        }

        protected void DorseGetir()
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

        private byte[] GetImageBytes(string filePath)
        {
            return System.IO.File.ReadAllBytes(filePath);
        }

        protected void FotoSec_Click(object sender, EventArgs e)
        {
           
        }
    }
}