using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class DoctorDTO
    {
        public int Id { get; set; }

        public string DoctorName { get; set; } = null!;

        public int UserId { get; set; }

        public int AppointmentSlotTime { get; set; }

        public TimeOnly DayStartTime { get; set; }

        public TimeOnly DayEndTime { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
