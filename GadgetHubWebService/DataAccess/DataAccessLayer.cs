using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace GadgetHubWebService.DataAccess
{
    public class DataAccessLayer
    {
        string connectionString = "Server=GM-LAB01-LECPC;Database=GadgetHubDb;Trusted_Connection=True;";
        public SqlConnection CreateConnection()
        {
            SqlConnection con = new SqlConnection(connectionString);
            return con;
        }
    }
}