using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using ZavrsniRad.Data;
using ZavrsniRad.Models;

namespace ZavrsniRad.Controllers.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SearchController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("Pretrazi")]
        public async Task<IActionResult> Pretrazi(string searchQuery)
        {
          
            var trenutniKorisnik = await _userManager.GetUserAsync(User);

            if (trenutniKorisnik == null)
            {
                return Unauthorized("Korisnik nije prepoznat.");
            }

            var upitZaArtikle = _context.Artikli.AsQueryable();

            var jeAdmin = await _userManager.IsInRoleAsync(trenutniKorisnik, "Admin");

            if (!jeAdmin)
            {
                
                upitZaArtikle = upitZaArtikle.Where(a => a.IdentifikatorPoslovnice == trenutniKorisnik.IdentifikatorPoslovnice);
            }

            
            if (!string.IsNullOrEmpty(searchQuery))
            {
                upitZaArtikle = upitZaArtikle.Where(a => a.Naziv.Contains(searchQuery));
            }

            
            var rezultati = await upitZaArtikle.ToListAsync();

            return Ok(rezultati);
        }
    }
}