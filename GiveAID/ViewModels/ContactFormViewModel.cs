using System.ComponentModel.DataAnnotations;

namespace GiveAID.ViewModels
{
    public class ContactFormViewModel
    {
        [Required(ErrorMessage = "Please enter your full name.")]
        [StringLength(120)]
        [Display(Name = "Your Full Name")]
        public string SenderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150)]
        [Display(Name = "Email Address")]
        public string SenderEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a subject.")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write your message or enquiry.")]
        [StringLength(2500)]
        public string Message { get; set; } = string.Empty;
    }
}