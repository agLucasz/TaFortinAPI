using FluentValidation;
using TaFortin.Application.Nutrition.Commands.ImportExternalFood;

namespace TaFortin.Application.Nutrition.Validators
{
    public class ImportExternalFoodCommandValidator : AbstractValidator<ImportExternalFoodCommand>
    {
        public ImportExternalFoodCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Barcode)
                .Matches(@"^\d{6,14}$")
                .WithMessage("O código de barras deve ter de 6 a 14 dígitos.");
        }
    }
}
