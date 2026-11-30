using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.GetMealPlan
{
    /// <summary>Plano alimentar ativo do usuário; 404 enquanto ele não montar a dieta.</summary>
    public class GetMealPlanQuery : IRequest<MealPlanDto>
    {
        public int UserId { get; set; }

        public GetMealPlanQuery(int userId)
        {
            UserId = userId;
        }
    }
}
