using ZavrsniRad.Data;
using ZavrsniRad.Models.Interfaces;

namespace ZavrsniRad.Models.Repository
{
    public class InventuraRepository : IInventuraRepository
    {
        private readonly ApplicationDbContext _context;

        public InventuraRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Inventura> SveInventure => _context.Inventure;

        public void SpremiInventuru(Inventura inventura)
        {
            _context.Inventure.Add(inventura);
            _context.SaveChanges(); 
        }
    }
}
