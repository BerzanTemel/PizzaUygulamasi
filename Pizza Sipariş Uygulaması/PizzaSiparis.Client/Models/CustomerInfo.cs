using System.ComponentModel.DataAnnotations;

namespace PizzaSiparis.Client.Models
{
    public class CustomerInfo
    {
        [Required(ErrorMessage = "Ad Soyad gerekli.")]
        [StringLength(50)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email gerekli.")]
        [EmailAddress(ErrorMessage = "Geçerli bir email giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon gerekli.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres gerekli.")]
        public string Address { get; set; } = string.Empty;
    }
}
