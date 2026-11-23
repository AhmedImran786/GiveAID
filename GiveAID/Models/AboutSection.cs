using System.ComponentModel.DataAnnotations;

namespace GiveAID.Models
{
    public class AboutSection
    {
        [Key]
        public int Id { get; set; }

        // Unique key such as: WhatWeDo, OurMission, OurTeam, Careers, OurAchievements, OurSupporters, ReadAboutUs
        [Required]
        [StringLength(60)]
        public string SectionKey { get; set; } = string.Empty;

        [Required(ErrorMessage = "Section title is required.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Subtitle { get; set; }

        [Required(ErrorMessage = "Section content is required.")]
        public string Content { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ImageUrl { get; set; }

        public int DisplayOrder { get; set; } = 1;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}