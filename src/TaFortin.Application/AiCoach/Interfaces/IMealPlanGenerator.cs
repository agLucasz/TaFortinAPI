using TaFortin.Application.AiCoach.DTOs;

namespace TaFortin.Application.AiCoach.Interfaces
{
    /// <summary>Monta um plano alimentar com IA usando só os alimentos do catálogo informado.</summary>
    public interface IMealPlanGenerator
    {
        Task<GeneratedMealPlan> GenerateAsync(MealPlanGenerationRequest request, CancellationToken cancellationToken = default);
    }
}
