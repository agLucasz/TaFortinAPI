using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IFoodLogRepository
    {
        Task AddRangeAsync(IReadOnlyList<FoodLog> foodLogs, CancellationToken cancellationToken = default);

        Task<FoodLog?> GetByIdAsync(int foodLogId, CancellationToken cancellationToken = default);

        Task DeleteAsync(int foodLogId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<FoodLog>> GetByUserAndDateAsync(int userId, DateOnly date, CancellationToken cancellationToken = default);
    }
}
