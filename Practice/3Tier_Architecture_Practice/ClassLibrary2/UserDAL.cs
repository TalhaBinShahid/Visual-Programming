using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppProps;

namespace DataAccessLayer
{
    public class UserDAL
    {
        DbCon con = new DbCon();
        public bool InsertUserDAL(User U)
        {
            return con.UDI("Insert into users (Name, Email, Address) values ('" + U.Name + "', '" + U.Email + "', '" + U.Address + "')");
        }

        public bool UpdateUserDAL(User U)
        {
            return con.UDI("Update users set Name = '" + U.Name + "', Email = '" + U.Email + "', Address = '" + U.Address + "'");
        }

        public bool DeleteUserDAL(User U)
        {
            return con.UDI("Delete * from Users where Id = " + U.Id);
        }

        public DataTable GetUserDAL(User U)
        {
            return con.Search("Select * from Users where Id = " + U.Id);
        }

        public DataTable GetUsersDAL()
        {
            return con.Search("Select * from Users");
        }
    }
}
