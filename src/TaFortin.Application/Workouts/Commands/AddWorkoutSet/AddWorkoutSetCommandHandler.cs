using FluentValidation.Results;
using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Workouts.Commands.AddWorkoutSet
{
    public class AddWorkoutSetCommandHandler : IRequestHandler<AddWorkoutSetCommand, WorkoutSessionSetDto>
    {
        private readonly IWorkoutSessionRepository _workoutSessionRepository;

        public AddWorkoutSetCommandHandler(IWorkoutSessionRepository workoutSessionRepository)
        {
            _workoutSessionRepository = workoutSessionRepository;
        }

        public async Task<WorkoutSessionSetDto> Handle(AddWorkoutSetCommand request, CancellationToken cancellationToken)
        {
            var existing = await _workoutSessionRepository.GetByIdAsync(request.WorkoutSessionId, cancellationToken);

            if (existing is null)
            {
                throw new NotFoundException(nameof(WorkoutSession), request.WorkoutSessionId);
            }

            if (existing.Value.Session.UserId != request.UserId)
            {
                throw new NotFoundException(nameof(WorkoutSession), request.WorkoutSessionId);
            }

            if (existing.Value.Session.Status != WorkoutSessionStatus.InProgress)
            {
                throw new ValidationException(new[]
                {
                    new ValidationFailure(nameof(request.WorkoutSessionId), "A sessão de treino não está em andamento.")
                });
            }

            var exerciseExists = existing.Value.Exercises
                .Any(item => item.Exercise.WorkoutSessionExerciseId == request.WorkoutSessionExerciseId);

            if (!exerciseExists)
            {
                throw new NotFoundException(nameof(WorkoutSessionExercise), request.WorkoutSessionExerciseId);
            }

            var set = new WorkoutSessionSet
            {
                WorkoutSessionExerciseId = request.WorkoutSessionExerciseId,
                SetNumber = request.SetNumber,
                ActualReps = request.ActualReps,
                ActualWeight = request.ActualWeight
            };

            var created = await _workoutSessionRepository.AddSetAsync(set, cancellationToken);

            return new WorkoutSessionSetDto
            {
                WorkoutSessionSetId = created.WorkoutSessionSetId,
                SetNumber = created.SetNumber,
                ActualReps = created.ActualReps,
                ActualWeight = created.ActualWeight
            };
        }
    }
}
