using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ZavrsniRad.Data;
using ZavrsniRad.Models;
using ZavrsniRad.Models.Interfaces;
using ZavrsniRad.ViewModels;

namespace ZavrsniRad.Controllers
{
    [Authorize] 
    public class InventuraController : Controller
    {
        private readonly IArtiklRepository _artiklRepository;
        private readonly IInventuraRepository _inventuraRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public InventuraController(IArtiklRepository artiklRepository, IInventuraRepository inventuraRepository, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _artiklRepository = artiklRepository;
            _inventuraRepository = inventuraRepository;
            _context = context;
            _userManager = userManager;
        }


        [HttpGet]
        public async Task<IActionResult> SmartUnos()
        {
            var trenutniKorisnik = await _userManager.GetUserAsync(User);
            if (trenutniKorisnik == null) return Challenge();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");

            var vm = new SmartUnosViewModel();

            var artikliIzBaze = _artiklRepository.SviArtikli;

            if (!jeAdmin)
            {
                artikliIzBaze = artikliIzBaze.Where(a => a.IdentifikatorPoslovnice 
                == trenutniKorisnik.IdentifikatorPoslovnice);
            }

            foreach (var artikl in artikliIzBaze)
            {
                vm.Stavke.Add(new SmartUnosStavkaVM
                {
                    ArtiklId = artikl.Id,
                    Naziv = artikl.Naziv,
                    MjernaJedinica = artikl.MjernaJedinica,
                    TrenutnoStanje = artikl.TrenutnoStanje
                });
            }

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SmartUnos(SmartUnosViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var uneseneStavke = model.Stavke.Where(s => s.UnesenaKolicina.HasValue).ToList();

            if (!uneseneStavke.Any())
            {
                ModelState.AddModelError("", "Morate unijeti količinu za barem jedan artikl");
                return View(model);
            }

            var trenutniKorisnik = await _userManager.GetUserAsync(User);
            if (trenutniKorisnik == null) return Challenge();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");

            var prviArtiklIzBaze = _artiklRepository.DohvatiArtiklPoId(uneseneStavke.First().ArtiklId);


            string poslovnica = jeAdmin ? (prviArtiklIzBaze?.IdentifikatorPoslovnice ?? "Zadana Poslovnica") : trenutniKorisnik.IdentifikatorPoslovnice;

            var novaInventura = new Inventura
            {
                DatumStvaranja = DateTime.Now,
                Opis = "Inventura putem Smart Unosa",
                JeZavrsena = true,
                Stavke = new List<StavkaInventure>(),
                IdentifikatorPoslovnice = poslovnica,
                KorisnikId = trenutniKorisnik.Id 
            };

            foreach (var stavkaVm in uneseneStavke)
            {
                var artiklIzBaze = _artiklRepository.DohvatiArtiklPoId(stavkaVm.ArtiklId);

                if (artiklIzBaze != null)
                {
                    if (!jeAdmin && artiklIzBaze.IdentifikatorPoslovnice != trenutniKorisnik.IdentifikatorPoslovnice)
                    {
                        ModelState.AddModelError("", $"Nemate ovlasti za unos artikla '{artiklIzBaze.Naziv}' iz druge poslovnice.");
                        return View(model);
                    }

                    novaInventura.Stavke.Add(new StavkaInventure
                    {
                        ArtiklId = stavkaVm.ArtiklId,
                        OcekivanoStanje = stavkaVm.TrenutnoStanje,
                        StvarnoStanje = stavkaVm.UnesenaKolicina.Value
                    });

                    artiklIzBaze.TrenutnoStanje = stavkaVm.UnesenaKolicina.Value;
                }
            }

            _inventuraRepository.SpremiInventuru(novaInventura);

            return RedirectToAction("Popis", "Artikl");
        }
    }
}