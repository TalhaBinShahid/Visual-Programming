using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using CRUD_using_LinqToList.Models;

namespace CRUD_using_LinqToList.Services
{
    public class UserService
    {
        private static List<User> userList = new List<User>();
        private const string API_URL = "https://jsonplaceholder.typicode.com/users";

        public void LoadUsersFromAPI()
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    string jsonResponse = client.DownloadString(API_URL);
                    
                    userList = ParseJsonToUsers(jsonResponse);
                }
            }
            catch (Exception)
            {
                userList = new List<User>();
            }
        }

        private List<User> ParseJsonToUsers(string json)
        {
            List<User> users = new List<User>();
            
            json = json.Trim();
            if (json.StartsWith("["))
                json = json.Substring(1);
            if (json.EndsWith("]"))
                json = json.Substring(0, json.Length - 1);

            string[] userObjects = json.Split(new[] { "},{" }, StringSplitOptions.None);

            foreach (string userObj in userObjects)
            {
                string obj = userObj.Replace("{", "").Replace("}", "");
                User user = new User();

                string[] properties = obj.Split(',');
                foreach (string prop in properties)
                {
                    if (prop.Contains("\"id\""))
                    {
                        string idValue = prop.Split(':')[1].Trim();
                        user.Id = int.Parse(idValue);
                    }
                    else if (prop.Contains("\"name\""))
                    {
                        string nameValue = prop.Split(new[] { ':' }, 2)[1].Trim().Replace("\"", "");
                        user.Name = nameValue;
                    }
                    else if (prop.Contains("\"email\"") && !prop.Contains("@"))
                    {
                        continue;
                    }
                    else if (prop.Contains("@"))
                    {
                        string emailValue = prop.Split(new[] { ':' }, 2)[1].Trim().Replace("\"", "");
                        user.Email = emailValue;
                    }
                }

                int addressStart = userObj.IndexOf("\"address\"");
                if (addressStart >= 0)
                {
                    string addressPart = userObj.Substring(addressStart);
                    
                    string street = "";
                    string city = "";
                    
                    int streetIndex = addressPart.IndexOf("\"street\"");
                    if (streetIndex >= 0)
                    {
                        int colonIndex = addressPart.IndexOf(':', streetIndex);
                        int endIndex = addressPart.IndexOf(',', colonIndex);
                        if (endIndex < 0) endIndex = addressPart.IndexOf('}', colonIndex);
                        street = addressPart.Substring(colonIndex + 1, endIndex - colonIndex - 1).Trim().Replace("\"", "");
                    }
                    
                    int cityIndex = addressPart.IndexOf("\"city\"");
                    if (cityIndex >= 0)
                    {
                        int colonIndex = addressPart.IndexOf(':', cityIndex);
                        int endIndex = addressPart.IndexOf(',', colonIndex);
                        if (endIndex < 0) endIndex = addressPart.IndexOf('}', colonIndex);
                        city = addressPart.Substring(colonIndex + 1, endIndex - colonIndex - 1).Trim().Replace("\"", "");
                    }
                    
                    user.Address = street + ", " + city;
                }

                if (!string.IsNullOrEmpty(user.Name))
                {
                    users.Add(user);
                }
            }

            return users;
        }

        public List<User> GetAllUsers()
        {
            return userList.ToList();
        }

        public User GetUserById(int id)
        {
            return userList.FirstOrDefault(u => u.Id == id);
        }

        public void AddUser(User user)
        {
            if (userList.Any())
            {
                user.Id = userList.Max(u => u.Id) + 1;
            }
            else
            {
                user.Id = 1;
            }
            userList.Add(user);
        }

        public bool UpdateUser(User user)
        {
            var existingUser = userList.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                existingUser.Name = user.Name;
                existingUser.Email = user.Email;
                existingUser.Address = user.Address;
                return true;
            }
            return false;
        }

        public bool DeleteUser(int id)
        {
            var user = userList.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                userList.Remove(user);
                return true;
            }
            return false;
        }

        public List<User> SearchUsers(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return userList.ToList();
            }

            return userList.Where(u => 
                u.Name.ToLower().Contains(searchTerm.ToLower()) ||
                u.Email.ToLower().Contains(searchTerm.ToLower()) ||
                u.Address.ToLower().Contains(searchTerm.ToLower())
            ).ToList();
        }
    }
}
