using BookMyDoctor.Repository.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookMyDoctor.Repository.Repositories.IRepository
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        IQueryable<Doctor> GetDoctorsWithFullDetailsAsync();
    }
}