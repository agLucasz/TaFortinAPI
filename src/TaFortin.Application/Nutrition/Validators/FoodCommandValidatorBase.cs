using FluentValidation;
using TaFortin.Application.Nutrition.Commands;

namespace TaFortin.Application.Nutrition.Validators
{
    /// <summary>Regras do cadastro de alimento: valores por 100 g e até 10 medidas caseiras.</summary>
    public abstract class FoodCommandValidatorBase<T> : AbstractValidator<T> where T : IFoodCommand
    {
        public const int MaximumServings = 10;

        protected FoodCommandValidatorBase()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("O usuário informado é inválido.");

            RuleFor(x => x.Name)
                .Must(name => !string.IsNullOrWhiteSpace(name))
                .WithMessage("O nome do alimento é obrigatório.")
                .MaximumLength(120)
                .WithMessage("O nome do alimento deve ter no máximo 120 caracteres.");

            RuleFor(x => x.Calories)
                .InclusiveBetween(0, 900)
                .WithMessage("As calorias devem estar entre 0 e 900 kcal a cada 100 g.");

            RuleFor(x => x.Protein)
                .InclusiveBetween(0, 100)
                .WithMessage("A proteína deve estar entre 0 e 100 g a cada 100 g.");

            RuleFor(x => x.Carbohydrates)
                .InclusiveBetween(0, 100)
                .WithMessage("Os carboidratos devem estar entre 0 e 100 g a cada 100 g.");

            RuleFor(x => x.Fat)
                .InclusiveBetween(0, 100)
                .WithMessage("As gorduras devem estar entre 0 e 100 g a cada 100 g.");

            RuleFor(x => x)
                .Must(x => x.Protein + x.Carbohydrates + x.Fat <= 100)
                .WithName("Nutrients")
                .WithMessage("Proteína, carboidratos e gorduras somam mais de 100 g a cada 100 g.");

            RuleFor(x => x.Servings)
                .Must(servings => servings.Count <= MaximumServings)
                .WithMessage($"Informe no máximo {MaximumServings} medidas caseiras.");

            RuleForEach(x => x.Servings).ChildRules(serving =>
            {
                serving.RuleFor(x => x.Description)
                    .Must(description => !string.IsNullOrWhiteSpace(description))
                    .WithMessage("Descreva a medida caseira (ex.: 1 fatia).")
                    .MaximumLength(60)
                    .WithMessage("A medida caseira deve ter no máximo 60 caracteres.");

                serving.RuleFor(x => x.Quantity)
                    .FoodQuantity();
            });
        }
    }
}
