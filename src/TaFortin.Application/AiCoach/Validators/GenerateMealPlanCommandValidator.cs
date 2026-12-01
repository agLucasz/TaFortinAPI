using FluentValidation;
using TaFortin.Application.AiCoach.Commands.GenerateMealPlan;

namespace TaFortin.Application.AiCoach.Validators
{
    public class GenerateMealPlanCommandValidator : AbstractValidator<GenerateMealPlanCommand>
    {
        public GenerateMealPlanCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.CalorieTarget)
                .InclusiveBetween(800, 10000)
                .When(x => x.CalorieTarget is not null)
                .WithMessage("A meta de calorias deve estar entre 800 e 10000 kcal.");

            RuleFor(x => x.ProteinTarget)
                .InclusiveBetween(0, 1000)
                .When(x => x.ProteinTarget is not null)
                .WithMessage("A meta de proteína deve estar entre 0 e 1000 g.");

            RuleFor(x => x.CarbohydrateTarget)
                .InclusiveBetween(0, 2000)
                .When(x => x.CarbohydrateTarget is not null)
                .WithMessage("A meta de carboidratos deve estar entre 0 e 2000 g.");

            RuleFor(x => x.FatTarget)
                .InclusiveBetween(0, 1000)
                .When(x => x.FatTarget is not null)
                .WithMessage("A meta de gorduras deve estar entre 0 e 1000 g.");

            RuleForEach(x => x.MealTypes)
                .IsInEnum()
                .WithMessage("A refeição informada é inválida.");

            RuleFor(x => x.Preferences)
                .MaximumLength(500)
                .WithMessage("As preferências devem ter no máximo 500 caracteres.");
        }
    }
}
