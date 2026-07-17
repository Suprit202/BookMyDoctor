using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class HospitalDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string RegistrationNumber { get; set; } = null!;

        public int CountryId { get; set; }

        public int StateId { get; set; }

        public string Location { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int UpdatedBy { get; set; }
    }
}
