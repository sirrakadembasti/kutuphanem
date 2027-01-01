using System;

namespace KanvasKutuphane.Business.ViewModels
{
    public class OverdueBookViewModel
    {
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public DateTime DueDate { get; set; }
        public int DaysOverdue => (DateTime.Now - DueDate).Days;
    }
}
