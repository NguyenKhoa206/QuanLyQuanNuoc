using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DBConnect
    {
        public static SqlConnection conn = new SqlConnection(@" Server=Admin-PC\SQLEXPRESS;Database=QuanNuoc;Integrated Security = True; TrustServerCertificate=True;");

        public static void Open()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }

        public static void Close()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        internal DataTable getData(string sql, SqlParameter[] pr)
        {
            throw new NotImplementedException();
        }
    }
}
