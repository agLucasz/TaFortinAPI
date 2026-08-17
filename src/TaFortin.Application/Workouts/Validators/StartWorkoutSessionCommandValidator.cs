using FluentValidation;
using TaFortin.Application.Workouts.Commands.StartWorkoutSession;

namespace TaFortin.Application.Workouts.Validators
{
    public class StartWorkoutSessionCommandValidator : AbstractValidator<StartWorkoutSessionCommand>
    {
        public StartWorkoutSessionCommandValidator()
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
