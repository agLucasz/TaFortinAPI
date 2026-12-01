using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IWaterLogRepository
    {
        Task AddAsync(WaterLog waterLog, CancellationToken cancellationToken = default);

        Task<WaterLog?> GetByIdAsync(int waterLogId, CancellationToken cancellationToken = default);

        Task DeleteAsync(int waterLogId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<WaterLog>> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default);

        /// <summary>Registros de <paramref name="from"/> a <paramref name="to"/>, inclusive.</summary>
        Task<IReadOnlyList<WaterLog>> GetByUserAndPeriodAsync(int userId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    }
}
