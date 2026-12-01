using FluentValidation;
using TaFortin.Application.Nutrition.Commands.LogWater;

namespace TaFortin.Application.Nutrition.Validators
{
    public class LogWaterCommandValidator : AbstractValidator<LogWaterCommand>
    {
        public const int MaximumAmount = 3000;

        public LogWaterCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Date)
                .ValidNutritionDate();

            RuleFor(x => x.Amount)
                .InclusiveBetween(1, MaximumAmount)
                .WithMessage($"A quantidade de água deve estar entre 1 e {MaximumAmount} ml.");
        }
    }
}
