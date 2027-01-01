using System;

namespace KanvasKutuphane.Web.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
        public string? Message { get; set; } // Hata mesajı için eklendi
    }
}
