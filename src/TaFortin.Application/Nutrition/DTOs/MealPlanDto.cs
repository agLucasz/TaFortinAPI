namespace TaFortin.Application.Nutrition.DTOs
{
    public class MealPlanDto
    {
        public int MealPlanId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CalorieTarget { get; set; }
        public int ProteinTarget { get; set; }
        public int CarbohydrateTarget { get; set; }
        public int FatTarget { get; set; }

        /// <summary>Meta de água em ml; <c>null</c> usa a sugerida pelo peso.</summary>
        public int? WaterTarget { get; set; }
        public List<MealDto> Meals { get; set; } = new();

        /// <summary>Soma do que está planejado em todas as refeições.</summary>
        public NutrientsDto Nutrients { get; set; } = new();
    }
}
