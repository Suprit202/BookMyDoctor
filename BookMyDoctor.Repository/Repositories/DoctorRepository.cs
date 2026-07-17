using BookMyDoctor.Repository.Entities;
using BookMyDoctor.Repository.Repositories.IRepository;
using BookMyDoctor.Repository.Repositories.RepositoriesBase;
using BookMyDoctor.Utility.Logger;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookMyDoctor.Repository.Repositories
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly AppDbContext _context;

        public DoctorRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public IQueryable<Doctor> GetDoctorsWithFullDetailsAsync()
        {
            return _context.Doctors
                .Include(d => d.User)
                    .ThenInclude(u => u.UserHospitalMappings)
                .Include(d => d.User)
                    .ThenInclude(u => u.UserDesignations)
                        .ThenInclude(ud => ud.Department)
                .Include(d => d.User)
                    .ThenInclude(u => u.UserDesignations)
                        .ThenInclude(ud => ud.Specialization);
        }
    }
}