using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    public class DbCon
    {
        private SqlConnection con;
        public DbCon()
        {
            con = new SqlConnection("Data Source=Talha-ZBook\\SQLEXPRESS;Initial Catalog=UserInputDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }

        public bool UDI(string qry)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(qry, con);
                bool r = cmd.ExecuteNonQuery() > 0;
                con.Close();
                return r;

            }
            catch (Exception)
            {
                return false;
            }
        }

        public DataTable Search(string qry)
        {
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter(qry, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            con.Close();
            return dt;
        }

    }
}
