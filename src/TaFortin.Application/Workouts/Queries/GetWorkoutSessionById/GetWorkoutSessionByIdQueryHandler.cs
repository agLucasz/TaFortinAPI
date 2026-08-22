using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutSessionById
{
    public class GetWorkoutSessionByIdQueryHandler : IRequestHandler<GetWorkoutSessionByIdQuery, WorkoutSessionDto>
    {
        private readonly IWorkoutSessionRepository _workoutSessionRepository;

        public GetWorkoutSessionByIdQueryHandler(IWorkoutSessionRepository workoutSessionRepository)
        {
            _workoutSessionRepository = workoutSessionRepository;
        }

        public async Task<WorkoutSessionDto> Handle(GetWorkoutSessionByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _workoutSessionRepository.GetByIdAsync(request.WorkoutSessionId, cancellationToken);

            if (result is null)
            {
                throw new NotFoundException(nameof(WorkoutSession), request.WorkoutSessionId);
            }

            var (session, exercises) = result.Value;

            if (session.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(WorkoutSession), request.WorkoutSessionId);
            }

            return new WorkoutSessionDto
            {
                WorkoutSessionId = session.WorkoutSessionId,
                WorkoutId = session.WorkoutId,
                StartedAt = session.StartedAt,
                FinishedAt = session.FinishedAt,
                Status = session.Status,
                Exercises = exercises.Select(item => new WorkoutSessionExerciseDto
                {
                    WorkoutSessionExerciseId = item.Exercise.WorkoutSessionExerciseId,
                    ExerciseId = item.Exercise.ExerciseId,
                    Sequence = item.Exercise.Sequence,
                    Sets = item.Sets.Select(set => new WorkoutSessionSetDto
                    {
                        WorkoutSessionSetId = set.WorkoutSessionSetId,
                        SetNumber = set.SetNumber,
                        ActualReps = set.ActualReps,
                        ActualWeight = set.ActualWeight
                    }).ToList()
                }).ToList()
            };
        }
    }
}
