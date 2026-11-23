using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class Cause
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Cause title is required.")]
        [StringLength(120)]
        [Display(Name = "Cause Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(60)]
        [Display(Name = "Icon Class")]
        public string IconClass { get; set; } = "fa-solid fa-hand-holding-heart";

        [StringLength(255)]
        [Display(Name = "Banner Image")]
        public string? ImageUrl { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000000)]
        [Display(Name = "Target Amount ($)")]
        public decimal TargetAmount { get; set; } = 10000m;

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}