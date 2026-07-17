using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class UserDesignationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "User ID is required.")]
        [Display(Name = "User")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Role ID is required.")]
        [Display(Name = "Role")]
        public int RoleId { get; set; }

        [Display(Name = "Department")]
        public int? DepartmentId { get; set; }

        [Display(Name = "Specialization")]
        public int? SpecializationId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
