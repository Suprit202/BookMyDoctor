using BookMyDoctor.Repository.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Repository.Repositories.IRepository
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
    }
}
