using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Repository.Repositories.RepositoriesBase;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace BookMyDoctor.Repository.Repositories
{
    public class AccountRepository : RepositoryBase, IAccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateUser(string email, string password)
        {
            try
            {
                return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }

        public async Task<bool> UserHasRole(int userId, string roleName)
        {
            try
            {
                return await _context.UserDesignations
            .Include(ud => ud.Role)
            .AnyAsync(ud => ud.UserId == userId && ud.Role.Name == roleName);
            }
            catch (Exception error)
            {
                HandleError(error);
                throw;
            }
        }
    }
}