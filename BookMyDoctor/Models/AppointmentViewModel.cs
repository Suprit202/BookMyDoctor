using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class AppointmentViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Appointment Code")]
        public string AppointmentCode { get; set; } = null!;

        [Required(ErrorMessage = "Please select an appointment date.")]
        [Display(Name = "Date")]
        public DateOnly AppointmentDate { get; set; }

        [Required(ErrorMessage = "Please select an appointment time.")]
        [Display(Name = "Time")]
        public TimeOnly AppointmentTime { get; set; }

        [Required(ErrorMessage = "Please select a doctor.")]
        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Please select a hospital.")]
        [Display(Name = "Hospital")]
        public int HospitalId { get; set; }

        [Required(ErrorMessage = "Patient name is required.")]
        [StringLength(150, ErrorMessage = "Name cannot exceed 150 characters.")]
        [Display(Name = "Patient Name")]
        public string PatientName { get; set; } = null!;

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(150)]
        [Display(Name = "Email Address")]
        public string PatientEmail { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string PatientPhoneNumber { get; set; } = null!;

        public int StatusId { get; set; }

        [StringLength(500, ErrorMessage = "Remarks cannot exceed 500 characters.")]
        [Display(Name = "Additional Remarks")]
        public string? Remarks { get; set; }

        // Audit fields (Usually hidden on the UI, but good to keep in the VM)
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
