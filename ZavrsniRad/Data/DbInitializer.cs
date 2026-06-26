using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Threading.Tasks;
using ZavrsniRad.Models;
using ZavrsniRad.Models.Enums;


namespace ZavrsniRad.Data
{
    public static class DbInitializer
    {
        public static async Task Seed(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }


            if (await userManager.FindByEmailAsync("admin@admin.com") == null)
            {
                var administrator = new ApplicationUser
                {
                    UserName = "admin@admin.com",
                    Email = "admin@admin.com",
                    EmailConfirmed = true,
                    IdentifikatorPoslovnice = "Uprava"
                };

                var rezultat = await userManager.CreateAsync(administrator, "admin");

                if (rezultat.Succeeded)
                {
                    await userManager.AddToRoleAsync(administrator, "Admin");
                }
            }


            if (!context.Artikli.Any())
            {
                context.Artikli.AddRange(
                    new Artikl
                    {
                        Naziv = "Pelinkovac 1L",
                        MjernaJedinica = TipMjerneJedinice.l,
                        TrenutnoStanje = 5,
                        IdentifikatorPoslovnice = "100",
                        Kategorija = KategorijaArtikla.Pice
                    },
                    new Artikl
                    {
                        Naziv = "Coca Cola 0.25",
                        MjernaJedinica = TipMjerneJedinice.kom,
                        TrenutnoStanje = 24,
                        IdentifikatorPoslovnice = "100",
                        Kategorija = KategorijaArtikla.Pice
                    },
                    new Artikl
                    {
                        Naziv = "Franck Kava 0.25",
                        MjernaJedinica = TipMjerneJedinice.kg,
                        TrenutnoStanje = 2.5m,
                        IdentifikatorPoslovnice = "100",
                        Kategorija = KategorijaArtikla.Pice
                    },
                    new Artikl
                    {
                        Naziv = "Čips Lays 150g",
                        MjernaJedinica = TipMjerneJedinice.kom,
                        TrenutnoStanje = 50,
                        IdentifikatorPoslovnice = "200",
                        Kategorija = KategorijaArtikla.Grickalice
                    },
                    new Artikl
                    {
                        Naziv = "Banana",
                        MjernaJedinica = TipMjerneJedinice.kg,
                        TrenutnoStanje = 15.8m,
                        IdentifikatorPoslovnice = "200",
                        Kategorija = KategorijaArtikla.VIP
                    },
                    new Artikl
                    {
                        Naziv = "Slušalice Logitech G432",
                        MjernaJedinica = TipMjerneJedinice.kom,
                        TrenutnoStanje = 4,
                        IdentifikatorPoslovnice = "200",
                        Kategorija = KategorijaArtikla.Tehnika
                    }
                );
                await context.SaveChangesAsync();
            }


            if (!context.Transakcije.Any())
            {

                var sviArtikli = context.Artikli.ToList();

                if (sviArtikli.Count > 0)
                {
                    var random = new Random();
                    var tipoviTransakcija = new[] { TipTransakcije.Ulaz, TipTransakcije.Izlaz };

                    for (int i = 0; i < 30; i++)
                    {
                        var odabraniArtikl = sviArtikli[random.Next(sviArtikli.Count)];

                        int daniUnazad = random.Next(0, 7);
                        var lažniDatum = DateTime.Now.AddDays(-daniUnazad).AddHours(random.Next(-5, 5));

                        context.Transakcije.Add(new Transakcija
                        {
                            ArtiklId = odabraniArtikl.Id,
                            Kolicina = random.Next(1, 10), 
                            Tip = tipoviTransakcija[random.Next(tipoviTransakcija.Length)],
                            Napomena = "Početno stanje (Sustav)",
                            Datum = lažniDatum,
                            IdentifikatorPoslovnice = odabraniArtikl.IdentifikatorPoslovnice,
                            KorisnikId = "Sustav"
                        });
                    }
                    await context.SaveChangesAsync();
                }
            }

        }
    }
}