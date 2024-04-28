using System;
using System.Data.SqlClient;

namespace WatchShop.admin
{
    public partial class dashboard : System.Web.UI.Page
    {
        private static readonly string connectionString = "Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Get admin name
                    string query = "SELECT name FROM admins WHERE id = @adminId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@adminId", GetAdminId());
                    string adminName = (string)command.ExecuteScalar();

                    // Set admin name label
                   // adminNameLabel.Text = adminName;

                    // Get admin full name
                    query = "SELECT name FROM admins WHERE id = @adminId";
                    command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@adminId", GetAdminId());
                    string adminFullName = (string)command.ExecuteScalar();

                    // Set admin full name label
                   // adminFullNameLabel.Text = adminFullName;

                    // Get total pendings
                    query = "SELECT SUM(total_price) FROM orders WHERE payment_status = @paymentStatus";
                    command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@paymentStatus", "pending");
                    object result = command.ExecuteScalar();
                    totalPendings.Text = result == DBNull.Value ? "0" : result.ToString();

                    // Get total completes
                    query = "SELECT SUM(total_price) FROM orders WHERE payment_status = @paymentStatus";
                    command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@paymentStatus", "completed");
                    result = command.ExecuteScalar();
                    totalCompletes.Text = result == DBNull.Value ? "0" : result.ToString();

                    // Get number of orders
                    query = "SELECT COUNT(*) FROM orders";
                    command = new SqlCommand(query, connection);
                    result = command.ExecuteScalar();
                    numberOfOrders.Text = result == DBNull.Value ? "0" : result.ToString();

                    // Get number of products
                    query = "SELECT COUNT(*) FROM products";
                    command = new SqlCommand(query, connection);
                    result = command.ExecuteScalar();
                    numberOfProducts.Text = result == DBNull.Value ? "0" : result.ToString();

                    // Get number of users
                    query = "SELECT COUNT(*) FROM users WHERE role = 'user'";
                    command = new SqlCommand(query, connection);
                    result = command.ExecuteScalar();
                    numberOfUsers.Text = result == DBNull.Value ? "0" : result.ToString();

                    // Get number of admins
                    query = "SELECT COUNT(*) FROM admins";
                    command = new SqlCommand(query, connection);
                    result = command.ExecuteScalar();
                    numberOfAdmins.Text = result == DBNull.Value ? "0" : result.ToString();

                    // Get number of messages
                    query = "SELECT COUNT(*) FROM messages";
                    command = new SqlCommand(query, connection);
                    result = command.ExecuteScalar();
                    numberOfMessages.Text = result == DBNull.Value ? "0" : result.ToString();
                }
            }
        }

        private int GetAdminId()
        {
            if (Session["admin_id"] == null)
            {
                Response.Redirect("admin_login.aspx");
            }

            return Convert.ToInt32(Session["admin_id"]);
        }
    }
}