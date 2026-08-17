using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Workouts.Commands.StartWorkoutSession
{
    public class StartWorkoutSessionCommandHandler : IRequestHandler<StartWorkoutSessionCommand, WorkoutSessionDto>
    {
        private readonly IWorkoutRepository _workoutRepository;
        private readonly IWorkoutSessionRepository _workoutSessionRepository;

        public StartWorkoutSessionCommandHandler(
            IWorkoutRepository workoutRepository,
            IWorkoutSessionRepository workoutSessionRepository)
        {
            _workoutRepository = workoutRepository;
            _workoutSessionRepository = workoutSessionRepository;
        }

        public async Task<WorkoutSessionDto> Handle(StartWorkoutSessionCommand request, CancellationToken cancellationToken)
        {
            var existingWorkout = await _workoutRepository.GetByIdAsync(request.WorkoutId, cancellationToken);

            if (existingWorkout is null)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            if (existingWorkout.Value.Workout.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(Workout), request.WorkoutId);
            }

            var session = new WorkoutSession
            {
                WorkoutId = request.WorkoutId,
                UserId = request.UserId,
                StartedAt = DateTime.UtcNow,
                Status = WorkoutSessionStatus.InProgress
            };

            var exercises = existingWorkout.Value.Exercises
                .Select(item => new WorkoutSessionExercise
                {
                    ExerciseId = item.Exercise.ExerciseId,
                    Sequence = item.Exercise.Sequence
                })
                .ToList();

            var created = await _workoutSessionRepository.CreateAsync(session, exercises, cancellationToken);

            return new WorkoutSessionDto
            {
                WorkoutSessionId = created.WorkoutSessionId,
                WorkoutId = created.WorkoutId,
                StartedAt = created.StartedAt,
                FinishedAt = created.FinishedAt,
                Status = created.Status,
                Exercises = exercises.Select(exercise => new WorkoutSessionExerciseDto
                {
                    WorkoutSessionExerciseId = exercise.WorkoutSessionExerciseId,
                    ExerciseId = exercise.ExerciseId,
                    Sequence = exercise.Sequence,
                    Sets = new List<WorkoutSessionSetDto>()
                }).ToList()
            };
        }
    }
}
