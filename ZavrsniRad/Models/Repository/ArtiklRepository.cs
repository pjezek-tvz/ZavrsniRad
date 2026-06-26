using ZavrsniRad.Data;
using ZavrsniRad.Models.Interfaces;

namespace ZavrsniRad.Models.Repository
{
    public class ArtiklRepository : IArtiklRepository
    {
        private readonly ApplicationDbContext _context;

        public ArtiklRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Artikl> SviArtikli => _context.Artikli;

        public Artikl? DohvatiArtiklPoId(int artiklId)
        {
            return _context.Artikli.FirstOrDefault(a => a.Id == artiklId);
        }

        public IEnumerable<Artikl> PretraziArtikle(string searchQuery)
        {
            if (string.IsNullOrEmpty(searchQuery))
            {
                return Enumerable.Empty<Artikl>();
            }

            return _context.Artikli
                .Where(a => a.Naziv.Contains(searchQuery))
                .ToList();
        }
    }
}
