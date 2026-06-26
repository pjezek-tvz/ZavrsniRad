using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using ZavrsniRad.Data;
using ZavrsniRad.Models;
using ZavrsniRad.Models.Interfaces;
using ZavrsniRad.ViewModels;

namespace ZavrsniRad.Controllers
{
    [Authorize]
    public class TransakcijaController : Controller
    {
        private readonly ITransakcijaRepository _transakcijaRepository;
        private readonly IArtiklRepository _artiklRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TransakcijaController(
            ITransakcijaRepository transakcijaRepository,
            IArtiklRepository artiklRepository,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _transakcijaRepository = transakcijaRepository;
            _artiklRepository = artiklRepository;
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Evidencija()
        {
            var trenutniKorisnik = await _userManager.GetUserAsync(User);
            if (trenutniKorisnik == null) return Challenge();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");
            var artikliZaIzbor = _artiklRepository.SviArtikli;

            if (!jeAdmin)
            {
                artikliZaIzbor = artikliZaIzbor.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
            }

            ViewBag.Artikli = new SelectList(artikliZaIzbor, "Id", "Naziv");
            return View(new NovaTransakcijaViewModel());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Evidencija(NovaTransakcijaViewModel model)
        {
            var trenutniKorisnik = await _userManager.GetUserAsync(User);
            if (trenutniKorisnik == null) return Challenge();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");
            var artikliZaIzbor = _artiklRepository.SviArtikli;

            if (!ModelState.IsValid)
            {
                if (!jeAdmin) artikliZaIzbor = artikliZaIzbor.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
                ViewBag.Artikli = new SelectList(artikliZaIzbor, "Id", "Naziv");
                return View(model);
            }

            var artikl = _artiklRepository.DohvatiArtiklPoId(model.ArtiklId);
            if (artikl == null)
            {
                ModelState.AddModelError("", "Odabrani artikl ne postoji.");
                if (!jeAdmin) artikliZaIzbor = artikliZaIzbor.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
                ViewBag.Artikli = new SelectList(artikliZaIzbor, "Id", "Naziv");
                return View(model);
            }


            if (!jeAdmin && artikl.IdentifikatorPoslovnice != trenutniKorisnik.IdentifikatorPoslovnice)
            {
                ModelState.AddModelError("", "Nemate ovlasti za unos transakcija u ovoj poslovnici.");
                if (!jeAdmin) artikliZaIzbor = artikliZaIzbor.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
                ViewBag.Artikli = new SelectList(artikliZaIzbor, "Id", "Naziv");
                return View(model);
            }

            var novaTransakcija = new Transakcija
            {
                ArtiklId = model.ArtiklId,
                Kolicina = model.Kolicina,
                Tip = model.Tip,
                Napomena = model.Napomena,
                Datum = DateTime.Now,
                IdentifikatorPoslovnice = artikl.IdentifikatorPoslovnice,
                KorisnikId = trenutniKorisnik.Id 
            };

            _transakcijaRepository.DodajTransakciju(novaTransakcija);

            ModelState.Clear();
            ViewBag.PorukaOUspjehu = $"Uspješno spremljen {model.Tip} za artikl: {artikl.Naziv} ({model.Kolicina} kom).";

            if (!jeAdmin) artikliZaIzbor = artikliZaIzbor.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
            ViewBag.Artikli = new SelectList(artikliZaIzbor, "Id", "Naziv");

            return View(new NovaTransakcijaViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Povijest()
        {
            var trenutniKorisnik = await _userManager.GetUserAsync(User);
            if (trenutniKorisnik == null) return Challenge();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");


            var upitZaTransakcije = _context.Transakcije.Include(t => t.Artikl).AsQueryable();

            if (!jeAdmin)
            {
                upitZaTransakcije = upitZaTransakcije.Where(t => t.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
            }

            var rezultati = await upitZaTransakcije.OrderByDescending(t => t.Datum).ToListAsync();
            return View(rezultati);
        }


        [HttpGet]
        public IActionResult DohvatiStanje(int artiklId)
        {
            var artikl = _artiklRepository.DohvatiArtiklPoId(artiklId);
            if (artikl == null) return NotFound();

            return Json(new { stanje = artikl.TrenutnoStanje });
        }
    }
}