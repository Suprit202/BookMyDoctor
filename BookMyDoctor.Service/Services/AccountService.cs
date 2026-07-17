using AutoMapper;
using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Service.DTO;
using BookMyDoctor.Service.Services.ServicesBase;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace BookMyDoctor.Service.Services
{
    public class AccountService : ServiceBase, IAccountService
    {
        private readonly IGenericRepository<UserDesignation> _userRole;
        private readonly IAccountRepository _repository;
        private readonly IMapper _mapper;

        public AccountService(IAccountRepository repository, IMapper mapper, IGenericRepository<UserDesignation> userRole)
        {
            _repository = repository;
            _mapper = mapper;
            _userRole = userRole;
        }

        public async Task<UserDTO?> Login(string email, string password)
        {
            try
            {
                var user = await _repository.AuthenticateUser(email, password);
                return _mapper.Map<UserDTO>(user);
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<bool> VerifyUserRole(int userId, string roleName)
        {
            try
            {
                return await _repository.UserHasRole(userId, roleName);
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<string> GetUserRoleName(int userId)
        {
            try
            {
                var results = await _userRole.FindAsync(
                    ud => ud.UserId == userId,
                    ud => ud.Role
                );

                var designation = results.FirstOrDefault();
                return designation?.Role?.Name ?? "Patient";
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

    }
}