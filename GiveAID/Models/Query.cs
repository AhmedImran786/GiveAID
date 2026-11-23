using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class Query
    {
        [Key]
        public int Id { get; set; }

        // Nullable so both logged-in Users and public Contact Us visitors can submit queries
        public string? UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Your name is required.")]
        [StringLength(120)]
        [Display(Name = "Sender Name")]
        public string SenderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your email is required.")]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Sender Email")]
        public string SenderEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(2500)]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Open"; // Open, In Progress, Answered, Closed

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<QueryReply> Replies { get; set; } = new List<QueryReply>();
    }
}