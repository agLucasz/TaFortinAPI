using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class WorkoutSessionRepository : IWorkoutSessionRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkoutSessionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<WorkoutSession> CreateAsync(
            WorkoutSession session,
            IReadOnlyList<WorkoutSessionExercise> exercises,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.WorkoutSessions.AddAsync(session, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var exercise in exercises)
            {
                exercise.WorkoutSessionId = session.WorkoutSessionId;
                await _context.WorkoutSessionExercises.AddAsync(exercise, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return session;
        }

        public async Task<WorkoutSessionSet> AddSetAsync(
            WorkoutSessionSet set,
            CancellationToken cancellationToken = default)
        {
            await _context.WorkoutSessionSets.AddAsync(set, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return set;
        }

        public async Task<WorkoutSession?> FinishAsync(
            int workoutSessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await _context.WorkoutSessions.FirstOrDefaultAsync(s => s.WorkoutSessionId == workoutSessionId, cancellationToken);

            if (session is null)
            {
                return null;
            }

            session.Status = WorkoutSessionStatus.Completed;
            session.FinishedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return session;
        }

        public async Task<(WorkoutSession Session, IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)> Exercises)?> GetByIdAsync(
            int workoutSessionId,
            CancellationToken cancellationToken = default)
        {
            var session = await _context.WorkoutSessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.WorkoutSessionId == workoutSessionId, cancellationToken);

            if (session is null)
            {
                return null;
            }

            var exerciseTrees = await LoadExerciseTreesAsync(new[] { session.WorkoutSessionId }, cancellationToken);
            var exercises = exerciseTrees.TryGetValue(session.WorkoutSessionId, out var found)
                ? found
                : (IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)>)Array.Empty<(WorkoutSessionExercise, IReadOnlyList<WorkoutSessionSet>)>();

            return (session, exercises);
        }

        public async Task<IReadOnlyList<(WorkoutSession Session, IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)> Exercises)>> GetByUserAsync(
            int userId,
            CancellationToken cancellationToken = default)
        {
            var sessions = await _context.WorkoutSessions
                .AsNoTracking()
                .Where(s => s.UserId == userId)
                .ToListAsync(cancellationToken);

            var exerciseTrees = await LoadExerciseTreesAsync(
                sessions.Select(s => s.WorkoutSessionId).ToList(),
                cancellationToken);

            return sessions
                .Select(session => (
                    Session: session,
                    Exercises: exerciseTrees.TryGetValue(session.WorkoutSessionId, out var found)
                        ? found
                        : (IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)>)Array.Empty<(WorkoutSessionExercise, IReadOnlyList<WorkoutSessionSet>)>()))
                .ToList();
        }

        private async Task<Dictionary<int, IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)>>> LoadExerciseTreesAsync(
            IReadOnlyList<int> sessionIds,
            CancellationToken cancellationToken)
        {
            var exercises = await _context.WorkoutSessionExercises
                .AsNoTracking()
                .Where(e => sessionIds.Contains(e.WorkoutSessionId))
                .ToListAsync(cancellationToken);

            var exerciseIds = exercises.Select(e => e.WorkoutSessionExerciseId).ToList();

            var sets = await _context.WorkoutSessionSets
                .AsNoTracking()
                .Where(s => exerciseIds.Contains(s.WorkoutSessionExerciseId))
                .ToListAsync(cancellationToken);

            var setsByExercise = sets
                .GroupBy(s => s.WorkoutSessionExerciseId)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<WorkoutSessionSet>)g.ToList());

            return exercises
                .GroupBy(e => e.WorkoutSessionId)
                .ToDictionary(
                    g => g.Key,
                    g => (IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)>)g
                        .Select(exercise => (
                            Exercise: exercise,
                            Sets: setsByExercise.TryGetValue(exercise.WorkoutSessionExerciseId, out var exerciseSets)
                                ? exerciseSets
                                : (IReadOnlyList<WorkoutSessionSet>)Array.Empty<WorkoutSessionSet>()))
                        .ToList());
        }
    }
}
