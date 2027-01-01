using System.ComponentModel.DataAnnotations;

namespace KanvasKutuphane.Entities.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık gereklidir.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla {1} karakter olabilir.")]
        public string Title { get; set; }

        [Display(Name = "Yazar")]
        [Required(ErrorMessage = "Yazar gereklidir.")]
        [StringLength(100, ErrorMessage = "Yazar en fazla {1} karakter olabilir.")]
        public string Author { get; set; }

        [Display(Name = "Tür")]
        [Required(ErrorMessage = "Tür gereklidir.")]
        [StringLength(50, ErrorMessage = "Tür en fazla {1} karakter olabilir.")]
        public string Genre { get; set; }

        /// <summary>Raftaki, yani ödünç verilebilir kopya sayısı.</summary>
        [Display(Name = "Stok")]
        [Range(0, 1000, ErrorMessage = "Stok {1} ile {2} arasında olmalıdır.")]
        public int Stock { get; set; }
    }
}
