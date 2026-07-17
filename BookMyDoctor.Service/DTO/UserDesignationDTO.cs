using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class UserDesignationDTO
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int RoleId { get; set; }

        public int? DepartmentId { get; set; }

        public int? SpecializationId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int UpdatedBy { get; set; }
    }
}
