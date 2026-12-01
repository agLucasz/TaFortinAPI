using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.SearchExternalFoods
{
    /// <summary>Busca produtos no Open Food Facts (sem importar).</summary>
    public class SearchExternalFoodsQuery : IRequest<IEnumerable<ExternalFoodDto>>
    {
        public string Search { get; set; } = string.Empty;
        public int Take { get; set; } = 20;
    }
}
