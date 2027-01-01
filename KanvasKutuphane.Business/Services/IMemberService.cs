using System.Collections.Generic;
using KanvasKutuphane.Entities.Models;
using System.Threading.Tasks;

namespace KanvasKutuphane.Business.Services
{
    public interface IMemberService
    {
        Task<int> GetTotalMemberCountAsync();
        Task<int> GetActiveMemberCountAsync();
        Task<List<Member>> GetAllAsync();
        Task<Member> GetByIdAsync(int id);
        Task<Member> GetByAppUserIdAsync(string appUserId);
        Task AddAsync(Member member);
        Task UpdateAsync(Member member);
        Task DeleteAsync(int id);
    }
}
