using System;

namespace KanvasKutuphane.Entities.ViewModels
{
    public class LateReturnViewModel
    {
        public string MemberName { get; set; }
        public string BookTitle { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
