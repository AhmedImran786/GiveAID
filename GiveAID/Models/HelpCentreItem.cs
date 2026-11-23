using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class HelpCentreItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        [StringLength(80)]
        public string Category { get; set; } = "General"; // Donations, Volunteering, Account, NGOs

        [Required(ErrorMessage = "Question is required.")]
        [StringLength(300)]
        public string Question { get; set; } = string.Empty;

        [Required(ErrorMessage = "Answer is required.")]
        [StringLength(2500)]
        public string Answer { get; set; } = string.Empty;

        public int DisplayOrder { get; set; } = 1;

        public bool IsPublished { get; set; } = true;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}