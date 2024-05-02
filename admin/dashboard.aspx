<%@ Page Language="C#" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="WatchShop.admin.dashboard" %>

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
     <div id="menuContent" runat="server">
        #Include virtual="../components/admin_header.aspx"
</div>
<form id="form1" runat="server">
   <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

   <section class="dashboard">

      <h1 class="heading">dashboard</h1>

      <div class="box-container">

         <div class="box">
            <h3>welcome!</h3>
            <p><asp:Label ID="lblName" runat="server"></asp:Label></p>
            <asp:HyperLink ID="hlUpdateProfile" runat="server" NavigateUrl="~/update_profile.aspx" CssClass="btn">update profile</asp:HyperLink>
         </div>

         <div class="box">
            <h3><span>$</span><asp:Label ID="lblTotalPendings" runat="server"></asp:Label><span>/-</span></h3>
            <p>total pendings</p>
            <asp:HyperLink ID="hlPlacedOrders" runat="server" NavigateUrl="~/placed_orders.aspx" CssClass="btn">see orders</asp:HyperLink>
         </div>

         <div class="box">
            <h3><span>$</span><asp:Label ID="lblTotalCompletes" runat="server"></asp:Label><span>/-</span></h3>
            <p>completed orders</p>
            <asp:HyperLink ID="hlPlacedOrders2" runat="server" NavigateUrl="~/placed_orders.aspx" CssClass="btn">see orders</asp:HyperLink>
         </div>

         <div class="box">
            <h3><asp:Label ID="lblNumberOfOrders" runat="server"></asp:Label></h3>
            <p>orders placed</p>
            <asp:HyperLink ID="hlPlacedOrders3" runat="server" NavigateUrl="~/placed_orders.aspx" CssClass="btn">see orders</asp:HyperLink>
         </div>

         <div class="box">
            <h3><asp:Label ID="lblNumberOfProducts" runat="server"></asp:Label></h3>
            <p>products added</p>
            <asp:HyperLink ID="hlProducts" runat="server" NavigateUrl="~/products.aspx" CssClass="btn">see products</asp:HyperLink>
         </div>

         <div class="box">
            <h3><asp:Label ID="lblNumberOfUsers" runat="server"></asp:Label></h3>
            <p>normal users</p>
            <asp:HyperLink ID="hlUsersAccounts" runat="server" NavigateUrl="~/users_accounts.aspx" CssClass="btn">see users</asp:HyperLink>
         </div>

         <div class="box">
            <h3><asp:Label ID="lblNumberOfAdmins" runat="server"></asp:Label></h3>
            <p>admin users</p>
            <asp:HyperLink ID="hlAdminAccounts" runat="server" NavigateUrl="~/admin_accounts.aspx" CssClass="btn">see admins</asp:HyperLink>
         </div>

         <div class="box">
            <h3><asp:Label ID="lblNumberOfMessages" runat="server"></asp:Label></h3>
            <p>new messages</p>
            <asp:HyperLink ID="hlMessages" runat="server" NavigateUrl="~/messages.aspx" CssClass="btn">see messages</asp:HyperLink>
         </div>

      </div>

   </section>

   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
      <ContentTemplate>
        <asp:Label ID="Label1" runat="server"></asp:Label>

      </ContentTemplate>
   </asp:UpdatePanel>

</form>

<script src="../js/admin_script.js"></script>
    </body>
    </html>

