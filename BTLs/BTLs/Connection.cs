using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTLs
{
    internal class Connection
    {
        private static string stringConnection = ConfigurationManager.ConnectionStrings["MyConnection"].ConnectionString;
        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(stringConnection);
        } 
    }
}
