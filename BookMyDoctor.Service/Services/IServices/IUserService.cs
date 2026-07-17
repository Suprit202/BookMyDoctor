using BookMyDoctor.Service.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.Services.IServices
{
    public interface IUserService
    {
        Task<List<UserDTO>> GetAllUsers();
    }
}
