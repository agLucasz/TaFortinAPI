using FluentValidation;
using TaFortin.Application.Nutrition.Commands.CopyFoodLogs;

namespace TaFortin.Application.Nutrition.Validators
{
    public class CopyFoodLogsCommandValidator : AbstractValidator<CopyFoodLogsCommand>
    {
        public CopyFoodLogsCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.FromDate)
                .ValidNutritionDate();

            RuleFor(x => x.ToDate)
                .ValidNutritionDate()
                .NotEqual(x => x.FromDate)
                .WithMessage("Escolha um dia diferente do dia de destino.");

            RuleFor(x => x.MealType)
                .IsInEnum()
                .When(x => x.MealType is not null)
                .WithMessage("A refeição informada é inválida.");
        }
    }
}
