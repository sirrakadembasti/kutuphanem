using Microsoft.AspNetCore.Identity;

namespace KanvasKutuphane.Web
{
    public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            Error(nameof(DefaultError), "Beklenmeyen bir hata oluştu.");

        public override IdentityError ConcurrencyFailure() =>
            Error(nameof(ConcurrencyFailure), "Kayıt bu sırada değişti. Lütfen tekrar deneyin.");

        public override IdentityError PasswordMismatch() =>
            Error(nameof(PasswordMismatch), "Mevcut şifre yanlış.");

        public override IdentityError InvalidEmail(string? email) =>
            Error(nameof(InvalidEmail), "Geçerli bir e-posta adresi girin.");

        public override IdentityError InvalidUserName(string? userName) =>
            Error(nameof(InvalidUserName), "E-posta adresi yalnızca İngilizce harf, rakam ve -._@+ karakterlerini içerebilir.");

        // Kullanıcı adı e-postanın aynısıdır; ikisi için tek mesaj yeterli.
        public override IdentityError DuplicateUserName(string userName) => DuplicateEmail(userName);

        public override IdentityError DuplicateEmail(string email) =>
            Error(nameof(DuplicateEmail), "Bu e-posta adresi zaten kullanılıyor.");

        public override IdentityError PasswordTooShort(int length) =>
            Error(nameof(PasswordTooShort), $"Şifre en az {length} karakter olmalıdır.");

        public override IdentityError PasswordRequiresDigit() =>
            Error(nameof(PasswordRequiresDigit), "Şifre en az bir rakam içermelidir.");

        public override IdentityError PasswordRequiresLower() =>
            Error(nameof(PasswordRequiresLower), "Şifre en az bir küçük harf (a-z) içermelidir.");

        public override IdentityError PasswordRequiresUpper() =>
            Error(nameof(PasswordRequiresUpper), "Şifre en az bir büyük harf (A-Z) içermelidir.");

        private static IdentityError Error(string code, string description) =>
            new() { Code = code, Description = description };
    }
}
