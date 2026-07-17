using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class DoctorLeaveViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor ID is required.")]
        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Leave date is required.")]
        [Display(Name = "Leave Date")]
        public DateOnly LeaveDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
