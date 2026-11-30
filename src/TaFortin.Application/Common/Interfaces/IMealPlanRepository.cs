using TaFortin.Domain.Entities;

namespace TaFortin.Application.Common.Interfaces
{
    public interface IMealPlanRepository
    {
        Task CreateAsync(MealPlan mealPlan, IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> meals, CancellationToken cancellationToken = default);

        Task<MealPlan?> UpdateAsync(MealPlan mealPlan, IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> meals, CancellationToken cancellationToken = default);

        Task InactivateAsync(int mealPlanId, CancellationToken cancellationToken = default);

        /// <summary>Plano alimentar ativo do usuário (cada usuário tem no máximo um).</summary>
        Task<(MealPlan MealPlan, IReadOnlyList<(Meal Meal, IReadOnlyList<MealItem> Items)> Meals)?> GetActiveByUserAsync(int userId, CancellationToken cancellationToken = default);
    }
}
