using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using ZavrsniRad.Models;
using ZavrsniRad.ViewModels;

namespace ZavrsniRad.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RadniciController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RadniciController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {

            var sviKorisnici = await _userManager.Users.ToListAsync();
            return View(sviKorisnici);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(KreirajRadnikaViewModel model)
        {
            if (ModelState.IsValid)
            {
                var noviRadnik = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    EmailConfirmed = true, 
                    IdentifikatorPoslovnice = model.IdentifikatorPoslovnice
                };

                var rezultat = await _userManager.CreateAsync(noviRadnik, model.Lozinka);

                if (rezultat.Succeeded)
                {

                    return RedirectToAction(nameof(Index));
                }

                
                foreach (var greska in rezultat.Errors)
                {
                    ModelState.AddModelError(string.Empty, greska.Description);
                }
            }


            return View(model);
        }



        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();


            var radnik = await _userManager.FindByIdAsync(id);
            if (radnik == null) return NotFound();

            return View(radnik);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var radnik = await _userManager.FindByIdAsync(id);

            if (radnik != null)
            {

                var rezultat = await _userManager.DeleteAsync(radnik);
                if (!rezultat.Succeeded)
                {
                    
                    ModelState.AddModelError("", "Dogodila se greška prilikom brisanja radnika.");
                    return View(radnik);
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}