using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class ProgrammeInterest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProgrammeId { get; set; }

        [ForeignKey(nameof(ProgrammeId))]
        public virtual Programme? Programme { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [StringLength(400)]
        [Display(Name = "Volunteer Note")]
        public string? Note { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Registered"; // Registered, Approved, Attended, Cancelled

        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    }
}