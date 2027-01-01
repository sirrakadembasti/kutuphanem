using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using KanvasKutuphane.DataAccess;
using KanvasKutuphane.Entities;
using KanvasKutuphane.Entities.Models;

namespace KanvasKutuphane.Business.Services
{
    public class MemberManager : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberManager(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<List<Member>> GetAllAsync() => _unitOfWork.MemberRepository.GetAllAsync();

        public Task<Member> GetByIdAsync(int id) => _unitOfWork.MemberRepository.GetByIdAsync(id);

        public Task<Member> GetByAppUserIdAsync(string appUserId) =>
            _unitOfWork.MemberRepository.FindAsync(m => m.AppUserId == appUserId);

        public Task<int> GetTotalMemberCountAsync() => _unitOfWork.MemberRepository.CountAsync();

        public Task<int> GetActiveMemberCountAsync() => _unitOfWork.MemberRepository.CountAsync(m => m.IsActive);

        public async Task AddAsync(Member member)
        {
            await EnsureEmailIsFreeAsync(member.Email, 0);
            await EnsureAccountIsFreeAsync(member.AppUserId, 0);

            _unitOfWork.MemberRepository.Add(new Member
            {
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                Phone = member.Phone,
                IsActive = member.IsActive,
                AppUserId = member.AppUserId,
                JoinDate = member.JoinDate == default ? DateTime.Today : member.JoinDate
            });
            await _unitOfWork.SaveAsync();
        }

        public async Task UpdateAsync(Member member)
        {
            var existing = await GetExistingAsync(member.Id);

            // Eski kayıtlarda yinelenen e-postalar olabilir; yalnızca e-posta değişince denetle.
            if (!string.Equals(existing.Email, member.Email, StringComparison.OrdinalIgnoreCase))
                await EnsureEmailIsFreeAsync(member.Email, member.Id);
            await EnsureAccountIsFreeAsync(member.AppUserId, member.Id);

            existing.FirstName = member.FirstName;
            existing.LastName = member.LastName;
            existing.Email = member.Email;
            existing.Phone = member.Phone;
            existing.IsActive = member.IsActive;
            existing.AppUserId = member.AppUserId;
            if (member.JoinDate != default)
                existing.JoinDate = member.JoinDate;
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var member = await GetExistingAsync(id);
            if (await _unitOfWork.BorrowingRepository.CountAsync(b => b.MemberId == id) > 0)
                throw new BusinessRuleException("Bu üyenin ödünç kayıtları var, silinemez. Bunun yerine üyeyi pasif yapabilirsiniz.");

            _unitOfWork.MemberRepository.Remove(member);
            await _unitOfWork.SaveAsync();
        }

        private async Task<Member> GetExistingAsync(int id) =>
            await _unitOfWork.MemberRepository.GetByIdAsync(id)
            ?? throw new BusinessRuleException("Üye bulunamadı.");

        private async Task EnsureEmailIsFreeAsync(string email, int memberId)
        {
            var normalized = email.ToLowerInvariant();
            if (await _unitOfWork.MemberRepository.CountAsync(m => m.Id != memberId && m.Email.ToLower() == normalized) > 0)
                throw new BusinessRuleException("Bu e-posta adresiyle kayıtlı başka bir üye var.");
        }

        private async Task EnsureAccountIsFreeAsync(string appUserId, int memberId)
        {
            if (appUserId != null &&
                await _unitOfWork.MemberRepository.CountAsync(m => m.Id != memberId && m.AppUserId == appUserId) > 0)
                throw new BusinessRuleException("Bu kullanıcı hesabı başka bir üyeye bağlı.");
        }
    }
}
