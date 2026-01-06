<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuotationForm.aspx.cs" Inherits="WebApplication1.QuotationForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="styles/ProductStyles.css" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
       <h2>Select Quotation</h2>
        <asp:DropDownList ID="ddlQuotation" runat="server" AutoPostBack="true" CssClass="dropdown-custom"
            OnSelectedIndexChanged="ddlQuotation_SelectedIndexChanged">
        </asp:DropDownList>

        <br />

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="product-grid">
            <Columns>
                <asp:BoundField DataField="ProductID" HeaderText="Product ID" />
                <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
                <asp:BoundField DataField="OrderQty" HeaderText="Ordered Qty" />

                <asp:TemplateField HeaderText="Available Qty">
                    <ItemTemplate>
                        <asp:TextBox ID="txtAvailableQty" runat="server" Width="80px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Unit Price">
                    <ItemTemplate>
                        <asp:TextBox ID="txtUnitPrice" runat="server" Width="80px"></asp:TextBox>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <asp:Button ID="btnUpdateQuotation" style="margin-top:10px;" runat="server" 
            Text="Update Quotation" CssClass="addToCartBtn" OnClick="btnUpdateQuotation_Click" />
    </div>
    </form>
</body>
</html>
