namespace TaFortin.Application.Nutrition.DTOs
{
    /// <summary>Metas diárias: calorias em kcal, macronutrientes em gramas.</summary>
    public class NutritionTargetsDto
    {
        public int CalorieTarget { get; set; }
        public int ProteinTarget { get; set; }
        public int CarbohydrateTarget { get; set; }
        public int FatTarget { get; set; }

        /// <summary>Meta de água em ml; <c>null</c> quando não há plano nem perfil para calcular.</summary>
        public int? WaterTarget { get; set; }
    }
}
