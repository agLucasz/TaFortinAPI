namespace TaFortin.Application.AiCoach.DTOs
{
    /// <summary>Alimento que o gerador pode usar; valores por 100 g.</summary>
    public class MealPlanGenerationFood
    {
        public int FoodId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Calories { get; set; }
        public decimal Protein { get; set; }
        public decimal Carbohydrates { get; set; }
        public decimal Fat { get; set; }

        /// <summary>Medidas caseiras em texto (ex.: "1 unidade = 50 g"), para porções realistas.</summary>
        public string? Servings { get; set; }
    }
}
