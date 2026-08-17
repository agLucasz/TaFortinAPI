using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Workouts.Commands.CreateWorkout
{
    public class CreateWorkoutCommandHandler : IRequestHandler<CreateWorkoutCommand, WorkoutDto>
    {
        private readonly IWorkoutRepository _workoutRepository;
        private readonly IUserRepository _userRepository;

        public CreateWorkoutCommandHandler(IWorkoutRepository workoutRepository, IUserRepository userRepository)
        {
            _workoutRepository = workoutRepository;
            _userRepository = userRepository;
        }

        public async Task<WorkoutDto> Handle(CreateWorkoutCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);

            if (user == null)
                throw new NotFoundException(nameof(User), request.UserId);

            var workout = new Workout
            {
                UserId = request.UserId,
                Name = request.Name,
                Description = request.Description,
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

            await _workoutRepository.CreateAsync(workout, exercises, cancellationToken);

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
