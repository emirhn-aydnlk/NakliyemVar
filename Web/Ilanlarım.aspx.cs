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
    public partial class Ilanlarım : System.Web.UI.Page
    {
        SqlConnection connection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            
                BindGridView();
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                SqlCommand cmd = new SqlCommand("DELETE FROM ILANLAR WHERE Id = @ilanID", connection);

                int ilanID = Convert.ToInt32(TextBox1.Text);             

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
                Response.Redirect("~/Web/Ilanlarım.aspx");
            }
        }

        private void BindGridView()
        {
            try
            {
                connection.Open();
                string query = "SELECT Id, YUK, AGIRLIK, NEREDEN, NEREYE, FIYAT, DORSE, ILETISIM FROM ILANLAR WHERE ISVERENID = @ID";
                SqlCommand command = new SqlCommand(query, connection);
                string userID = Session["UserID"].ToString();
                command.Parameters.AddWithValue("@ID", userID);
                using (SqlDataAdapter sda = new SqlDataAdapter(command))
                {
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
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