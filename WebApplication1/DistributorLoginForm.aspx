<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DistributorLoginForm.aspx.cs" Inherits="WebApplication1.DistributorLoginForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="styles/distributorform.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <label>Enter distributor Id</label><br/>
            <asp:TextBox ID="txtDistributorId" runat="server" />
            <br />
            <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
    </div>
    </form>
</body>
</html>
