using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class Invitation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string SenderUserId { get; set; } = string.Empty;

        [ForeignKey(nameof(SenderUserId))]
        public virtual ApplicationUser? SenderUser { get; set; }

        [Required(ErrorMessage = "Friend's name is required.")]
        [StringLength(120)]
        [Display(Name = "Friend's Name")]
        public string FriendName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Friend's email is required.")]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Friend's Email")]
        public string FriendEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Personal message is required.")]
        [StringLength(1000)]
        [Display(Name = "Invitation Message")]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string DeliveryStatus { get; set; } = "Recorded (Demo Mode)"; // Sent, Recorded (Demo Mode), Failed

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}   