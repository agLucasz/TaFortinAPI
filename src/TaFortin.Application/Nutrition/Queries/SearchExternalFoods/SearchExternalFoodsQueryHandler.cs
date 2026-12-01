using MediatR;
using TaFortin.Application.Common.Interfaces;
using TaFortin.Application.Nutrition.DTOs;
using TaFortin.Application.Nutrition.Mappings;

namespace TaFortin.Application.Nutrition.Queries.SearchExternalFoods
{
    public class SearchExternalFoodsQueryHandler : IRequestHandler<SearchExternalFoodsQuery, IEnumerable<ExternalFoodDto>>
    {
        private readonly IOpenFoodFactsService _openFoodFactsService;

        public SearchExternalFoodsQueryHandler(IOpenFoodFactsService openFoodFactsService)
        {
            _openFoodFactsService = openFoodFactsService;
        }

        public async Task<IEnumerable<ExternalFoodDto>> Handle(SearchExternalFoodsQuery request, CancellationToken cancellationToken)
        {
            var products = await _openFoodFactsService.SearchAsync(request.Search.Trim(), request.Take, cancellationToken);
            return products.Select(product => product.ToDto()).ToList();
        }
    }
}
