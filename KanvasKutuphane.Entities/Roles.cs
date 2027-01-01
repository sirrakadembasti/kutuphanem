namespace KanvasKutuphane.Entities
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Librarian = "Kütüphaneci";
        public const string Member = "Üye";

        /// <summary>Günlük kütüphane işlerini yapan roller.</summary>
        public const string Staff = Admin + "," + Librarian;

        public static readonly string[] All = { Admin, Librarian, Member };
    }
}
