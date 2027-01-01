using System;

namespace KanvasKutuphane.Business.ViewModels
{
    public class BorrowHistoryViewModel
    {
        public string BookTitle { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsReturned { get; set; }
    }
}
