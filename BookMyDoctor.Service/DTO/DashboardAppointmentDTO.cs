using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class DashboardAppointmentDTO
    {
        public int AppointmentId { get; set; }
        public string AppointmentCode { get; set; } = null!;
        public string PatientName { get; set; } = null!;
        public string DoctorName { get; set; } = null!;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public string Status { get; set; } = null!;
        public string? Remarks { get; set; }
    }
}
