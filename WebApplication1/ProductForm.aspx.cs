using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication1.ProductService;

namespace WebApplication1
{
    public partial class ProductForm : System.Web.UI.Page
    {
        ProductServiceSoapClient client = new ProductServiceSoapClient();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }
        private void LoadProducts() {
            List<Product> productList = client.GetProducts();
            GridView1.DataSource = productList;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int productId = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer; ;

                // Find quantity textbox
                TextBox txtQty = (TextBox)row.FindControl("txtQty");
                int qty = int.Parse(txtQty.Text);

                // Create or retrieve cart session
                List<Product> cart = Session["Cart"] as List<Product>;
                if (cart == null)
                    cart = new List<Product>();

                // Add item to cart
                cart.Add(new Product
                {
                    ProductId = productId,
                    ProductQty = qty
                });

                Session["Cart"] = cart;

                labelCartCount.Text = cart.Count.ToString()+" item added";
            }
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            if (Session["Cart"] == null)
            {
                labelCartCount.Text = "Cart is empty.";
                return;
            }
            List<Product> cart = (List<Product>)Session["Cart"];
            client.CreateOrder(cart);
            Session.Remove("Cart");
            labelCartCount.Text = "";

            foreach (GridViewRow r in GridView1.Rows) {
                TextBox txtQty = (TextBox)r.FindControl("txtQty");
                txtQty.Text = "1";
            }
        }
    }
}