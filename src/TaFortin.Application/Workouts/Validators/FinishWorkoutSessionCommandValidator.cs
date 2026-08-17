using FluentValidation;
using TaFortin.Application.Workouts.Commands.FinishWorkoutSession;

namespace TaFortin.Application.Workouts.Validators
{
    public class FinishWorkoutSessionCommandValidator : AbstractValidator<FinishWorkoutSessionCommand>
    {
        public FinishWorkoutSessionCommandValidator()
        {
            RuleFor(x => x.WorkoutSessionId)
                .GreaterThan(0)
                .WithMessage("A sessão de treino informada é inválida.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");
        }
    }
}
