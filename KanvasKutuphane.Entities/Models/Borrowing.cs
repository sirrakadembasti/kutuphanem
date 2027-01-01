using System;

namespace KanvasKutuphane.Entities.Models
{
    public class Borrowing
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public bool IsReturned => ReturnDate.HasValue;

        // Kitap, teslim gününün sonuna kadar gecikmiş sayılmaz.
        public bool IsOverdue => !IsReturned && DueDate.Date < DateTime.Today;

        public int DaysLate => IsOverdue ? (DateTime.Today - DueDate.Date).Days : 0;

        public string StatusText => this switch
        {
            { IsReturned: true } => "İade Edildi",
            { DaysLate: > 30 } => "Kritik Gecikme",
            { DaysLate: > 14 } => "Acil Gecikme",
            { DaysLate: > 0 } => "Gecikmiş",
            _ => "Aktif"
        };
    }
}
