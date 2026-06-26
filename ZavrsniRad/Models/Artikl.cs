using System.ComponentModel.DataAnnotations;
using ZavrsniRad.Models.Enums;

namespace ZavrsniRad.Models
{
    public class Artikl
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv artikla je obavezan")]
        [StringLength(100)]
        public string? Naziv { get; set; }

        public TipMjerneJedinice MjernaJedinica { get; set; }

        [Range(0, 1000000)]
        public decimal TrenutnoStanje { get; set; }

        [Required]
        public string? IdentifikatorPoslovnice { get; set; }

        [Required(ErrorMessage = "Morate odabrati kategoriju artikla")]
        public KategorijaArtikla Kategorija { get; set; }
    }
}
