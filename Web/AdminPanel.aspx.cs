using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NakliyemVar.Web
{
    public partial class AdminPanel : System.Web.UI.Page
    {
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM USERS WHERE Id = @userID", connection);

                int userID = Convert.ToInt32(UserID.Text);

                cmd.Parameters.Add("@userID", SqlDbType.Int).Value = userID;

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
                Response.Redirect("~/Web/AdminPanel.aspx");
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM ILANLAR WHERE Id = @ilanID", connection);

                int ilanID = Convert.ToInt32(IlanID.Text);

                cmd.Parameters.Add("@ilanID", SqlDbType.Int).Value = ilanID;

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
                Response.Redirect("~/Web/AdminPanel.aspx");
            }
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM DORSELER WHERE Id = @dorseID", connection);

                int dorseID = Convert.ToInt32(DorseID.Text);

                cmd.Parameters.Add("@dorseID", SqlDbType.Int).Value = dorseID;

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
                Response.Redirect("~/Web/AdminPanel.aspx");
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();
                SqlCommand dorseEkle = new SqlCommand("INSERT INTO DORSELER  (DORSE) VALUES  (@DORSE)", connection);

                string Dorse = DorseAdı.Text;               

                dorseEkle.Parameters.AddWithValue("@DORSE", SqlDbType.NVarChar).Value = Dorse;
               
                dorseEkle.ExecuteNonQuery();
                connection.Close();

            }
            catch (Exception ex)
            {
                string script = "alert('Hata oluştu: " + ex.Message.Replace("'", "\\'") + "');";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ErrorAlert", script, true);
            }
            finally
            {
                connection.Close();
                Response.Redirect("~/Web/AdminPanel.aspx");
            }
        }
    }
}