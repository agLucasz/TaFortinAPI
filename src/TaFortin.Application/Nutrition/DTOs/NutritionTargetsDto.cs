namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Metas diárias: calorias em kcal, macronutrientes em gramas.</summary>
    public class NutritionTargetsDto
    {
        public int CalorieTarget { get; set; }
        public int ProteinTarget { get; set; }
        public int CarbohydrateTarget { get; set; }
        public int FatTarget { get; set; }
    }
}
