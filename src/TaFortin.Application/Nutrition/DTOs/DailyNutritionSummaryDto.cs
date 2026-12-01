namespace TaFortin.Application.Nutrition.DTOs
{
    public class DailyNutritionSummaryDto
    {
        public DateOnly Date { get; set; }

        /// <summary>Plano alimentar ativo; <c>null</c> enquanto o usuário não montar a dieta.</summary>
        public int? MealPlanId { get; set; }

        /// <summary>Metas do plano ou, sem plano, as sugeridas pelo perfil; <c>null</c> sem nenhum dos dois.</summary>
        public NutritionTargetsDto? Targets { get; set; }

        public NutrientsDto Consumed { get; set; } = new();

        public DailyWaterDto Water { get; set; } = new();

        /// <summary>Refeições do plano mais as que só têm registros, na ordem do dia.</summary>
        public List<DailyMealDto> Meals { get; set; } = new();
    }
}
