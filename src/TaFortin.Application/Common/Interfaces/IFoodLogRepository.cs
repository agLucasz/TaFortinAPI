using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IFoodLogRepository
    {
        Task AddRangeAsync(IReadOnlyList<FoodLog> foodLogs, CancellationToken cancellationToken = default);

        Task<FoodLog?> GetByIdAsync(int foodLogId, CancellationToken cancellationToken = default);

        /// <summary>Altera quantidade e refeição do registro.</summary>
        Task<FoodLog?> UpdateAsync(FoodLog foodLog, CancellationToken cancellationToken = default);

        Task DeleteAsync(int foodLogId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<FoodLog>> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default);

        /// <summary>Registros de <paramref name="from"/> a <paramref name="to"/>, inclusive.</summary>
        Task<IReadOnlyList<FoodLog>> GetByUserAndPeriodAsync(int userId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    }
}
