using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System;
using System.Web;

namespace WatchShop.admin
{
    public partial class logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Remove all session variables
            Session.RemoveAll();

            // Abandon the session
            Session.Abandon();

            // Redirect to the login page
            Response.Redirect("../admin/admin_login.aspx");
        }
    }
}