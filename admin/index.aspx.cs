using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace WatchShop.admin
{
    public partial class index : System.Web.UI.Page
    {
        private readonly string connectionString = "Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                string name = Request.Form["name"];
                string password = Request.Form["password"];

                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        // Query to validate user credentials
                        string query = "SELECT * FROM admins WHERE name = @name AND password = @password";
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@name", name);
                        command.Parameters.AddWithValue("@password", password);

                        // Execute query
                        DataTable result = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(result);
                        }

                        if (result.Rows.Count > 0)
                        {
                            // Authentication successful
                            Session["admin_id"] = result.Rows[0]["id"];
                            Response.Redirect("dashboard.aspx"); // Redirect to dashboard
                        }
                        else
                        {
                            // Authentication failed
                            ErrorMessage = "Incorrect username or password!";
                            // Add some debugging information
                            Console.WriteLine("Authentication failed. Redirect not executed.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Log or display SQL exception details
                    ErrorMessage = "SQL Error: " + ex.Message;
                    Console.WriteLine("SQL Error: " + ex.Message);
                    // Optionally, you can throw the exception again to propagate it further
                    throw;
                }
                catch (Exception ex)
                {
                    // Handle other exceptions
                    ErrorMessage = "An error occurred while processing your request.";
                    Console.WriteLine("Error: " + ex.Message);
                    // Optionally, you can throw the exception again to propagate it further
                    throw;
                }
            }
        }


        public string ErrorMessage { get; set; }
    }
}
