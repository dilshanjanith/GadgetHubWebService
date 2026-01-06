using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
    public class Quotation
    {
        public int QuotationId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int OrderQty { get; set; }
        public decimal UnitPrice { get; set; }
        public int AvailableQty { get; set; }

    }
}