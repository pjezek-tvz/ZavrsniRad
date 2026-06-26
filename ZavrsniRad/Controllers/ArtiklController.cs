using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using ZavrsniRad.Data;
using ZavrsniRad.Models;
using ZavrsniRad.Models.Enums;
using ZavrsniRad.Models.Interfaces;
using ZavrsniRad.ViewModels;

namespace ZavrsniRad.Controllers
{
    [Authorize] 
    public class ArtiklController : Controller
    {
        private readonly IArtiklRepository _artiklRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ArtiklController(IArtiklRepository artiklRepository, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _artiklRepository = artiklRepository;
            _context = context;
            _userManager = userManager;
        }


        [HttpGet]
        public async Task<IActionResult> Popis(string? odabranaKategorija, string? traziPojam, int? poslovnicaId)
        {
            var trenutniKorisnik = await _userManager.GetUserAsync(User);
            if (trenutniKorisnik == null) return Challenge();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");
            var vm = new ArtiklPopisViewModel();


            var upit = _context.Artikli.AsQueryable();


            if (!jeAdmin)
            {
                upit = upit.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
            }
            else
            {
                if (poslovnicaId.HasValue)
                {
                   
                    string trazeniIdString = poslovnicaId.Value.ToString();

                    upit = upit.Where(a => a.IdentifikatorPoslovnice == trazeniIdString);
                }
            }

           
            if (!string.IsNullOrEmpty(traziPojam))
            {
                upit = upit.Where(a => a.Naziv.ToLower().Contains(traziPojam.ToLower()));
            }

            
            if (!string.IsNullOrEmpty(odabranaKategorija))
            {
                if (Enum.TryParse<KategorijaArtikla>(odabranaKategorija, out var trazenaKategorija))
                {
                    upit = upit.Where(a => a.Kategorija == trazenaKategorija);
                }
            }

            
            vm.Artikli = await upit.ToListAsync();
            vm.NaslovStranice = jeAdmin ? "Centralni pregled zaliha (Admin)" : "Pregled artikala poslovnice";

            
            ViewBag.TrenutniFilter = odabranaKategorija;
            ViewBag.TraziPojam = traziPojam;
            ViewBag.PoslovnicaId = poslovnicaId;

            return View(vm);
        }





        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [Authorize(Roles = "Admin")] 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Artikl artikl)
        {
            if (!ModelState.IsValid)
            {
                return View(artikl);
            }


            _context.Artikli.Add(artikl);
            _context.SaveChanges();

            return RedirectToAction(nameof(Popis));
        }


        [Authorize(Roles = "Admin")] 
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var artikl = _artiklRepository.DohvatiArtiklPoId(id);
            if (artikl == null)
            {
                return NotFound();
            }
            return View(artikl);
        }


        [Authorize(Roles = "Admin")] 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Artikl artikl)
        {
            if (id != artikl.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(artikl);
            }

            _context.Artikli.Update(artikl);
            _context.SaveChanges();

            return RedirectToAction(nameof(Popis));
        }


        [Authorize(Roles = "Admin")] 
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var artikl = _artiklRepository.DohvatiArtiklPoId(id);
            if (artikl == null)
            {
                return NotFound();
            }
            return View(artikl);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var artikl = _context.Artikli.Find(id);
            if (artikl != null)
            {
                _context.Artikli.Remove(artikl);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Popis));
        }
    }
}