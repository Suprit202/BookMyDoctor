using System;

namespace BookMyDoctor.Models
{
    public class DoctorCardViewModel
    {
        public int Id { get; set; }
        public string DoctorName { get; set; } = null!;
        public List<string> Departments { get; set; } = new();
        public List<string> Specializations { get; set; } = new();

        public TimeOnly DayStartTime { get; set; }
        public TimeOnly DayEndTime { get; set; }
        public int AppointmentSlotTime { get; set; }
    }
}