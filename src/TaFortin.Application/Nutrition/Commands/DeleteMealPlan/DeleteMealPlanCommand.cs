using MediatR;

namespace TaFortin.Application.Nutrition.Commands.DeleteMealPlan
{
    /// <summary>Inativa o plano alimentar do usuário; o diário alimentar continua salvo.</summary>
    public class DeleteMealPlanCommand : IRequest
    {
        public int UserId { get; set; }
    }
}
