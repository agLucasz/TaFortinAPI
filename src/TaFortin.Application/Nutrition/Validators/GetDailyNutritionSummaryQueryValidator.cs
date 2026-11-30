using FluentValidation;
using TaFortin.Application.Nutrition.Queries.GetDailyNutritionSummary;

namespace TaFortin.Application.Nutrition.Validators
{
    public class GetDailyNutritionSummaryQueryValidator : AbstractValidator<GetDailyNutritionSummaryQuery>
    {
        public GetDailyNutritionSummaryQueryValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Date)
                .ValidNutritionDate();
        }
    }
}
