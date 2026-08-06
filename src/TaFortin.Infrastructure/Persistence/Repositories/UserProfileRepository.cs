using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        private readonly ApplicationDbContext _context;

        public UserProfileRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserProfile> CreateAsync(UserProfile userProfile, CancellationToken cancellationToken = default)
        {
            _context.UserProfiles.Add(userProfile);
            await _context.SaveChangesAsync(cancellationToken);
            return userProfile;
        }

        public async Task UpdateAsync(UserProfile userProfile, CancellationToken cancellationToken = default)
        {
            _context.UserProfiles.Update(userProfile);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var userProfile = await _context.UserProfiles.FindAsync([id], cancellationToken);
            if (userProfile is null)
            {
                return;
            }

            _context.UserProfiles.Remove(userProfile);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<UserProfile?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return _context.UserProfiles.FirstOrDefaultAsync(u => u.UserProfileId == id, cancellationToken);
        }

        public Task<UserProfile?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        {
            return _context.UserProfiles.FirstOrDefaultAsync(u => u.UserId == userId, cancellationToken);
        }

        public async Task<IEnumerable<UserProfile>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.UserProfiles.ToListAsync(cancellationToken);
        }

        public Task<UserProfile?> GetByPhoneNumberAsync(string phoneNumber, CancellationToken cancellationToken = default)
        {
            return _context.UserProfiles.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);
        }

        public Task<UserProfile?> GetByDocumentAsync(string document, CancellationToken cancellationToken = default)
        {
            return _context.UserProfiles.FirstOrDefaultAsync(u => u.Document == document, cancellationToken);
        }
    }
}
