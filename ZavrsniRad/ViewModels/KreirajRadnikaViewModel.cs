using System.ComponentModel.DataAnnotations;

namespace ZavrsniRad.ViewModels
{
    public class KreirajRadnikaViewModel
    {
        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Nevaljana email adresa")]
        [Display(Name = "E-mail radnika")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Lozinka je obavezna")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Lozinka { get; set; }

        [Required(ErrorMessage = "Morate unijeti ili odabrati poslovnicu")]
        [Display(Name = "Dodijeljena Poslovnica")]
        public string IdentifikatorPoslovnice { get; set; }
    }
}
