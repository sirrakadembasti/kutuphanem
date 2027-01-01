namespace KanvasKutuphane.Web.Models
{
    public static class PasswordRules
    {
        public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).{6,}$";
        public const string Message = "Şifre en az 6 karakter olmalı; en az bir büyük harf, bir küçük harf ve bir rakam içermelidir.";
    }
}
