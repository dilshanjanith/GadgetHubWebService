<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductForm.aspx.cs" Inherits="WebApplication1.ProductForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="styles/ProductStyles.css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" 
            CssClass="product-grid" OnRowCommand="GridView1_RowCommand">
        <Columns>
            <asp:BoundField DataField="ProductId" HeaderText="Product ID" />
            <asp:BoundField DataField="ProductName" HeaderText="Product Name" />

            <asp:TemplateField HeaderText="Quantity">
                <ItemTemplate>
                    <asp:TextBox ID="txtQty" runat="server" Text="1" Width="40"></asp:TextBox>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
            <ItemTemplate>
                <asp:Button ID="btnAddToCart" runat="server" 
                    Text="Add to Cart"
                    CommandName="AddToCart"
                    CommandArgument='<%# Eval("ProductId") %>'
                    CssClass="addToCartBtn" />
            </ItemTemplate>
        </asp:TemplateField>
        </Columns>
        </asp:GridView>
        <asp:Button ID="btnCheckout" style="margin-top:10px;" runat="server" 
            Text="Checkout" CssClass="addToCartBtn" OnClick="btnCheckout_Click" />
        <asp:Label ID="labelCartCount" runat="server"></asp:Label>
    </div>
    </form>
</body>
</html>
