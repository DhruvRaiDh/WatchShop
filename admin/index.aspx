<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="WatchShop.admin.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <meta charset="UTF-8"/>
   <meta http-equiv="X-UA-Compatible" content="IE=edge" />
   <meta name="viewport" content="width=device-width, initial-scale=1.0" />
   <title>login</title>

   <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.1.1/css/all.min.css" />

   <link rel="stylesheet" href="../css/admin_style.css" />

</head>
<body>
<section class="form-container">
    <form id="form1" runat="server">
        <h3>login now</h3>
      <input type="text" name="name"  runat="server" required placeholder="enter your username" maxlength="20"  class="box" oninput="this.value = this.value.replace(/\s/g, '')" id="name"/>
      <input type="password" name="password" runat="server" required placeholder="enter your password" maxlength="20"  class="box" oninput="this.value = this.value.replace(/\s/g, '')" id="password">
      <input type="submit" value="login now" class="btn" name="submit"/>
    </form>
     </section>
</body>
</html>
