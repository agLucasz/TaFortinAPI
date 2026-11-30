using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class FoodLogRepository : IFoodLogRepository
    {
        private readonly ApplicationDbContext _context;

        public FoodLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(IReadOnlyList<FoodLog> foodLogs, CancellationToken cancellationToken = default)
        {
            await _context.FoodLogs.AddRangeAsync(foodLogs, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<FoodLog?> GetByIdAsync(int foodLogId, CancellationToken cancellationToken = default)
        {
            return _context.FoodLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FoodLogId == foodLogId, cancellationToken);
        }

        public async Task DeleteAsync(int foodLogId, CancellationToken cancellationToken = default)
        {
            var foodLog = await _context.FoodLogs.FirstOrDefaultAsync(f => f.FoodLogId == foodLogId, cancellationToken);

            if (foodLog is null)
            {
                return;
            }

            _context.FoodLogs.Remove(foodLog);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<FoodLog>> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default)
        {
            return await _context.FoodLogs
                .AsNoTracking()
                .Where(f => f.UserId == userId && f.Date == date)
                .OrderBy(f => f.FoodLogId)
                .ToListAsync(cancellationToken);
        }
    }
}
