using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class NGO
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "NGO name is required.")]
        [StringLength(150)]
        [Display(Name = "NGO Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Short summary is required.")]
        [StringLength(300)]
        [Display(Name = "Short Summary")]
        public string ShortDescription { get; set; } = string.Empty;

        [Required(ErrorMessage = "Detailed description is required.")]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Registration Number")]
        public string? RegistrationNumber { get; set; }

        [Required(ErrorMessage = "Contact email is required.")]
        [EmailAddress]
        [StringLength(150)]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Address { get; set; }

        [Url]
        [StringLength(200)]
        [Display(Name = "Website URL")]
        public string? WebsiteUrl { get; set; }

        [StringLength(255)]
        [Display(Name = "Logo")]
        public string? LogoUrl { get; set; }

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public virtual ICollection<Programme> Programmes { get; set; } = new List<Programme>();
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
}