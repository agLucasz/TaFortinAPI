using FluentValidation;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;

namespace TaFortin.Application.Nutrition.Validators
{
    public class CreateMealPlanMealItemCommandValidator : AbstractValidator<CreateMealPlanMealItemCommand>
    {
        public const int MaximumItems = 30;

        public CreateMealPlanMealItemCommandValidator()
        {
            RuleFor(x => x.MealType)
                .IsInEnum()
                .WithMessage("A refeição informada é inválida.");

            RuleFor(x => x.Items)
                .NotEmpty()
                .WithMessage("A refeição deve ter ao menos um alimento.")
                .Must(items => items.Count <= MaximumItems)
                .WithMessage($"A refeição pode ter no máximo {MaximumItems} alimentos.");

            RuleForEach(x => x.Items).SetValidator(new CreateMealPlanFoodItemCommandValidator());
        }
    }
}
