using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Emit;

namespace WatchShop.admin
{
    public partial class dashboard : System.Web.UI.Page
    {

        /* protected global::System.Web.UI.WebControls.Label lblName;
         protected global::System.Web.UI.WebControls.Label lblTotalPendings;
         protected global::System.Web.UI.WebControls.Label lblTotalCompletes;
         protected global::System.Web.UI.WebControls.Label lblNumberOfOrders;
         protected global::System.Web.UI.WebControls.Label lblNumberOfProducts;
         protected global::System.Web.UI.WebControls.Label lblNumberOfUsers;
         protected global::System.Web.UI.WebControls.Label lblNumberOfAdmins;
         protected global::System.Web.UI.WebControls.Label lblNumberOfMessages;*/
        public static class Helper
        {
            // Assuming you have a method to get the connection string
            public static string GetConnectionString()
            {
                return "Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True";
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin_id"] == null)
            {
                Response.Redirect("../admin/admin_login.aspx");
            }
            else
            {
                string admin_id = Session["admin_id"].ToString();
                lblName.Text = GetProfileName(admin_id); // Set the name of the admin
                GetData(admin_id);
            }
        }

        private string GetProfileName(string admin_id)
        {
            string name = "";

            string query = "SELECT * FROM admins WHERE id = @id";

            using (SqlConnection connection = new SqlConnection(Helper.GetConnectionString()))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", admin_id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            name = reader.GetString(1);
                        }
                    }
                }
            }

            return name;
        }

        private void GetData(string admin_id)
        {
            int total_pendings = 0;
            int total_completes = 0;
            int number_of_orders = 0;
            int number_of_products = 0;
            int number_of_users = 0;
            int number_of_admins = 0;
            int number_of_messages = 0;

            string query = @"SELECT SUM(total_price) FROM orders WHERE payment_status = 'pending';
                         SELECT SUM(total_price) FROM orders WHERE payment_status = 'completed';
                         SELECT COUNT(*) FROM orders;
                         SELECT COUNT(*) FROM products;
                         SELECT COUNT(*) FROM users WHERE user_type = 'normal';
                         SELECT COUNT(*) FROM admins;
                         SELECT COUNT(*) FROM messages WHERE seen = 0;";

            using (SqlConnection connection = new SqlConnection(Helper.GetConnectionString()))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            total_pendings = reader.GetInt32(0);
                        }

                        if (reader.Read())
                        {
                            total_completes = reader.GetInt32(0);
                        }

                        if (reader.Read())
                        {
                            number_of_orders = reader.GetInt32(0);
                        }

                        if (reader.Read())
                        {
                            number_of_products = reader.GetInt32(0);
                        }

                        if (reader.Read())
                        {
                            number_of_users = reader.GetInt32(0);
                        }

                        if (reader.Read())
                        {
                            number_of_admins = reader.GetInt32(0);
                        }

                        if (reader.Read())
                        {
                            number_of_messages = reader.GetInt32(0);
                        }
                    }
                }
            }

            lblTotalPendings.Text = "$" + total_pendings.ToString();
            lblTotalCompletes.Text = "$" + total_completes.ToString();
            lblNumberOfOrders.Text = number_of_orders.ToString();
            lblNumberOfProducts.Text = number_of_products.ToString();
            lblNumberOfUsers.Text = number_of_users.ToString();
            lblNumberOfAdmins.Text = number_of_admins.ToString();
            lblNumberOfMessages.Text = number_of_messages.ToString();
        }
    }
}