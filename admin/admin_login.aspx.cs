using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WatchShop.admin
{
    public partial class admin_login : System.Web.UI.Page
    {

        private static readonly string connectionString = "Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin_id"] != null)
            {
                Response.Redirect("dashboard.aspx");
            }
        }
        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            string pass = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(PassTextBox.Text.Trim()));
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM admins WHERE name = @name AND password = @pass";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@pass", pass);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    Session["admin_id"] = reader["id"];
                    Response.Redirect("dashboard.aspx");
                }
                else
                {
                   /* messageLabel.Text = "Incorrect username or password!";*/
                }

                reader.Close();
            }

        }
    }
}