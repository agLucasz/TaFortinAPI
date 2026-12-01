namespace TaFortin.Application.AiCoach.DTOs
{
    /// <summary>Plano devolvido pelo gerador, antes de ser conferido com o catálogo.</summary>
    public class GeneratedMealPlan
    {
        public string Name { get; set; } = string.Empty;
        public List<GeneratedMeal> Meals { get; set; } = new();
    }
}
