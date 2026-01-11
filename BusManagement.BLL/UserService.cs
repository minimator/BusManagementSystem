using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
using BusManagement.Entity;
using BusManagement.DAL;

namespace BusManagement.BLL
{
    public class UserService
    {
        UserRepository repo = new UserRepository();

        public void Register(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                throw new Exception("All fields required");

            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            repo.Register(username, hash, "User");
        }

        public string Login(string username, string password)
        {
            var user = repo.GetUser(username);

            if (user.Hash == null)
                return null;

            bool ok = BCrypt.Net.BCrypt.Verify(password, user.Hash);

            if (!ok)
                return null;

            return user.Role;
        }
    }
}
