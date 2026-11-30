using FluentValidation;
using TaFortin.Application.Nutrition.Commands.CreateMealPlan;

namespace TaFortin.Application.Nutrition.Validators
{
    public class CreateMealPlanFoodItemCommandValidator : AbstractValidator<CreateMealPlanFoodItemCommand>
    {
        public CreateMealPlanFoodItemCommandValidator()
        {
            RuleFor(x => x.FoodId)
                .GreaterThan(0)
                .WithMessage("O alimento informado é inválido.");

            RuleFor(x => x.Quantity)
                .FoodQuantity();
        }
    }
}
