using System.ComponentModel.DataAnnotations;
using ZavrsniRad.Models.Enums;

namespace ZavrsniRad.ViewModels
{
    public class SmartUnosStavkaVM
    {
        public int ArtiklId { get; set; }
        public string Naziv { get; set; }
        public decimal TrenutnoStanje { get; set; }
        public TipMjerneJedinice MjernaJedinica { get; set; }

        [Required(ErrorMessage = "Morate unijeti količinu.")]
        [Range(0, 10000, ErrorMessage = "Količina ane može biti negativna niti veća od 10.000.")]
        public decimal? UnesenaKolicina { get; set; }
        }


    public class SmartUnosViewModel
    {
        public List<SmartUnosStavkaVM> Stavke { get; set; } = new List<SmartUnosStavkaVM>();
        public DateTime DatumInventure { get; set; } = DateTime.Now;
    }
}
