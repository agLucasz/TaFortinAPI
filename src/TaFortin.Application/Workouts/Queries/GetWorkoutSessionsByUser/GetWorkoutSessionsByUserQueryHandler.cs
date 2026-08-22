using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutSessionsByUser
{
    public class GetWorkoutSessionsByUserQueryHandler : IRequestHandler<GetWorkoutSessionsByUserQuery, IEnumerable<WorkoutSessionDto>>
    {
        private readonly IWorkoutSessionRepository _workoutSessionRepository;

        public GetWorkoutSessionsByUserQueryHandler(IWorkoutSessionRepository workoutSessionRepository)
        {
            _workoutSessionRepository = workoutSessionRepository;
        }

        public async Task<IEnumerable<WorkoutSessionDto>> Handle(GetWorkoutSessionsByUserQuery request, CancellationToken cancellationToken)
        {
            var sessions = await _workoutSessionRepository.GetByUserAsync(request.UserId, cancellationToken);

            return sessions.Select(item => new WorkoutSessionDto
            {
                WorkoutSessionId = item.Session.WorkoutSessionId,
                WorkoutId = item.Session.WorkoutId,
                StartedAt = item.Session.StartedAt,
                FinishedAt = item.Session.FinishedAt,
                Status = item.Session.Status,
                Exercises = item.Exercises.Select(exerciseItem => new WorkoutSessionExerciseDto
                {
                    WorkoutSessionExerciseId = exerciseItem.Exercise.WorkoutSessionExerciseId,
                    ExerciseId = exerciseItem.Exercise.ExerciseId,
                    Sequence = exerciseItem.Exercise.Sequence,
                    Sets = exerciseItem.Sets.Select(set => new WorkoutSessionSetDto
                    {
                        WorkoutSessionSetId = set.WorkoutSessionSetId,
                        SetNumber = set.SetNumber,
                        ActualReps = set.ActualReps,
                        ActualWeight = set.ActualWeight
                    }).ToList()
                }).ToList()
            });
        }
    }
}
