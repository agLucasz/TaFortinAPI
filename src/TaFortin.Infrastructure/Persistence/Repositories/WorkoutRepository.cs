using Microsoft.EntityFrameworkCore;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Infrastructure.Persistence.Repositories
{
    public class WorkoutRepository : IWorkoutRepository
    {
        private readonly ApplicationDbContext _context;

        public WorkoutRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(
            Workout workout,
            IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> exercises,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.Workouts.AddAsync(workout, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var (exercise, _) in exercises)
            {
                exercise.WorkoutId = workout.WorkoutId;
                await _context.WorkoutExercises.AddAsync(exercise, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var (exercise, sets) in exercises)
            {
                foreach (var set in sets)
                {
                    set.WorkoutExerciseId = exercise.WorkoutExerciseId;
                    await _context.WorkoutSets.AddAsync(set, cancellationToken);
                }
            }
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<Workout?> UpdateAsync(
            Workout workout,
            IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> exercises,
            CancellationToken cancellationToken = default)
        {
            var existing = await _context.Workouts.FirstOrDefaultAsync(w => w.WorkoutId == workout.WorkoutId && w.Active, cancellationToken);

            if (existing is null)
            {
                return null;
            }

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            existing.Name = workout.Name;
            existing.Description = workout.Description;

            var oldExercises = await _context.WorkoutExercises
                .Where(e => e.WorkoutId == existing.WorkoutId)
                .ToListAsync(cancellationToken);

            var oldExerciseIds = oldExercises.Select(e => e.WorkoutExerciseId).ToList();

            var oldSets = await _context.WorkoutSets
                .Where(s => oldExerciseIds.Contains(s.WorkoutExerciseId))
                .ToListAsync(cancellationToken);

            _context.WorkoutSets.RemoveRange(oldSets);
            _context.WorkoutExercises.RemoveRange(oldExercises);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var (exercise, _) in exercises)
            {
                exercise.WorkoutId = existing.WorkoutId;
                await _context.WorkoutExercises.AddAsync(exercise, cancellationToken);
            }
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var (exercise, sets) in exercises)
            {
                foreach (var set in sets)
                {
                    set.WorkoutExerciseId = exercise.WorkoutExerciseId;
                    await _context.WorkoutSets.AddAsync(set, cancellationToken);
                }
            }
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return existing;
        }

        public async Task InactivateAsync(int workoutId, CancellationToken cancellationToken = default)
        {
            var workout = await _context.Workouts.FirstOrDefaultAsync(w => w.WorkoutId == workoutId, cancellationToken);

            if (workout is null)
            {
                return;
            }

            workout.Active = false;

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<(Workout Workout, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> Exercises)?> GetByIdAsync(
            int workoutId,
            CancellationToken cancellationToken = default)
        {
            var workout = await _context.Workouts
                .AsNoTracking()
                .FirstOrDefaultAsync(w => w.WorkoutId == workoutId && w.Active, cancellationToken);

            if (workout is null)
            {
                return null;
            }

            var exerciseTrees = await LoadExerciseTreesAsync(new[] { workout.WorkoutId }, cancellationToken);
            var exercises = exerciseTrees.TryGetValue(workout.WorkoutId, out var found)
                ? found
                : (IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)>)Array.Empty<(WorkoutExercise, IReadOnlyList<WorkoutSet>)>();

            return (workout, exercises);
        }

        public async Task<IReadOnlyList<(Workout Workout, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> Exercises)>> GetByUserAsync(
            int userId,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var workouts = await _context.Workouts
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.Active)
                .OrderByDescending(w => w.WorkoutId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var exerciseTrees = await LoadExerciseTreesAsync(
                workouts.Select(w => w.WorkoutId).ToList(),
                cancellationToken);

            return workouts
                .Select(workout => (
                    Workout: workout,
                    Exercises: exerciseTrees.TryGetValue(workout.WorkoutId, out var found)
                        ? found
                        : (IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)>)Array.Empty<(WorkoutExercise, IReadOnlyList<WorkoutSet>)>()))
                .ToList();
        }

        private async Task<Dictionary<int, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)>>> LoadExerciseTreesAsync(
            IReadOnlyList<int> workoutIds,
            CancellationToken cancellationToken)
        {
            var exercises = await _context.WorkoutExercises
                .AsNoTracking()
                .Where(e => workoutIds.Contains(e.WorkoutId))
                .ToListAsync(cancellationToken);

            var exerciseIds = exercises.Select(e => e.WorkoutExerciseId).ToList();

            var sets = await _context.WorkoutSets
                .AsNoTracking()
                .Where(s => exerciseIds.Contains(s.WorkoutExerciseId))
                .ToListAsync(cancellationToken);

            var setsByExercise = sets
                .GroupBy(s => s.WorkoutExerciseId)
                .ToDictionary(g => g.Key, g => (IReadOnlyList<WorkoutSet>)g.ToList());

            return exercises
                .GroupBy(e => e.WorkoutId)
                .ToDictionary(
                    g => g.Key,
                    g => (IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)>)g
                        .Select(exercise => (
                            Exercise: exercise,
                            Sets: setsByExercise.TryGetValue(exercise.WorkoutExerciseId, out var exerciseSets)
                                ? exerciseSets
                                : (IReadOnlyList<WorkoutSet>)Array.Empty<WorkoutSet>()))
                        .ToList());
        }


    }
}
