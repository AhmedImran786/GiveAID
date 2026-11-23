using GiveAID.Models;

namespace GiveAID.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalNGOs { get; set; }
        public int TotalDonations { get; set; }
        public decimal TotalDonationAmount { get; set; }
        public int TotalProgrammes { get; set; }
        public int UpcomingProgrammesCount { get; set; }
        public int OpenQueriesCount { get; set; }

        public List<Donation> RecentDonations { get; set; } = new();
        public List<ApplicationUser> RecentUsers { get; set; } = new();
        public List<Query> RecentQueries { get; set; } = new();
    }
}