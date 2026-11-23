using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class QueryReply
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QueryId { get; set; }

        [ForeignKey(nameof(QueryId))]
        public virtual Query? Query { get; set; }

        public string? RepliedByUserId { get; set; }

        [ForeignKey(nameof(RepliedByUserId))]
        public virtual ApplicationUser? RepliedByUser { get; set; }

        [Required]
        [StringLength(120)]
        public string SenderDisplayName { get; set; } = "Give-AID Support Team";

        public bool IsAdminReply { get; set; } = true;

        [Required(ErrorMessage = "Reply message is required.")]
        [StringLength(2500)]
        public string ReplyMessage { get; set; } = string.Empty;

        public DateTime RepliedAt { get; set; } = DateTime.UtcNow;
    }
}