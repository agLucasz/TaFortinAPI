using MediatR;
using TaFortin.Application.Nutrition.DTOs;

namespace TaFortin.Application.Nutrition.Queries.SearchFoods
{
    public class SearchFoodsQuery : IRequest<IEnumerable<FoodDto>>
    {
        public int UserId { get; set; }

        /// <summary>Palavras do nome, sem diferenciar acentos nem maiúsculas; vazio lista o catálogo.</summary>
        public string? Search { get; set; }

        /// <summary>Só os alimentos cadastrados pelo usuário.</summary>
        public bool OnlyMine { get; set; }

        public int Take { get; set; } = 50;
    }
}
