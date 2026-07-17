using System.Threading.Tasks;
using BookMyDoctor.Service.DTO;

namespace BookMyDoctor.Service.Services
{
    public interface IAccountService
    {
        Task<UserDTO?> Login(string email, string password);
        Task<bool> VerifyUserRole(int userId, string roleName);
        Task<string> GetUserRoleName(int userId);
    }
}