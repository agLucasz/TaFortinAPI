using FluentValidation;

namespace TaFortin.Application.Nutrition.Validators
{
    public static class FoodQuantityRules
    {
        public const decimal MaximumQuantity = 5000m;

        /// <summary>Porção em gramas: maior que zero e até 5 kg.</summary>
        public static IRuleBuilderOptions<T, decimal> FoodQuantity<T>(this IRuleBuilder<T, decimal> ruleBuilder)
        {
            return ruleBuilder
                .GreaterThan(0)
                .WithMessage("A quantidade deve ser maior que zero.")
                .LessThanOrEqualTo(MaximumQuantity)
                .WithMessage($"A quantidade deve ser de no máximo {MaximumQuantity:0} g.");
        }
    }
}
