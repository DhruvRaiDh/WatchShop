<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Index.aspx.cs" Inherits="WatchShop.admin.Index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8">
   <meta http-equiv="X-UA-Compatible" content="IE=edge">
   <meta name="viewport" content="width=device-width, initial-scale=1.0">
   <title>login</title>

   <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.1.1/css/all.min.css">

   <link rel="stylesheet" href="../css/admin_style.css">

</head>
<body>
    <section class="form-container">
    <form id="form1" runat="server">
       
            <h3>login now</h3>
            <asp:TextBox ID="txtName" runat="server" CssClass="box" MaxLength="20" oninput="this.value = this.value.replace(/\s/g, '')" placeholder="enter your username" required></asp:TextBox>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="box" MaxLength="20" oninput="this.value = this.value.replace(/\s/g, '')" placeholder="enter your password" required TextMode="Password"></asp:TextBox>
            <asp:Button ID="btnLogin" runat="server" Text="login now" CssClass="btn" OnClick="btnLogin_Click" />
      
    </form>
  </section>
    <%-- Display messages --%>
    <asp:PlaceHolder ID="phMessages" runat="server"></asp:PlaceHolder>
</body>
</html>
