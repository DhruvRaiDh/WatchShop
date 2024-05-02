using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WatchShop.admin
{
    public partial class Index : System.Web.UI.Page
    {
        private static readonly string connectionString = "Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                // Display messages
                if (Session["messages"] != null)
                {
                    StringBuilder messages = (StringBuilder)Session["messages"];

                    Session["messages"] = null;
                }
            }

        }
        protected void Page_Init(object sender, EventArgs e)
        {
            txtName = (TextBox)FindControl("txtName");
            txtPassword = (TextBox)FindControl("txtPassword"); // Corrected control name
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            // Clear messages
            Session["messages"] = null;

            string name = txtName.Text;
            string pass = txtPassword.Text;

            // Hash the password using a secure hashing algorithm (e.g., bcrypt)
            // For simplicity, I'm using SHA1 here, but you should use a more secure algorithm
            string hashedPass = GetSha1Hash(pass);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand selectAdmin = new SqlCommand("SELECT * FROM admins WHERE name = @name AND password = @password", conn);
                selectAdmin.Parameters.AddWithValue("@name", name);
                selectAdmin.Parameters.AddWithValue("@password", hashedPass);

                SqlDataReader reader = selectAdmin.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    int adminId = (int)reader["id"];

                    // Store the admin ID in the session
                    Session["admin_id"] = adminId;

                    // Redirect to the dashboard
                    Response.Redirect("dashboard.aspx");
                }
                else
                {
                    // Add an error message
                    StringBuilder messages = (Session["messages"] == null) ? new StringBuilder() : (StringBuilder)Session["messages"];
                    messages.AppendLine("Incorrect username or password!");
                    Session["messages"] = messages;
                }
            }
        }

        private string GetSha1Hash(string input)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] inputBytes = Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = sha1.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }

        private Control CreateMessageDiv(string message)
        {
            LiteralControl messageLiteral = new LiteralControl();
            messageLiteral.Text = $"<div class=\"message\"><span>{message}</span><i class=\"fas fa-times\" onclick=\"this.parentElement.remove();\"></i></div>";
            return messageLiteral;
        }
    }
}