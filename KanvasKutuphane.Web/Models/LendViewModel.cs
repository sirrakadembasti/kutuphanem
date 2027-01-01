using System.ComponentModel.DataAnnotations;

namespace KanvasKutuphane.Web.Models
{
    public class LendViewModel
    {
        [Required(ErrorMessage = "Üye seçin.")]
        [Display(Name = "Üye")]
        public int? MemberId { get; set; }

        [Required(ErrorMessage = "Kitap seçin.")]
        [Display(Name = "Kitap")]
        public int? BookId { get; set; }

        [Required(ErrorMessage = "Teslim tarihi gereklidir.")]
        [DataType(DataType.Date)]
        [Display(Name = "Teslim Tarihi")]
        public DateTime? DueDate { get; set; }
    }
}
