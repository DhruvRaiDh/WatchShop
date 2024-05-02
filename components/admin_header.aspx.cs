using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WatchShop.components
{
    public partial class admin_header : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string connectionString = WebConfigurationManager.ConnectionStrings["Data Source=DHRUV_RAIYANI\\SQLEXPRESS;Initial Catalog=WatchShop;Integrated Security=True"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT name FROM admins WHERE id = @adminId";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@adminId", GetAdminId());
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            profileName.InnerText = reader["name"].ToString();
                        }
                    }
                }
            }
        }

        private object GetAdminId()
        {
            if (User.Identity.IsAuthenticated)
            {
                string[] roles = Roles.GetRolesForUser();
                if (roles.Length > 0 && roles[0] == "Admin")
                {
                    return Convert.ToInt32(Membership.GetUser().ProviderUserKey);
                }
            }
            return -1;
        }

        protected void updateProfileBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/admin/update_profile.aspx");
        }
    }
}