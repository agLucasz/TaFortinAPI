using FluentValidation;
using TaFortin.Application.Nutrition.Commands.UpdateFoodLog;

namespace TaFortin.Application.Nutrition.Validators
{
    public class UpdateFoodLogCommandValidator : AbstractValidator<UpdateFoodLogCommand>
    {
        public UpdateFoodLogCommandValidator()
        {
            RuleFor(x => x.FoodLogId)
                .GreaterThan(0)
                .WithMessage("O registro informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Quantity)
                .FoodQuantity();

            RuleFor(x => x.MealType)
                .IsInEnum()
                .WithMessage("A refeição informada é inválida.");
        }
    }
}
