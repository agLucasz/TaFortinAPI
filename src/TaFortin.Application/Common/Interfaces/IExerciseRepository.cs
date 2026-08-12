using System.Collections;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IExerciseRepository
    {
        Task<Exercise?> GetByExternalIdAsync(string externalId, ExerciseSource source, CancellationToken cancellationToken = default);
        Task<IEnumerable<Exercise>> GetAllAsync(MuscleGroup? group = null, CancellationToken cancellationToken = default);
        Task AddAsync(Exercise exercise, CancellationToken cancellationToken = default);
        Task UpdateAsync(Exercise exercise, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
