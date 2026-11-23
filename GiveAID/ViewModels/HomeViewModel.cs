using GiveAID.Models;

namespace GiveAID.ViewModels
{
    public class HomeViewModel
    {
        public AboutSection? ReadAboutUs { get; set; }
        public AboutSection? OurMission { get; set; }
        public List<NGO> FeaturedNGOs { get; set; } = new();
        public List<Cause> FeaturedCauses { get; set; } = new();
        public List<Programme> UpcomingProgrammes { get; set; } = new();
        public List<Partner> Partners { get; set; } = new();
        public List<GalleryItem> GalleryPreview { get; set; } = new();

        // Live Database Statistics
        public int TotalNGOs { get; set; }
        public int TotalProgrammes { get; set; }
        public int TotalDonors { get; set; }
        public decimal TotalFundsRaised { get; set; }
        public Dictionary<int, decimal> CauseRaisedAmounts { get; set; } = new();
    }
}