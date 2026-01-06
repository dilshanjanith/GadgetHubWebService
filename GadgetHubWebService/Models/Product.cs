using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int ProductStatus { get; set; }
        public int ProductQty { get; set; }
    }
}