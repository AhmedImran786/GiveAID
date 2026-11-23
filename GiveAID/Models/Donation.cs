using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GiveAID.Models
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Transaction Reference")]
        public string TransactionReference { get; set; } = string.Empty;

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        [Required]
        [Display(Name = "Donation Cause")]
        public int CauseId { get; set; }

        [ForeignKey(nameof(CauseId))]
        public virtual Cause? Cause { get; set; }

        [Display(Name = "Beneficiary NGO")]
        public int? NGOId { get; set; }

        [ForeignKey(nameof(NGOId))]
        public virtual NGO? NGO { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(1, 1000000, ErrorMessage = "Donation amount must be between $1 and $1,000,000.")]
        [Display(Name = "Amount ($)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(120)]
        [Display(Name = "Donor Full Name")]
        public string DonorName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Donor Email")]
        public string DonorEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(30)]
        [Display(Name = "Donor Phone")]
        public string? DonorPhone { get; set; }

        [StringLength(500)]
        [Display(Name = "Donor Message")]
        public string? Message { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Simulated Card";

        // Safe masked info only (e.g., "**** 4242") - NEVER store full card numbers or CVV
        [StringLength(20)]
        [Display(Name = "Card Last 4 Digits")]
        public string? MaskedCardNumber { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; } = "Completed"; // Completed, Failed, Pending

        [Display(Name = "Donation Date")]
        public DateTime DonationDate { get; set; } = DateTime.UtcNow;
    }
}