using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using ZavrsniRad.Data;
using ZavrsniRad.ViewModels;

namespace ZavrsniRad.Controllers
{
    [Authorize(Roles = "Admin")] 
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel();

            var zalihePoKategorijama = await _context.Artikli
                .GroupBy(a => a.Kategorija)
                .Select(g => new { Kategorija = g.Key.ToString(), Ukupno = g.Sum(a => a.TrenutnoStanje) })
                .ToListAsync();

            vm.ZaliheKategorijeLabele = zalihePoKategorijama.Select(z => z.Kategorija).ToList();
            vm.ZaliheKategorijeVrijednosti = zalihePoKategorijama.Select(z => z.Ukupno).ToList();



            var sedamDanaPrije = DateTime.Now.AddDays(-7);
            var transakcijeZadnjih7Dana = await _context.Transakcije
                .Where(t => t.Datum >= sedamDanaPrije)
                .ToListAsync();



            var zadnjih7Dana = Enumerable.Range(0, 7)
                .Select(d => DateTime.Now.Date.AddDays(-d))
                .Reverse()
                .ToList();

            foreach (var dan in zadnjih7Dana)
            {
                vm.TransakcijeDaniLabele.Add(dan.ToString("dd.MM."));
                vm.TransakcijeDaniVrijednosti.Add(transakcijeZadnjih7Dana.Count(t => t.Datum.Date == dan));
            }


            var topArtikli = await _context.Transakcije
                .Include(t => t.Artikl)
                .GroupBy(t => t.Artikl.Naziv)
                .Select(g => new { Naziv = g.Key, BrojTransakcija = g.Count() })
                .OrderByDescending(g => g.BrojTransakcija)
                .Take(5)
                .ToListAsync();

            vm.TopArtikliLabele = topArtikli.Select(t => t.Naziv).ToList();
            vm.TopArtikliVrijednosti = topArtikli.Select(t => t.BrojTransakcija).ToList();

            return View(vm);
        }
    }
}