<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="admin_header.aspx.cs" Inherits="WatchShop.components.admin_header" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Header</title>
    <link rel="stylesheet" type="text/css" href="../css/style.css" />
    <link rel="stylesheet" type="text/css" href="../css/admin_style.css" />

</head>
<body>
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
                    <p runat="server" id="profileName"></p>
                    <asp:Button runat="server" ID="updateProfileBtn" Text="update profile" OnClick="updateProfileBtn_Click" />
                    <asp:LoginView runat="server">
                        <LoggedInTemplate>
                            <asp:LoginName runat="server" />
                            <asp:LoginStatus runat="server" LogoutAction="Redirect" LogoutPageUrl="~/admin/admin_logout.aspx" />
                        </LoggedInTemplate>
                        <AnonymousTemplate>
                            <div class="flex-btn">
                                <asp:HyperLink runat="server" ID="registerLink" NavigateUrl="../admin/register_admin.aspx" Text="register" />
                                <asp:HyperLink runat="server" ID="loginLink" NavigateUrl="../admin/admin_login.aspx" Text="login" />
                            </div>
                        </AnonymousTemplate>
                    </asp:LoginView>
                </div>
            </section>
        </header>
    </form>
</body>
</html>
