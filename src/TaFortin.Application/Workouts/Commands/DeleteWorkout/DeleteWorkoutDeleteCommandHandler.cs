using MediatR;
using TaFortin.Application.Common.Exceptions;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Domain.Entities;

namespace TaFortin.Application.Workouts.Commands.DeleteWorkout
{
    public class DeleteWorkoutDeleteCommandHandler : IRequestHandler<DeleteWorkoutCommand>
    {
        private readonly IWorkoutRepository _workoutRepository;
        public DeleteWorkoutDeleteCommandHandler(IWorkoutRepository workoutRepository)
        {
            _workoutRepository = workoutRepository;
        }

        public async Task Handle(DeleteWorkoutCommand request, CancellationToken cancellationToken)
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

            await _workoutRepository.InactivateAsync(request.WorkoutId, cancellationToken);
        }
    }
}
