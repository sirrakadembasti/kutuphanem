using KanvasKutuphane.Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public interface IMemberRepository
    {
        Task<List<Member>> GetAllAsync();
        Task<Member> GetByIdAsync(int id);
        Task<Member> FindAsync(Expression<Func<Member, bool>> predicate);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<Member, bool>> predicate);
        void Add(Member member);
        void Remove(Member member);
    }
}
