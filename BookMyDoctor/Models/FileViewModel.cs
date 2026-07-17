using System.ComponentModel.DataAnnotations;

namespace BookMyDoctor.Models
{
    public class FileViewModel
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        [Required(ErrorMessage = "Entity type is required.")]
        public int EntityType { get; set; }

        [Required(ErrorMessage = "Entity ID is required.")]
        public int EntityId { get; set; }

        [Required(ErrorMessage = "File type is required.")]
        [Display(Name = "File Type")]
        public int FileType { get; set; }

        [Required(ErrorMessage = "File name is required.")]
        [StringLength(255, ErrorMessage = "File name cannot exceed 255 characters.")]
        [Display(Name = "File Name")]
        public string FileName { get; set; } = null!;

        [Display(Name = "Upload Document")]
        public IFormFile? FileUpload { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
}
