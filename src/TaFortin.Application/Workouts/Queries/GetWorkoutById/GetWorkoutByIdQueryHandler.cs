using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutById
{
    public class GetWorkoutByIdQueryHandler : IRequestHandler<GetWorkoutByIdQuery, WorkoutDto>
    {
        private readonly IWorkoutRepository _workoutRepository;

        public GetWorkoutByIdQueryHandler(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task<WorkoutDto> Handle(GetWorkoutByIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);

            if (result is null)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            var (workout, exercises) = result.Value;

            if (workout.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            return new WorkoutDto
            {
                WorkoutId = workout.WorkoutId,
                Name = workout.Name,
                Description = workout.Description,
                Exercises = exercises.Select(item => new WorkoutExerciseDto
                {
                    WorkoutExerciseId = item.Exercise.WorkoutExerciseId,
                    ExerciseId = item.Exercise.ExerciseId,
                    Sequence = item.Exercise.Sequence,
                    Sets = item.Sets.Select(set => new WorkoutSetDto
                    {
                        WorkoutSetId = set.WorkoutSetId,
                        SetNumber = set.SetNumber,
                        Reps = set.Reps,
                        TargetWeight = set.TargetWeight,
                        RestDuration = set.RestDuration
                    }).ToList()
                }).ToList()
            };
        }
    }
}
