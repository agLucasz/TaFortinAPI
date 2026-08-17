using FluentValidation.Results;
using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Workouts.DTOs;
using TaFortin.Domain.Entities;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.Workouts.Commands.FinishWorkoutSession
{
    public class FinishWorkoutSessionCommandHandler : IRequestHandler<FinishWorkoutSessionCommand, WorkoutSessionDto>
    {
        private readonly IWorkoutSessionRepository _workoutSessionRepository;

        public FinishWorkoutSessionCommandHandler(IWorkoutSessionRepository workoutSessionRepository)
        {
            _workoutSessionRepository = workoutSessionRepository;
        }

        public async Task<WorkoutSessionDto> Handle(FinishWorkoutSessionCommand request, CancellationToken cancellationToken)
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
                    new ValidationFailure(nameof(request.WorkoutSessionId), "A sessão de treino já foi finalizada.")
                });
            }

            var finished = await _workoutSessionRepository.FinishAsync(request.WorkoutSessionId, cancellationToken);

            if (finished is null)
            {
                throw new NotFoundException(nameof(WorkoutSession), request.WorkoutSessionId);
            }

            return new WorkoutSessionDto
            {
                WorkoutSessionId = finished.WorkoutSessionId,
                WorkoutId = finished.WorkoutId,
                StartedAt = finished.StartedAt,
                FinishedAt = finished.FinishedAt,
                Status = finished.Status,
                Exercises = existing.Value.Exercises.Select(item => new WorkoutSessionExerciseDto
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
