using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class UserHospitalMappingDTO
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int HospitalId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int UpdatedBy { get; set; }
    }
}
