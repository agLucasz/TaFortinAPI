using FluentValidation;
using TaFortin.Application.Nutrition.Commands.DeleteFoodLog;

namespace TaFortin.Application.Nutrition.Validators
{
    public class DeleteFoodLogCommandValidator : AbstractValidator<DeleteFoodLogCommand>
    {
        public DeleteFoodLogCommandValidator()
        {
            RuleFor(x => x.FoodLogId)
                .GreaterThan(0)
                .WithMessage("O registro informado é inválido.");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");
        }
    }
}
