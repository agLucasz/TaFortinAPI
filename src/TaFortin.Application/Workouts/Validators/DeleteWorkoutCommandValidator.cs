using FluentValidation;
using TaFortin.Application.Workouts.Commands.DeleteWorkout;

namespace TaFortin.Application.Workouts.Validators
{
    public class DeleteWorkoutCommandValidator : AbstractValidator<DeleteWorkoutCommand>
    {
        public DeleteWorkoutCommandValidator()
        {
            RuleFor(x => x.WorkoutId)
                .GreaterThan(0)
                .WithMessage("O treino informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");
        }
    }
}
