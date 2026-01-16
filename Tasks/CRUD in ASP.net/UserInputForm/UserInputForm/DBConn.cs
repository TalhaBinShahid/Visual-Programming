using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UserInputForm
{
    public class DBConn
    {
        private SqlConnection conn;

        public DBConn()
        {
            conn = new SqlConnection("Data Source=Talha-ZBook\\SQLEXPRESS;Initial Catalog=UserInputDB;Integrated Security=True;TrustServerCertificate=True");

        }
        public bool UDI(string qry)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(qry, conn);
                bool r = cmd.ExecuteNonQuery() > 0;
                conn.Close();
                return r;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public DataTable search(string qry)
        {
            conn.Open();
            SqlDataAdapter sda = new SqlDataAdapter(qry, conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            conn.Close();
            return dt;
        }
    }

    }
