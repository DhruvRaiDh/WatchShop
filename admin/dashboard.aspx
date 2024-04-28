<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="WatchShop.admin.dashboard" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>dashboard</title>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.1.1/css/all.min.css">

    <link rel="stylesheet" href="../css/admin_style.css">

</head>
<body>

    <%@ Import Namespace="WatchShop.components" %>

    <script runat="server">
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin_id"] == null)
            {
                Response.Redirect("admin_login.aspx");
            }
        }
    </script>

    <form id="form1" runat="server">
        <header class="header">

            <section class="flex">

                <a href="../admin/dashboard.aspx" class="logo">Admin<span>Panel</span></a>

                <nav class="navbar">
                    <a href="../admin/dashboard.aspx">home</a>
                    <a href="../admin/products.aspx">products</a>
                    <a href="../admin/placed_orders.aspx">orders</a>
                    <a href="../admin/admin_accounts.aspx">admins</a>
                    <a href="../admin/users_accounts.aspx">users</a>
                    <a href="../admin/messages.aspx">messages</a>
                </nav>

                <div class="icons">
                    <div id="menu-btn" class="fas fa-bars"></div>
                    <div id="user-btn" class="fas fa-user"></div>
                </div>

                <div class="profile">
                    <p runat="server" id="adminName"></p>
                    <a href="update_profile.aspx" class="btn">update profile</a>
                    <a href="logout.aspx" class="delete-btn" onclick="return confirm('logout from the website?');">logout</a>
                </div>

            </section>

        </header>

        <section class="dashboard">

            <h1 class="heading">dashboard</h1>

            <div class="box-container">

                <div class="box">
                    <h3>welcome!</h3>
                    <p runat="server" id="adminFullName"></p>
                    <a href="update_profile.aspx" class="btn">update profile</a>
                </div>

                <div class="box">
                    <h3><span>$</span><asp:Literal runat="server" ID="totalPendings" /><span>/-</span></h3>
                    <p>total pendings</p>
                    <a href="placed_orders.aspx" class="btn">see orders</a>
                </div>

                <div class="box">
                    <h3><span>$</span><asp:Literal runat="server" ID="totalCompletes" /><span>/-</span></h3>
                    <p>completed orders</p>
                    <a href="placed_orders.aspx" class="btn">see orders</a>
                </div>

                <div class="box">
<h3><asp:Literal runat="server" ID="numberOfOrders" /></h3>
                    <p>orders placed</p>
                    <a href="placed_orders.aspx" class="btn">see orders</a>
                </div>

                <div class="box">
                    <h3><asp:Literal runat="server" ID="numberOfProducts" /></h3>
                    <p>products added</p>
                    <a href="products.aspx" class="btn">see products</a>
                </div>

                <div class="box">
                    <h3><asp:Literal runat="server" ID="numberOfUsers" /></h3>
                    <p>normal users</p>
                    <a href="users_accounts.aspx" class="btn">see users</a>
                </div>

                <div class="box">
                    <h3><asp:Literal runat="server" ID="numberOfAdmins" /></h3>
                    <p>admin users</p>
                    <a href="admin_accounts.aspx" class="btn">see admins</a>
                </div>

                <div class="box">
                    <h3><asp:Literal runat="server" ID="numberOfMessages" /></h3>
                    <p>new messages</p>
                    <a href="messagess.aspx" class="btn">see messages</a>
                </div>

            </div>

        </section>

    </form>

    <script src="../js/admin_script.js"></script>

</body>
</html>