using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class UserHospitalMappingViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Hospital ID is required.")]
        [Display(Name = "Hospital")]
        public int HospitalId { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
