using MediatR;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Domain.Enums;

namespace TaFortin.Application.AiCoach.Commands.GenerateMealPlan
{
    /// <summary>
    /// Sugere um plano alimentar com IA (recurso Premium). O plano não é salvo: o app o abre no
    /// editor para o usuário revisar. Sem metas no comando, usa as do plano atual ou do perfil.
    /// </summary>
    public class GenerateMealPlanCommand : IRequest<MealPlanDto>
    {
        public static readonly IReadOnlyList<MealType> DefaultMealTypes = new[]
        {
            MealType.Breakfast,
            MealType.Lunch,
            MealType.AfternoonSnack,
            MealType.Dinner
        };

        public int UserId { get; set; }
        public int? CalorieTarget { get; set; }
        public int? ProteinTarget { get; set; }
        public int? CarbohydrateTarget { get; set; }
        public int? FatTarget { get; set; }

        /// <summary>Refeições do plano; vazio usa café, almoço, lanche da tarde e jantar.</summary>
        public List<MealType> MealTypes { get; set; } = new();

        /// <summary>Restrições e gostos (ex.: "vegetariano, sem lactose").</summary>
        public string? Preferences { get; set; }
    }
}
