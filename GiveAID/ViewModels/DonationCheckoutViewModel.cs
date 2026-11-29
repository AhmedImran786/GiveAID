using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GiveAID.ViewModels
{
    public class DonationCheckoutViewModel
    {
        [Required(ErrorMessage = "Please select a cause to support.")]
        [Display(Name = "Select Cause")]
        public int CauseId { get; set; }

        [Display(Name = "Beneficiary NGO (Optional)")]
        public int? NGOId { get; set; }

        [Required(ErrorMessage = "Please enter or select a donation amount.")]
        [Range(1, 1000000, ErrorMessage = "Donation amount must be between $1 and $1,000,000.")]
        [Display(Name = "Donation Amount ($)")]
        public decimal Amount { get; set; } = 50m;

        [Required(ErrorMessage = "Your full name is required.")]
        [StringLength(120)]
        [Display(Name = "Donor Full Name")]
        public string DonorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Your email address is required.")]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Donor Email")]
        public string DonorEmail { get; set; } = string.Empty;

        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number (Optional)")]
        public string? DonorPhone { get; set; }

        [StringLength(500)]
        [Display(Name = "Dedication or Message (Optional)")]
        public string? Message { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "Simulated Card";

        [Display(Name = "Cardholder Name")]
        [StringLength(120)]
        public string? CardHolderName { get; set; }

        [Display(Name = "Card Number")]
        [StringLength(25)]
        public string? CardNumber { get; set; }

        [Display(Name = "Expiry (MM/YY)")]
        [StringLength(7)]
        public string? CardExpiry { get; set; }

        [Display(Name = "CVV")]
        [StringLength(4)]
        public string? CardCvv { get; set; }

        public List<SelectListItem> Causes { get; set; } = new();
        public List<SelectListItem> NGOs { get; set; } = new();
    }
}