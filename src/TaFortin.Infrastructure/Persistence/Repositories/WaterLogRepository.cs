using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class WaterLogRepository : IWaterLogRepository
    {
        private readonly ApplicationDbContext _context;

        public WaterLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(WaterLog waterLog, CancellationToken cancellationToken = default)
        {
            await _context.WaterLogs.AddAsync(waterLog, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public Task<WaterLog?> GetByIdAsync(int waterLogId, CancellationToken cancellationToken = default)
        {
            return _context.WaterLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.WaterLogId == waterLogId, cancellationToken);
        }

        public async Task DeleteAsync(int waterLogId, CancellationToken cancellationToken = default)
        {
            var waterLog = await _context.WaterLogs.FirstOrDefaultAsync(w => w.WaterLogId == waterLogId, cancellationToken);

            if (waterLog is null)
            {
                return;
            }

            _context.WaterLogs.Remove(waterLog);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<WaterLog>> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default)
        {
            return await _context.WaterLogs
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.Date == date)
                .OrderBy(w => w.WaterLogId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<WaterLog>> GetByUserAndPeriodAsync(int userId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default)
        {
            return await _context.WaterLogs
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.Date >= from && w.Date <= to)
                .OrderBy(w => w.WaterLogId)
                .ToListAsync(cancellationToken);
        }
    }
}
