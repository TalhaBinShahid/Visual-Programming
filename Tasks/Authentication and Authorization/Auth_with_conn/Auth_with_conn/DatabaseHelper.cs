using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Auth_with_conn
{
    public class DatabaseHelper
    {
        private readonly string connectionString;

        public DatabaseHelper()
        {
            connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        }

        /// <summary>
        /// Authenticates user and returns user details if valid
        /// AccessLevel: 1 = Admin, 2 = User, 3 = Guest
        /// </summary>
        public UserInfo AuthenticateUser(string username, string password)
        {
            UserInfo userInfo = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Username, Password, AccessLevel FROM NewUsers WHERE Username = @username AND Password = @password";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    try
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userInfo = new UserInfo
                                {
                                    Id = Convert.ToInt32(reader["Id"]),
                                    Username = reader["Username"].ToString(),
                                    AccessLevel = Convert.ToInt32(reader["AccessLevel"])
                                };
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Database error during authentication: " + ex.Message);
                    }
                }
            }

            return userInfo;
        }

        /// <summary>
        /// Gets all users from database
        /// </summary>
        public DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Username, AccessLevel FROM NewUsers";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    try
                    {
                        conn.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Database error while fetching users: " + ex.Message);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// Checks if user has required access level
        /// </summary>
        public bool CheckAccess(string username, int requiredAccessLevel)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT AccessLevel FROM NewUsers WHERE Username = @username";
                
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        
                        if (result != null)
                        {
                            int userAccessLevel = Convert.ToInt32(result);
                            return userAccessLevel == requiredAccessLevel;
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Database error during authorization: " + ex.Message);
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Gets access level name from integer value
        /// </summary>
        public static string GetAccessLevelName(int accessLevel)
        {
            switch (accessLevel)
            {
                case 1:
                    return "Admin";
                case 2:
                    return "User";
                case 3:
                    return "Guest";
                default:
                    return "Unknown";
            }
        }
    }

    /// <summary>
    /// User information model
    /// </summary>
    public class UserInfo
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public int AccessLevel { get; set; }
    }
}
