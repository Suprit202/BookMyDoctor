using BookMyDoctor.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Repository.Repositories.IRepository
{
    public interface IAccountRepository
    {
        Task<User?> AuthenticateUser(string email, string password);
        Task<bool> UserHasRole(int userId, string roleName);
    }
}
