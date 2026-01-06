using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class DistributorLoginForm : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string distributorId = txtDistributorId.Text;

            if (!string.IsNullOrEmpty(distributorId))
            {
                // Redirect to quotation form with distributor ID
                Response.Redirect("QuotationForm.aspx?id=" + distributorId);
            }
            else
            {
            }
        }
    }
}