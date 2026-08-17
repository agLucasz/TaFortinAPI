using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IWorkoutSessionRepository
    {
        Task<WorkoutSession> CreateAsync(
            WorkoutSession session,
            IReadOnlyList<WorkoutSessionExercise> exercises,
            CancellationToken cancellationToken = default);

        Task<WorkoutSessionSet> AddSetAsync(
            WorkoutSessionSet set,
            CancellationToken cancellationToken = default);

        Task<WorkoutSession?> FinishAsync(
            int workoutSessionId,
            CancellationToken cancellationToken = default);

        Task<(WorkoutSession Session, IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)> Exercises)?> GetByIdAsync(
            int workoutSessionId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<(WorkoutSession Session, IReadOnlyList<(WorkoutSessionExercise Exercise, IReadOnlyList<WorkoutSessionSet> Sets)> Exercises)>> GetByUserAsync(
            int userId,
            CancellationToken cancellationToken = default);
    }
}
