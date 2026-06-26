using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZavrsniRad.Models.Enums;

namespace ZavrsniRad.Models
{
    public class Transakcija
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ArtiklId { get; set; }

        [ForeignKey("ArtiklId")]
        public virtual Artikl Artikl { get; set; }

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Količina mora biti veća od nule.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Kolicina { get; set; }

        [Required]
        public DateTime Datum { get; set; } = DateTime.Now;

        [Required]
        public TipTransakcije Tip { get; set; }

        [Required]
        public string IdentifikatorPoslovnice { get; set; }

        [Required]
        public string KorisnikId { get; set; }

        public string? Napomena { get; set; }
    }
}
