using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class Programme
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Programme title is required.")]
        [StringLength(180)]
        [Display(Name = "Programme Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Short summary is required.")]
        [StringLength(300)]
        [Display(Name = "Short Summary")]
        public string ShortDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full description is required.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date & Time")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date & Time")]
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Programme Banner")]
        public string? ImageUrl { get; set; }

        [Range(1, 50000)]
        [Display(Name = "Volunteer Capacity")]
        public int? MaxParticipants { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Upcoming"; // Upcoming, Ongoing, Completed, Cancelled

        [Display(Name = "Featured")]
        public bool IsFeatured { get; set; } = false;

        [Required]
        [Display(Name = "Organizing NGO")]
        public int NGOId { get; set; }

        [ForeignKey(nameof(NGOId))]
        public virtual NGO? NGO { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<ProgrammeInterest> ProgrammeInterests { get; set; } = new List<ProgrammeInterest>();
    }
}