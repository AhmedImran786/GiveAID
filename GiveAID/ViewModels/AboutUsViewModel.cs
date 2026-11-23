using GiveAID.Models;

namespace GiveAID.ViewModels
{
    public class AboutUsViewModel
    {
        public List<AboutSection> Sections { get; set; } = new();
        public int TotalNGOs { get; set; }
        public int TotalCauses { get; set; }
        public int TotalProgrammes { get; set; }
        public decimal TotalFundsRaised { get; set; }
    }
}