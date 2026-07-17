using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class DoctorCardDTO
    {
        public int Id { get; set; }
        public string DoctorName { get; set; } = null!;
        public TimeOnly DayStartTime { get; set; }
        public TimeOnly DayEndTime { get; set; }
        public int AppointmentSlotTime { get; set; }
        public List<string> Departments { get; set; } = new();
        public List<string> Specializations { get; set; } = new();
    }
}
