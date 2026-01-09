using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace NakliyemVar
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserDetails();
            }

            if (IsPostBack)
            {
                string eventTarget = Request["__EVENTTARGET"];
                if (eventTarget == "Logout")
                {
                    Logout();
                }
            }
        }

        private void LoadUserDetails()
        {
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
            string query = "SELECT AD, FOTO FROM USERS WHERE ID = @ID"; 

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);

                // Kullanıcı ID'sini oturumdan alın ve sorguya ekleyin
                string userID = Session["UserID"].ToString();
                command.Parameters.AddWithValue("@ID", userID);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string userName = reader["AD"].ToString();                        
                        userNameLabel.Text = "Hoşgeldin " + userName;                       

                        //Veritabanından gelen fotoğrafı dönüştürme
                        byte[] photoBytes = (byte[])reader["FOTO"];
                        if (photoBytes != null && photoBytes.Length > 0)
                        {
                            string base64Photo = Convert.ToBase64String(photoBytes);
                            
                            userPhoto.ImageUrl = $"data:image/jpeg;base64,{base64Photo}";
                        }
                        else
                        {
                            // Eğer fotoğraf yoksa varsayılan bir görsel yükle
                            userPhoto.ImageUrl = "~/Images/Default.png";
                        }
                        
                    }
                    reader.Close();
                }
                catch (Exception ex)
                {
                    // Hata işleme
                    Console.WriteLine(ex.Message);
                }
            }
        }

        [System.Web.Services.WebMethod]
        public static void Logout()
        { 
            HttpContext.Current.Session.Abandon();
        }
    }
}
