using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.SearchFoods
{
    public class SearchFoodsQuery : IRequest<IEnumerable<FoodDto>>
    {
        /// <summary>Palavras do nome, sem diferenciar acentos nem maiúsculas; vazio lista o catálogo.</summary>
        public string? Search { get; set; }
        public int Take { get; set; } = 50;
    }
}
