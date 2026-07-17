using System;
using System.Collections.Generic;
using System.Text;

namespace BookMyDoctor.Service.DTO
{
    public class AppointmentDTO
    {
        public int Id { get; set; }

        public string AppointmentCode { get; set; } = null!;

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly AppointmentTime { get; set; }

        public int DoctorId { get; set; }

        public int HospitalId { get; set; }

        public string PatientEmail { get; set; } = null!;

        public string PatientPhoneNumber { get; set; } = null!;

        public int StatusId { get; set; }

        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public int CreatedBy { get; set; }

        public int UpdatedBy { get; set; }

        public string PatientName { get; set; } = null!;
    }
}
