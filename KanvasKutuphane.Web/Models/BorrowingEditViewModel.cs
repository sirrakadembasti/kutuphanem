using System.ComponentModel.DataAnnotations;

namespace KanvasKutuphane.Web.Models
{
    public class BorrowingEditViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Alış tarihi gereklidir.")]
        [DataType(DataType.Date)]
        [Display(Name = "Alış Tarihi")]
        public DateTime? BorrowDate { get; set; }

        [Required(ErrorMessage = "Teslim tarihi gereklidir.")]
        [DataType(DataType.Date)]
        [Display(Name = "Teslim Tarihi")]
        public DateTime? DueDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "İade Tarihi")]
        public DateTime? ReturnDate { get; set; }
    }
}
