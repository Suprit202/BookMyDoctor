using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class HospitalViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hospital name is required.")]
        [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters.")]
        [Display(Name = "Hospital Name")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Registration number is required.")]
        [StringLength(100, ErrorMessage = "Registration number cannot exceed 100 characters.")]
        [Display(Name = "Registration Number")]
        public string RegistrationNumber { get; set; } = null!;

        [Required(ErrorMessage = "Country is required.")]
        [Display(Name = "Country")]
        public int CountryId { get; set; }

        [Required(ErrorMessage = "State is required.")]
        [Display(Name = "State/Province")]
        public int StateId { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(250, ErrorMessage = "Location cannot exceed 250 characters.")]
        [Display(Name = "Address / Location")]
        public string Location { get; set; } = null!;

        [StringLength(2000, ErrorMessage = "Description is too long.")]
        public string? Description { get; set; }

        // Audit fields
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
