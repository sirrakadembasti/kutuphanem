using KanvasKutuphane.Entities.Models;
using KanvasKutuphane.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace KanvasKutuphane.DataAccess
{
    public class KanvasKutuphaneContext : IdentityDbContext<AppUser, IdentityRole, string>
    {
        public KanvasKutuphaneContext(DbContextOptions<KanvasKutuphaneContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Borrowing> Borrowings { get; set; }
        // Identity tabloları IdentityDbContext tarafından otomatik olarak eklenir.

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aynı anda yapılan iki ödünç/iade işlemi stoğu bozmasın diye eşzamanlılık denetimi.
            modelBuilder.Entity<Book>().Property(b => b.Stock).IsConcurrencyToken();
            modelBuilder.Entity<Borrowing>().Property(b => b.ReturnDate).IsConcurrencyToken();

            // Ödünç geçmişi olan kitap ya da üye silinemez.
            modelBuilder.Entity<Borrowing>().HasOne(b => b.Book).WithMany()
                .HasForeignKey(b => b.BookId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Borrowing>().HasOne(b => b.Member).WithMany()
                .HasForeignKey(b => b.MemberId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Member>().HasIndex(m => m.AppUserId).IsUnique();
            modelBuilder.Entity<Member>().HasOne<AppUser>().WithOne()
                .HasForeignKey<Member>(m => m.AppUserId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
