using AppProps;
using DAL;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace BLL
{
    public class UserBLL
    {
        private readonly UserDAL _userDal;

        public UserBLL(string connectionString)
        {
            _userDal = new UserDAL(connectionString);
        }

        public bool RegisterUser(string username, string password, string fullName, string email, out string message)
        {
            message = "";
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                message = "Username and password are required.";
                return false;
            }

            if (_userDal.UsernameExists(username))
            {
                message = "Username already exists.";
                return false;
            }

            var user = new User
            {
                Username = username,
                PasswordHash = ComputeSha256Hash(password),
                FullName = fullName,
                Email = email
            };

            bool created = _userDal.CreateUser(user);
            if (!created) message = "Failed to create user.";
            return created;
        }

        public bool ValidateLogin(string username, string password, out User user, out string message)
        {
            message = "";
            user = null;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                message = "Username and password required.";
                return false;
            }

            var dbUser = _userDal.GetUserByUsername(username);
            if (dbUser == null)
            {
                message = "User not found.";
                return false;
            }

            var hash = ComputeSha256Hash(password);
            if (!string.Equals(hash, dbUser.PasswordHash, StringComparison.Ordinal))
            {
                message = "Invalid password.";
                return false;
            }

            user = dbUser;
            return true;
        }

        private static string ComputeSha256Hash(string raw)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(raw));
                var sb = new StringBuilder();
                foreach (var b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
