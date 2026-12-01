using FluentValidation;
using TaFortin.Application.Nutrition.Queries.GetNutritionHistory;

namespace TaFortin.Application.Nutrition.Validators
{
    public class GetNutritionHistoryQueryValidator : AbstractValidator<GetNutritionHistoryQuery>
    {
        public GetNutritionHistoryQueryValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.From)
                .ValidNutritionDate();

            RuleFor(x => x.To)
                .ValidNutritionDate()
                .GreaterThanOrEqualTo(x => x.From)
                .WithMessage("A data final deve ser igual ou posterior à inicial.");

            RuleFor(x => x)
                .Must(x => x.To.DayNumber - x.From.DayNumber < GetNutritionHistoryQuery.MaximumDays)
                .When(x => x.To >= x.From)
                .WithName("To")
                .WithMessage($"O período pode ter no máximo {GetNutritionHistoryQuery.MaximumDays} dias.");
        }
    }
}
