using TaFortin.Domain.Enums;

namespace TaFortin.Application.AiCoach.DTOs
{
    /// <summary>O que o gerador de plano alimentar recebe: metas, refeições desejadas e o catálogo permitido.</summary>
    public class MealPlanGenerationRequest
    {
        public int CalorieTarget { get; set; }
        public int ProteinTarget { get; set; }
        public int CarbohydrateTarget { get; set; }
        public int FatTarget { get; set; }

        /// <summary>Objetivo e nível de atividade em texto (ex.: "Ganhar massa, moderadamente ativo").</summary>
        public string? ProfileSummary { get; set; }

        /// <summary>Restrições e gostos escritos pelo usuário (ex.: "sem lactose").</summary>
        public string? Preferences { get; set; }

        public List<MealType> MealTypes { get; set; } = new();

        /// <summary>Únicos alimentos que o plano pode usar; valores por 100 g.</summary>
        public List<MealPlanGenerationFood> Foods { get; set; } = new();
    }
}
