using BookMyDoctor.Repository.Entities;

namespace BookMyDoctor.Service.DTO
{
    public class DoctorSearchFiltersDTO
    {
        public IEnumerable<Hospital> Hospitals { get; set; } = new List<Hospital>();
        public IEnumerable<DepartmentLookup> Departments { get; set; } = new List<DepartmentLookup>();
        public IEnumerable<SpecializationLookup> Specializations { get; set; } = new List<SpecializationLookup>();
    }
}