using FluentValidation;
using TaFortin.Application.Nutrition.Commands.DeleteFood;

namespace TaFortin.Application.Nutrition.Validators
{
    public class DeleteFoodCommandValidator : AbstractValidator<DeleteFoodCommand>
    {
        public DeleteFoodCommandValidator()
        {
            RuleFor(x => x.FoodId)
                .GreaterThan(0)
                .WithMessage("O alimento informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");
        }
    }
}
