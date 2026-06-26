namespace ZavrsniRad.Models.Interfaces
{
    public interface IArtiklRepository
    {
        IEnumerable<Artikl> SviArtikli { get; }
        Artikl? DohvatiArtiklPoId(int artiklId);

        IEnumerable<Artikl> PretraziArtikle(string searchQuery);
    }
}
