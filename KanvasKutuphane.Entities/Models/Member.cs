using System;
using System.ComponentModel.DataAnnotations;

namespace KanvasKutuphane.Entities.Models
{
    public class Member
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        public DateTime JoinDate { get; set; }
        public bool IsActive { get; set; }

        /// <summary>Üyenin siteye giriş yaptığı hesap. Bağlantıyı personel kurar.</summary>
        public string AppUserId { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        // Eski sürüm katılım tarihini kaydetmiyordu; o kayıtlarda tarih boştur.
        public string JoinDateText => JoinDate == default ? "Bilinmiyor" : JoinDate.ToString("dd.MM.yyyy");
    }
}
