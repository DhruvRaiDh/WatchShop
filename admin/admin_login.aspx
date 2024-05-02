<%@ Page Language="C#" AutoEventWireup="true" CodeFile="admin_login.aspx.cs" Inherits="WatchShop.admin.admin_login" %>


<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
   <meta http-equiv="X-UA-Compatible" content="IE=edge">
   <meta name="viewport" content="width=device-width, initial-scale=1.0">
   <title>login</title>

   <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.1.1/css/all.min.css">

   <link rel="stylesheet" href="../css/admin_style.css">

</head>
<body>


    
        <asp:Literal ID="MessageLiteral" runat="server"></asp:Literal>
        <section class="form-container">
            <asp:Panel ID="LoginPanel" runat="server" Visible="true">
                <form id="form1" runat="server">
                <h3>Login now</h3>
                <asp:TextBox ID="NameTextBox" runat="server" CssClass="box" placeholder="Enter your username" MaxLength="20" ></asp:TextBox>
                <asp:TextBox ID="PassTextBox" runat="server" CssClass="box" TextMode="Password" placeholder="Enter your password" MaxLength="20"></asp:TextBox>
                <asp:Button ID="SubmitButton" runat="server" Text="Login now" CssClass="btn" />
                </form>
            </asp:Panel>
        </section>
</body>
</html>