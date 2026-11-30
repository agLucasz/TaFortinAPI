namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Calorias em kcal e macronutrientes em gramas.</summary>
    public class NutrientsDto
    {
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }
    }
}
