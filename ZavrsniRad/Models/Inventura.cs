using System.ComponentModel.DataAnnotations;

namespace ZavrsniRad.Models
{
    public class Inventura
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DatumStvaranja { get; set; } = DateTime.Now;

        public string? Opis { get; set; } 

        public bool JeZavrsena { get; set; } = false;

        [Required]
        public string IdentifikatorPoslovnice { get; set; }

        [Required]
        public string KorisnikId { get; set; }

        public virtual ICollection<StavkaInventure> Stavke { get; set; }
    }
}
