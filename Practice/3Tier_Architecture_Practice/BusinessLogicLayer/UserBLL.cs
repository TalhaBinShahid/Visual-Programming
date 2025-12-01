using System;
using System.Data;
using AppProps;
using DataAccessLayer;

namespace BusinessLogicLayer
{
    public class UserBLL
    {
        UserDAL DAL = new UserDAL();
        public bool InsertUserBLL(User U)
        {
            return DAL.InsertUserDAL(U);
        }

        public bool UpdateUserBLL(User U) 
        {
            return DAL.UpdateUserDAL(U);
        }

        public bool DeleteUserBLL(User U)
        {
            return DAL.DeleteUserDAL(U);
        }

        public DataTable GetUserBLL(User U)
        {
            return DAL.GetUserDAL(U);
        }

        public DataTable GetUsersBLL()
        {
            return DAL.GetUsersDAL();
        }
    }
}
