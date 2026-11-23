using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Partner name is required.")]
        [StringLength(150)]
        [Display(Name = "Partner / Company Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Url]
        [StringLength(200)]
        [Display(Name = "Website URL")]
        public string? WebsiteUrl { get; set; }

        [StringLength(255)]
        [Display(Name = "Partner Logo")]
        public string? LogoUrl { get; set; }

        [StringLength(80)]
        [Display(Name = "Partnership Tier")]
        public string PartnershipType { get; set; } = "Corporate Sponsor";

        [Display(Name = "Active Status")]
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}