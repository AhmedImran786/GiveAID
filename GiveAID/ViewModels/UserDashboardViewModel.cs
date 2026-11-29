using GiveAID.Models;

namespace GiveAID.ViewModels
{
    public class UserDashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime MemberSince { get; set; }

        public decimal TotalDonated { get; set; }
        public int CompletedDonationsCount { get; set; }
        public int RegisteredProgrammesCount { get; set; }
        public int OpenQueriesCount { get; set; }
        public int InvitationsSentCount { get; set; }

        public List<Donation> RecentDonations { get; set; } = new();
        public List<ProgrammeInterest> UpcomingProgrammes { get; set; } = new();
    }
}