using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.GetSuggestedNutritionTargets
{
    /// <summary>Metas diárias sugeridas pelo perfil; 404 enquanto o usuário não completar o cadastro.</summary>
    public class GetSuggestedNutritionTargetsQuery : IRequest<NutritionTargetsDto>
    {
        public int UserId { get; set; }

        public GetSuggestedNutritionTargetsQuery(int userId)
        {
            UserId = userId;
        }
    }
}
