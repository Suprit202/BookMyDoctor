using System;

namespace BookMyDoctor.Service.DTO
{
    public class AppointmentReceiptDTO
    {
        public string AppointmentCode { get; set; } = null!;
        public string PatientName { get; set; } = null!;
        public string DoctorName { get; set; } = null!;
        public string HospitalName { get; set; } = null!;
        public string Location { get; set; } = null!;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
    }
}