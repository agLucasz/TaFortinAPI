using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;

namespace TaFortin.Application.Workouts.Queries.GetWorkoutsByUser
{
    public class GetWorkoutsByUserQueryHandler : IRequestHandler<GetWorkoutsByUserQuery, IEnumerable<WorkoutDto>>
    {
        private readonly IWorkoutRepository _workoutRepository;

        public GetWorkoutsByUserQueryHandler(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task<IEnumerable<WorkoutDto>> Handle(GetWorkoutsByUserQuery request, CancellationToken cancellationToken)
        {
            var workouts = await _workoutRepository.GetByUserAsync(
                request.UserId,
                request.PageNumber,
                request.PageSize,
                cancellationToken);

            return workouts.Select(item => new WorkoutDto
            {
                WorkoutId = item.Workout.WorkoutId,
                Name = item.Workout.Name,
                Description = item.Workout.Description,
                Exercises = item.Exercises.Select(exerciseItem => new WorkoutExerciseDto
                {
                    WorkoutExerciseId = exerciseItem.Exercise.WorkoutExerciseId,
                    ExerciseId = exerciseItem.Exercise.ExerciseId,
                    Sequence = exerciseItem.Exercise.Sequence,
                    Sets = exerciseItem.Sets.Select(set => new WorkoutSetDto
                    {
                        WorkoutSetId = set.WorkoutSetId,
                        SetNumber = set.SetNumber,
                        Reps = set.Reps,
                        TargetWeight = set.TargetWeight,
                        RestDuration = set.RestDuration
                    }).ToList()
                }).ToList()
            });
        }
    }
}
