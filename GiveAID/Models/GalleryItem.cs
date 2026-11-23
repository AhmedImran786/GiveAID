using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class GalleryItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Image title is required.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Image")]
        public string ImageUrl { get; set; } = string.Empty;

        [StringLength(80)]
        public string Category { get; set; } = "Community Welfare";

        public bool IsFeatured { get; set; } = true;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}