using GadgetHubWebService.AppLogics;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace GadgetHubWebService
{
    /// <summary>
    /// Summary description for ProductService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class ProductService : System.Web.Services.WebService
    {

        [WebMethod]
        public List<Product> GetProducts()
        {
            return new ProductLogics().GetProducts();
        }
        [WebMethod]
        public void CreateOrder(List<Product> productOrderList)
        {
             new ProductLogics().CreateOrder(productOrderList);
        }
        [WebMethod]
        public List<Quotation> GetQuotationListForTheDistributor(int distributorId)
        {
            return new ProductLogics().GetQuotationListForTheDistributor(distributorId);
        }
        [WebMethod]
        public List<Quotation> GetQuotationDetailsForSelectedQuotation(int quotationId)
        {
            return new ProductLogics().GetQuotationDetailsForSelectedQuotation(quotationId);
        }
        [WebMethod]
        public void UpdateQuotationWithQtyAndPrice(int quotationId, List<Quotation> quotationDatawithQtyAndPrice)
        {
           new ProductLogics().UpdateQuotationWithQtyAndPrice(quotationId, quotationDatawithQtyAndPrice);
        }
        
    }
}
