using System.ComponentModel.DataAnnotations;
using ZavrsniRad.Models.Enums;

namespace ZavrsniRad.ViewModels
{
    public class NovaTransakcijaViewModel
    {
        [Required(ErrorMessage = "Morate odabrati artikl.")]
        public int ArtiklId { get; set; }

        [Required(ErrorMessage = "Količina je obavezna.")]
        [Range(0.01, 100000, ErrorMessage = "Količina mora biti veća od nule.")]
        public decimal Kolicina { get; set; }

        [Required(ErrorMessage = "Morate odabrati tip transakcije.")]
        public TipTransakcije Tip { get; set; }

        public string? Napomena { get; set; }
    }
}
