using FluentValidation;

namespace TaFortin.Application.Nutrition.Validators
{
    public static class NutritionDateRules
    {
        /// <summary>
        /// Dia do diário alimentar: até um ano atrás e no máximo amanhã (em UTC), já que o app
        /// envia a data local e o fuso do usuário pode estar à frente do servidor.
        /// </summary>
        public static IRuleBuilderOptions<T, DateOnly> ValidNutritionDate<T>(this IRuleBuilder<T, DateOnly> ruleBuilder)
        {
            return ruleBuilder
                .Must(date =>
                {
                    var today = DateOnly.FromDateTime(DateTime.UtcNow);
                    return date >= today.AddYears(-1) && date <= today.AddDays(1);
                })
                .WithMessage("A data deve estar entre um ano atrás e hoje.");
        }
    }
}
