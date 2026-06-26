using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ZavrsniRad.Data;
using ZavrsniRad.Models;
using ZavrsniRad.Models.Enums;
using ZavrsniRad.Models.Interfaces;

namespace ZavrsniRad.Repositories
{
    public class TransakcijaRepository : ITransakcijaRepository
    {
        private readonly ApplicationDbContext _context;

        public TransakcijaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Transakcija> SveTransakcije => _context.Transakcije.Include(t => t.Artikl);

        public void DodajTransakciju(Transakcija transakcija)
        {
            _context.Transakcije.Add(transakcija);

            var artikl = _context.Artikli.Find(transakcija.ArtiklId);
            if (artikl != null)
            {
                if (transakcija.Tip == TipTransakcije.Ulaz)
                {
                    artikl.TrenutnoStanje += transakcija.Kolicina;
                }
                else if (transakcija.Tip == TipTransakcije.Izlaz)
                {
                    artikl.TrenutnoStanje -= transakcija.Kolicina;
                }
            }

            _context.SaveChanges();
        }
    }
}