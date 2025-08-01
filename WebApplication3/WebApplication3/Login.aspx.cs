using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication3
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void UserLogin(string userName, string password, string storeCode)
        {
            // Add your login logic here
            // Example: Validate user credentials and store code
            if (IsValidUser(userName, password, storeCode))
            {
                // Redirect to the dashboard or another page
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                // Show an error message
                Response.Write("Invalid login credentials or store code.");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text;
            string password = txtPassword.Text;
            string storeCode = txtStoreCode.Text;
            UserLogin(userName, password, storeCode);
        }

        private bool IsValidUser(string userName, string password, string storeCode)
        {
            bool isValid = false;
            string connectionString = "your_connection_string_here";
            string query = "SELECT COUNT(1) FROM Users WHERE UserName=@UserName AND Password=@Password AND StoreCode=@StoreCode";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserName", userName);
                    command.Parameters.AddWithValue("@Password", password);
                    command.Parameters.AddWithValue("@StoreCode", storeCode);

                    connection.Open();
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    isValid = count == 1;
                }
            }

            return isValid;
        }
    }
}