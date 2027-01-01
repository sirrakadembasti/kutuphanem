using System;

namespace KanvasKutuphane.Entities
{
    /// <summary>Kullanıcıya olduğu gibi gösterilebilecek iş kuralı ihlali.</summary>
    public class BusinessRuleException : Exception
    {
        public BusinessRuleException(string message) : base(message)
        {
        }
    }
}
