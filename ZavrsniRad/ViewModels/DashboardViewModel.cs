using ZavrsniRad.Models;

namespace ZavrsniRad.ViewModels
{
    public class DashboardViewModel
    {
        public List<string> ZaliheKategorijeLabele { get; set; } = new List<string>();
        public List<decimal> ZaliheKategorijeVrijednosti { get; set; } = new List<decimal>();


        public List<string> TransakcijeDaniLabele { get; set; } = new List<string>();
        public List<int> TransakcijeDaniVrijednosti { get; set; } = new List<int>();


        public List<string> TopArtikliLabele { get; set; } = new List<string>();
        public List<int> TopArtikliVrijednosti { get; set; } = new List<int>();
    }
}