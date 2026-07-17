using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class DoctorLeaveDTO
    {
        public int Id { get; set; }

        public int DoctorId { get; set; }

        public DateOnly LeaveDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int UpdatedBy { get; set; }
    }
}
