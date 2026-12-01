namespace TaFortin.Application.Nutrition.DTOs
{
    public class NutritionHistoryDayDto
    {
        public DateOnly Date { get; set; }
        public NutrientsDto Consumed { get; set; } = new();
        public int Water { get; set; } // milliliters
        public int LogCount { get; set; }
    }
}
