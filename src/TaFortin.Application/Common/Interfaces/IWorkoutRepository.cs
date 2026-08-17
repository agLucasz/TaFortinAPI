using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IWorkoutRepository
    {
        Task CreateAsync(Workout workout, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> exercises, CancellationToken cancellationToken = default);

        Task<Workout?> UpdateAsync(Workout workout, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> exercises, CancellationToken cancellationToken = default);

        Task InactivateAsync(int workoutId, CancellationToken cancellationToken = default);

        Task<(Workout Workout, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> Exercises)?> GetByIdAsync(int workoutId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<(Workout Workout, IReadOnlyList<(WorkoutExercise Exercise, IReadOnlyList<WorkoutSet> Sets)> Exercises)>> GetByUserAsync(
            int userId,
            int pageNumber = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default);
    }
}
