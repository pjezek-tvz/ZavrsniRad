using ZavrsniRad.Models;

namespace ZavrsniRad.ViewModels
{
    public class ArtiklPopisViewModel
    {
        public IEnumerable<Artikl> Artikli { get; set; }

        public string NaslovStranice { get; set; }

        public int UkupnoArtikala => Artikli.Count();
    }
}
