using System.ComponentModel.DataAnnotations;

namespace ZavrsniRad.Models
{
    public class StavkaInventure
    {
        [Key]
        public int Id { get; set; }

        public int InventuraId { get; set; }
        public virtual Inventura Inventura { get; set; }

        public int ArtiklId { get; set; }
        public virtual Artikl Artikl { get; set; }

        public decimal OcekivanoStanje { get; set; }

        public decimal? StvarnoStanje { get; set; }   

        public decimal Razlika => StvarnoStanje.HasValue ? StvarnoStanje.Value - OcekivanoStanje : 0;

        public bool JePreskoceno => !StvarnoStanje.HasValue;

    }
}
