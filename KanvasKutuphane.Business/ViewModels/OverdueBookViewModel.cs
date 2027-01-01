using System;

namespace KanvasKutuphane.BLL.ViewModels
{
    public class OverdueBookViewModel
    {
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public DateTime DueDate { get; set; }
    }
}
