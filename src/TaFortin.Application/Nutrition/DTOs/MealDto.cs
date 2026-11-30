using TaFortin.Domain.Enums;

namespace TaFortin.Application.Nutrition.DTOs
{
    public class MealDto
    {
        public int MealId { get; set; }
        public MealType MealType { get; set; }
        public TimeOnly? Time { get; set; }
        public List<MealItemDto> Items { get; set; } = new();
        public NutrientsDto Nutrients { get; set; } = new();
    }
}
