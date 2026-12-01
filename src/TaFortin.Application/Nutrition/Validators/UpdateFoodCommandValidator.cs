using FluentValidation;
using TaFortin.Application.Nutrition.Commands.UpdateFood;

namespace TaFortin.Application.Nutrition.Validators
{
    public class UpdateFoodCommandValidator : FoodCommandValidatorBase<UpdateFoodCommand>
    {
        public UpdateFoodCommandValidator()
        {
            RuleFor(x => x.FoodId)
                .GreaterThan(0)
                .WithMessage("O alimento informado é inválido.");
        }
    }
}
