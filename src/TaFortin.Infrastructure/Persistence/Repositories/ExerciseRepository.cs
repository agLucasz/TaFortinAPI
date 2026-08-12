using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class ExerciseRepository : IExerciseRepository
    {
        private readonly ApplicationDbContext _context;

        public ExerciseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<Exercise?> GetByExternalIdAsync(string externalId, ExerciseSource source, CancellationToken cancellationToken = default)
        {
            return _context.Exercises.FirstOrDefaultAsync(
                e => e.ExternalId == externalId && e.Source == source,
                cancellationToken);
        }

        public async Task<IEnumerable<Exercise>> GetAllAsync(MuscleGroup? group = null, CancellationToken cancellationToken = default)
        {
            var query = _context.Exercises.Where(e => e.Active);

            if (group.HasValue)
            {
                query = query.Where(e => e.MuscleGroup == group.Value);
            }

            return await query.ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Exercise exercise, CancellationToken cancellationToken = default)
        {
            await _context.Exercises.AddAsync(exercise, cancellationToken);
        }

        public Task UpdateAsync(Exercise exercise, CancellationToken cancellationToken = default)
        {
            _context.Exercises.Update(exercise);
            return Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
