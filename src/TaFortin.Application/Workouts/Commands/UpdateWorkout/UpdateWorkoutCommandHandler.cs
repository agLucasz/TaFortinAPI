using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Workouts.Commands.UpdateWorkout
{
    public class UpdateWorkoutCommandHandler : IRequestHandler<UpdateWorkoutCommand, WorkoutDto>
    {
        private readonly IWorkoutRepository _workoutRepository;

        public UpdateWorkoutCommandHandler(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task<WorkoutDto> Handle(UpdateWorkoutCommand request, CancellationToken cancellationToken)
        {
            var existing = await _workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);

            if (existing is null)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            if (existing.Value.Workout.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            var workout = new Workout
            {
                WorkoutId = request.WorkoutId,
                UserId = request.UserId,
                Name = request.Name,
                Description = request.Description
            };

            var exercises = request.Exercises.Select(exerciseItem =>
            {
                var exercise = new WorkoutExercise
                {
                    ExerciseId = exerciseItem.ExerciseId,
                    Sequence = exerciseItem.Sequence
                };

                var sets = exerciseItem.Sets.Select(setItem => new WorkoutSet
                {
                    SetNumber = setItem.SetNumber,
                    Reps = setItem.Reps,
                    TargetWeight = setItem.TargetWeight,
                    RestDuration = setItem.RestDuration
                }).ToList();

                return (Exercise: exercise, Sets: (IReadOnlyList<WorkoutSet>)sets);
            }).ToList();

            var updated = await _workoutRepository.UpdateAsync(workout, exercises, cancellationToken);

            if (updated is null)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            return new WorkoutDto
            {
                WorkoutId = updated.WorkoutId,
                Name = updated.Name,
                Description = updated.Description,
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
