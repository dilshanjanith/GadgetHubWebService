using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebApplication1.ProductService;

namespace WebApplication1
{
    public partial class QuotationForm : System.Web.UI.Page
    {
        //int distributorId;
        ProductServiceSoapClient client = new ProductServiceSoapClient();
        int distributorId;
        protected void Page_Load(object sender, EventArgs e)
        {
            distributorId = int.Parse(Request.QueryString["id"]);

            if (!IsPostBack)
            {
                LoadDropDownData();
                //LoadProductData(int.Parse(ddlQuotation.SelectedValue));
            }
        }
        void LoadDropDownData() {
            List<WebApplication1.ProductService.Quotation> quotationList = new List<WebApplication1.ProductService.Quotation>();
            quotationList = client.GetQuotationListForTheDistributor(distributorId);
            ddlQuotation.DataSource = quotationList;
            ddlQuotation.DataTextField = "QuotationId";
            ddlQuotation.DataValueField = "QuotationId";
            ddlQuotation.DataBind();
        }
        void LoadProductData(int quotationId) {
            List<WebApplication1.ProductService.Quotation> quotationDataList = new List<WebApplication1.ProductService.Quotation>();
            quotationDataList = client.GetQuotationDetailsForSelectedQuotation(quotationId);
            GridView1.DataSource = quotationDataList;
            GridView1.DataBind();
        }
        protected void ddlQuotation_SelectedIndexChanged(object sender, EventArgs e)
        {
                LoadProductData(int.Parse(ddlQuotation.SelectedValue));
            
        }

        protected void btnUpdateQuotation_Click(object sender, EventArgs e)
        {
            int quotationId = int.Parse(ddlQuotation.SelectedValue);
            List<WebApplication1.ProductService.Quotation> distributorQtyAndPriceList = new List<ProductService.Quotation>();
            foreach (GridViewRow r in GridView1.Rows) {
                int productId = int.Parse(r.Cells[0].Text);
                TextBox txtAvailableQty = (TextBox)r.FindControl("txtAvailableQty");
                TextBox txtUnitPrice = (TextBox)r.FindControl("txtUnitPrice");

                distributorQtyAndPriceList.Add(new WebApplication1.ProductService.Quotation
                {
                    ProductId = productId,
                    AvailableQty = int.Parse(txtAvailableQty.Text),
                    UnitPrice = decimal.Parse(txtUnitPrice.Text) }
                );
                client.UpdateQuotationWithQtyAndPrice(quotationId, distributorQtyAndPriceList);
            }
        }
    }
}