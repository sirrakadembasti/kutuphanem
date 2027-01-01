using System.ComponentModel.DataAnnotations;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Web.Models
{
    public class MemberFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad gereklidir.")]
        [StringLength(50, ErrorMessage = "Ad en fazla {1} karakter olabilir.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad gereklidir.")]
        [StringLength(50, ErrorMessage = "Soyad en fazla {1} karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi gereklidir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta Adresi")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        [Display(Name = "Telefon Numarası")]
        public string? Phone { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Katılım Tarihi")]
        public DateTime? JoinDate { get; set; }

        [Display(Name = "Aktif üye")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Bağlı Kullanıcı Hesabı")]
        public string? AppUserId { get; set; }

        public static MemberFormViewModel From(Member member) => new()
        {
            Id = member.Id,
            FirstName = member.FirstName,
            LastName = member.LastName,
            Email = member.Email,
            Phone = member.Phone,
            JoinDate = member.JoinDate == default ? null : member.JoinDate,
            IsActive = member.IsActive,
            AppUserId = member.AppUserId
        };

        public Member ToMember() => new()
        {
            Id = Id,
            FirstName = FirstName,
            LastName = LastName,
            Email = Email,
            Phone = Phone,
            JoinDate = JoinDate ?? default,
            IsActive = IsActive,
            AppUserId = AppUserId
        };
    }
}
