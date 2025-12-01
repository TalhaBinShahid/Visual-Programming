using AppProps;
using DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class UserDAL
    {
        private readonly string _connectionString;
        public UserDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public bool CreateUser(User user)
        {
            const string sql = @"
                INSERT INTO Users (Username, PasswordHash, FullName, Email)
                VALUES (@Username, @PasswordHash, @FullName, @Email);
            ";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@FullName", (object)user.FullName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Email", (object)user.Email ?? DBNull.Value);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public User GetUserByUsername(string username)
        {
            const string sql = @"
                SELECT UserId, Username, PasswordHash, FullName, Email
                FROM Users
                WHERE Username = @Username;
            ";

            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new User
                        {
                            UserId = Convert.ToInt32(rdr["UserId"]),
                            Username = rdr["Username"].ToString(),
                            PasswordHash = rdr["PasswordHash"].ToString(),
                            FullName = rdr["FullName"] == DBNull.Value ? null : rdr["FullName"].ToString(),
                            Email = rdr["Email"] == DBNull.Value ? null : rdr["Email"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public bool UsernameExists(string username)
        {
            const string sql = "SELECT COUNT(1) FROM Users WHERE Username = @Username";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}
