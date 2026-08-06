using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IUserProfileRepository
    {
        Task<UserProfile> CreateAsync(UserProfile userProfile, CancellationToken cancellationToken = default);
        Task UpdateAsync(UserProfile userProfile, CancellationToken cancellationToken = default);
        Task DeleteAsync(int id, CancellationToken cancellationToken = default);

        Task<UserProfile?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<UserProfile?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<UserProfile?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default);
        Task<UserProfile?> GetByDocumentAsync(string document, CancellationToken cancellationToken = default);
    }
}
