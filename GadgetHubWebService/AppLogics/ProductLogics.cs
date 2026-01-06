using GadgetHubWebService.DataAccess;
using GadgetHubWebService.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.AppLogics
{
    public class ProductLogics
    {
        public List<Product> GetProducts() {
            DataTable dt = new DataTable();
            List<Product> productList = new List<Product>();
            //create connection to database
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            //query to get product data from product table
            string getProductsQuery = "select * from ProductData where isActive=1";
            //sqlcommand to execute query
            SqlCommand com = new SqlCommand(getProductsQuery, dbCon);
            //open connection to the database
            dbCon.Open();
            //create object of an sqldataadapter to read and fill data into a datatable
            SqlDataAdapter adapter = new SqlDataAdapter(com);
            //fill data into the datatable using fill() method
            adapter.Fill(dt);

            //read datatable rows and add product data into the list
            foreach (DataRow r in dt.Rows) {
                productList.Add(new Product {
                    ProductId = int.Parse(r[0].ToString()),
                    ProductName= r[1].ToString(),
                    ProductStatus= int.Parse(r[2].ToString())
                });
            }
            return productList;
        }
        public int GetMaxOrderId()
        {
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            string selectMaxOrderIdQuery = "select max(orderId) from Orders";
            SqlCommand com = new SqlCommand(selectMaxOrderIdQuery, dbCon);
            dbCon.Open();
            object maxOrderId = com.ExecuteScalar();
            dbCon.Close();
            if (maxOrderId != DBNull.Value)
            {
                return Convert.ToInt32(maxOrderId) + 1;
            }
            else
            {
                return 1;
            }
        }
        public void CreateOrder(List<Product> orderProductList) {
            int maxOrderId = GetMaxOrderId();
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            string createOrderQuery = "insert into orders values(@orderId,@productId,@orderQuantity)";
            dbCon.Open();
            foreach (Product p in orderProductList) {
                SqlCommand com = new SqlCommand(createOrderQuery, dbCon);
                com.Parameters.AddWithValue("@orderId", maxOrderId);
                com.Parameters.AddWithValue("@productId", p.ProductId);
                com.Parameters.AddWithValue("@orderQuantity", p.ProductQty);
                com.ExecuteNonQuery();
            }
            dbCon.Close();
            CreateQuotation(maxOrderId, orderProductList);
        }
        public void CreateQuotation(int orderId, List<Product> orderProductList) {
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            dbCon.Open();
            List<Distributor> distributors = GetDistributors();
            string createQuotationQuery = "insert into Quotations(distributorId,orderId,status) values(@distributorId,@orderId,@status)";
            string createQuotationDetailsQuery = "insert into QuotationDetails(quotationId,productId) values(@quotationId,@productId)";
            foreach (Distributor d in distributors) {
                SqlCommand com = new SqlCommand(createQuotationQuery, dbCon);
                com.Parameters.AddWithValue("@distributorId", d.DistributorId);
                com.Parameters.AddWithValue("@orderId", orderId);
                com.Parameters.AddWithValue("@status", 1);
                com.ExecuteNonQuery();
                int maxQuotationId = GetMaxQuotationId();
                foreach (Product p in orderProductList)
                {
                    com = new SqlCommand(createQuotationDetailsQuery, dbCon);
                    com.Parameters.AddWithValue("@quotationId", maxQuotationId);
                    com.Parameters.AddWithValue("@productId", p.ProductId);
                    com.ExecuteNonQuery();
                }
            }
            dbCon.Close();
        }
        public int GetMaxQuotationId() {
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            string selectMaxQuotationIdQuery = "select max(quotationId) from Quotations";
            SqlCommand com = new SqlCommand(selectMaxQuotationIdQuery, dbCon);
            dbCon.Open();
            object maxQuotationId = com.ExecuteScalar();
            dbCon.Close();
            if (maxQuotationId != DBNull.Value)
            {
                return Convert.ToInt32(maxQuotationId);
            }
            else
            {
                return 1;
            }
        }
        public List<Distributor> GetDistributors()
        {
            List<Distributor> distributorList = new List<Distributor>();
            DataTable dt = new DataTable();
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            dbCon.Open();
            string selectDistributorQuery = "select * from Distributors";
            SqlCommand com = new SqlCommand(selectDistributorQuery, dbCon);
            SqlDataAdapter adapter = new SqlDataAdapter(com);
            adapter.Fill(dt);

            foreach (DataRow r in dt.Rows) {
                distributorList.Add(new Distributor
                {
                    DistributorId = int.Parse(r[0].ToString()),
                    DistributorName = r[1].ToString()
            });
            }
            dbCon.Close();
            return distributorList;
        }
        public List<Quotation> GetQuotationListForTheDistributor(int distributorId) {
            List<Quotation> quotationListOfDistributor = new List<Quotation>();
            DataTable dt = new DataTable();
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            dbCon.Open();
            string getquotationListOfDistributor = "select * from Quotations where distributorId=@distributorId and status=1";
            SqlCommand com = new SqlCommand(getquotationListOfDistributor, dbCon);
            com.Parameters.AddWithValue("@distributorId", distributorId);
            SqlDataAdapter adapter = new SqlDataAdapter(com);
            adapter.Fill(dt);

            foreach (DataRow r in dt.Rows)
            {
                quotationListOfDistributor.Add(new Quotation
                {
                    QuotationId=int.Parse(r[0].ToString())
                });
            }
            dbCon.Close();
            return quotationListOfDistributor;
        }
        public List<Quotation> GetQuotationDetailsForSelectedQuotation(int quotationId)
        {
            List<Quotation> quotationDataOfQuotation = new List<Quotation>();
            DataTable dt = new DataTable();
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            dbCon.Open();
            string GetQuotationDetailsForQuotationQuery = "select qd.productId,p.productName,o.orderQuantity from QuotationDetails qd"
                                                    +" join Quotations q on q.quotationId = qd.quotationId"
                                                    +" join Orders o on o.orderId = q.orderId"
                                                    +" join ProductData p on p.productId = qd.productId"
                                                    + " where q.quotationId = @quotationId group by qd.productId,p.productName,o.orderQuantity";
            SqlCommand com = new SqlCommand(GetQuotationDetailsForQuotationQuery, dbCon);
            com.Parameters.AddWithValue("@quotationId", quotationId);
            SqlDataAdapter adapter = new SqlDataAdapter(com);
            adapter.Fill(dt);

            foreach (DataRow r in dt.Rows)
            {
                quotationDataOfQuotation.Add(new Quotation
                {
                    ProductId=int.Parse(r[0].ToString()),
                    ProductName= r[1].ToString(),
                    OrderQty= int.Parse(r[2].ToString())
                });
            }
            dbCon.Close();
            return quotationDataOfQuotation;
        }
        public void UpdateQuotationWithQtyAndPrice(int quotationId,List<Quotation> quotationDatawithQtyAndPrice) {
            SqlConnection dbCon = new DataAccessLayer().CreateConnection();
            dbCon.Open();
            List<Distributor> distributors = GetDistributors();
            string updateQuotationWithPriceAndQtyQuery = "update QuotationDetails set" 
                +" distributorQty=@distributorQty," 
                +" unitPrice=@unitPrice where"
                +" productId=@productId and quotationId=@quotationId";
            foreach (Quotation quotationRow in quotationDatawithQtyAndPrice)
            {
                SqlCommand com = new SqlCommand(updateQuotationWithPriceAndQtyQuery, dbCon);
                com.Parameters.AddWithValue("@distributorQty", quotationRow.AvailableQty);
                com.Parameters.AddWithValue("@unitPrice", quotationRow.UnitPrice);
                com.Parameters.AddWithValue("@productId", quotationRow.ProductId);
                com.Parameters.AddWithValue("@quotationId", quotationId);
                com.ExecuteNonQuery();
            }
            dbCon.Close();
        }
    }
}