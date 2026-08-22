using FluentValidation;
using TaFortin.Application.Workouts.Commands.AddWorkoutSet;

namespace TaFortin.Application.Workouts.Validators
{
    public class AddWorkoutSetCommandValidator : AbstractValidator<AddWorkoutSetCommand>
    {
        public AddWorkoutSetCommandValidator()
        {
            RuleFor(x => x.WorkoutSessionId)
                .GreaterThan(0)
                .WithMessage("A sessão de treino informada é inválida.");

            RuleFor(x => x.WorkoutSessionExerciseId)
                .GreaterThan(0)
                .WithMessage("O exercício da sessão informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.SetNumber)
                .GreaterThan(0)
                .WithMessage("O número da série deve ser maior que zero.");

            RuleFor(x => x.ActualReps)
                .GreaterThan(0)
                .WithMessage("A quantidade de repetições deve ser maior que zero.");

            RuleFor(x => x.ActualWeight)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O peso não pode ser negativo.");
        }
    }
}
