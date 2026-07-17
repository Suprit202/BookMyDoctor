using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class DoctorViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor name is required.")]
        [StringLength(150, ErrorMessage = "Doctor name cannot exceed 150 characters.")]
        [Display(Name = "Doctor Name")]
        public string DoctorName { get; set; } = null!;

        [Required(ErrorMessage = "A linked User ID is required.")]
        [Display(Name = "Linked User Account")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Appointment slot duration is required.")]
        [Range(5, 120, ErrorMessage = "Slot time must be between 5 and 120 minutes.")]
        [Display(Name = "Slot Duration (Minutes)")]
        public int AppointmentSlotTime { get; set; }

        [Required(ErrorMessage = "Start time is required.")]
        [Display(Name = "Shift Start Time")]
        public TimeOnly DayStartTime { get; set; }

        [Required(ErrorMessage = "End time is required.")]
        [Display(Name = "Shift End Time")]
        public TimeOnly DayEndTime { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
