using System;

namespace BookMyDoctor.Service.DTOs
{
    public class BookingRequestDTO
    {
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; } = null!;
        public string PatientName { get; set; } = null!;
        public string PatientEmail { get; set; } = null!;
        public string PatientPhoneNumber { get; set; } = null!;
        public int CountryCodeId { get; set; }
        public string? Remarks { get; set; }
    }
}