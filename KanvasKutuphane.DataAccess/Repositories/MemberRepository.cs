using KanvasKutuphane.Entities.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace KanvasKutuphane.DataAccess
{
    public class MemberRepository : IMemberRepository
    {
        private readonly KanvasKutuphaneContext _context;

        public MemberRepository(KanvasKutuphaneContext context)
        {
            _context = context;
        }

        public Task<List<Member>> GetAllAsync() =>
            _context.Members.AsNoTracking().ToListAsync();

        public async Task<Member> GetByIdAsync(int id) => await _context.Members.FindAsync(id);

        public Task<Member> FindAsync(Expression<Func<Member, bool>> predicate) =>
            _context.Members.AsNoTracking().FirstOrDefaultAsync(predicate);

        public Task<int> CountAsync() => _context.Members.CountAsync();

        public Task<int> CountAsync(Expression<Func<Member, bool>> predicate) =>
            _context.Members.CountAsync(predicate);

        public void Add(Member member) => _context.Members.Add(member);

        public void Remove(Member member) => _context.Members.Remove(member);
    }
}
