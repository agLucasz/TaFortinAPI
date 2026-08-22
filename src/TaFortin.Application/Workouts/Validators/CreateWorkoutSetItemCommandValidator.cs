using FluentValidation;
using TaFortin.Application.Workouts.Commands.CreateWorkout;

namespace TaFortin.Application.Workouts.Validators
{
    public class CreateWorkoutSetItemCommandValidator : AbstractValidator<CreateWorkoutSetItemCommand>
    {
        public CreateWorkoutSetItemCommandValidator()
        {
            RuleFor(x => x.SetNumber)
                .GreaterThan(0)
                .WithMessage("O número da série deve ser maior que zero.");

            RuleFor(x => x.Reps)
                .GreaterThan(0)
                .WithMessage("A quantidade de repetições deve ser maior que zero.");

            RuleFor(x => x.TargetWeight)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O peso alvo não pode ser negativo.");

            RuleFor(x => x.RestDuration)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O tempo de descanso não pode ser negativo.");
        }
    }
}
