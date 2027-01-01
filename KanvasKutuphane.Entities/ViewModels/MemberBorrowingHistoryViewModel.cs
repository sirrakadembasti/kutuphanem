using System;

namespace KanvasKutuphane.Entities.ViewModels
{
    public class MemberBorrowingHistoryViewModel
    {
        public string BookTitle { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}

